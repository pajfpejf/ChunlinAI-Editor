#define DEBUG
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using ChunlinAIEditV170.My;
using ChunlinAIEditV170.My.Resources;
using Microsoft.Office.Interop.Word;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ChunlinAIEditV170;

/// <summary>
/// AI 审校流水线：分段、流式/并发一审、二审复审与结果解析。
/// </summary>
public partial class ChunlinAIEditor
{
	private void AccumulateSegmentUsage(int tokenUsed, long elapsedMs)
	{
		Interlocked.Add(ref TaskTokenUsed, tokenUsed);
		Interlocked.Add(ref TaskDurationMs, elapsedMs);
		Interlocked.Increment(ref TaskSegmentCalls);
	}

	private void ResetSegmentUsage()
	{
		TaskTokenUsed = 0L;
		TaskDurationMs = 0L;
		TaskSegmentCalls = 0;
	}

	private string GetSystemPromptByRole()
	{
		switch (GlobalVariables.CurrentRole)
		{
		case GlobalVariables.Role.CN:
			ApplyTheme(CNTheme);
			return GlobalVariables.systemPrompt;
		case GlobalVariables.Role.EN:
			ApplyTheme(ENTheme);
			return GlobalVariables.systemPromptSCI;
		case GlobalVariables.Role.SSCI:
			ApplyTheme(SSCITheme);
			return GlobalVariables.systemPromptSSCI;
		case GlobalVariables.Role.Proof:
			ApplyTheme(ProofTheme);
			return GlobalVariables.systemPromptProof;
		default:
			return GlobalVariables.systemPrompt;
		}
	}

	private bool IsValidJson(string input)
	{
		input = input.Trim();
		return input.StartsWith("{") && input.EndsWith("}");
	}

	private string TryFixJson(string input)
	{
		checked
		{
			if (input.Contains("(") && input.Contains(")"))
			{
				input = input.Substring(input.IndexOf("(") + 1);
				input = input.Substring(0, input.LastIndexOf(")"));
			}
			int num = Math.Max(input.IndexOf("{"), 0);
			int num2 = Math.Min(input.LastIndexOf("}") + 1, input.Length);
			return input.Substring(num, num2 - num);
		}
	}

	private void SendToAI(string userInput)
	{
		if (string.IsNullOrWhiteSpace(userInput))
		{
			UpdateStatus("✅ 无内容，不发送");
			btnDeepSeek1.Enabled = true;
			return;
		}

		int wordCount = GlobalVariables.CountWords(userInput);
		checked
		{
			int suggestedIssueCount = (int)Math.Round((double)wordCount / 200.0 * (double)GlobalVariables.AnswerRate);
			UpdateStatus("AI正在处理……" + Conversions.ToString(PiecesN));

			string dynamicPrompt = GlobalVariables.systemPrompt
				.Replace("10条", Conversions.ToString(suggestedIssueCount) + "条")
				.Replace("20条", Conversions.ToString(suggestedIssueCount * 2) + "条");

			rtbNote1.Text = "";
			DateTime requestStartTime = DateTime.Now;
			int tokenUsed = 0;
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

			try
			{
				messagesHistory.Clear();
				messagesHistory.Add(new Dictionary<string, string>
				{
					{ "role", "system" },
					{ "content", dynamicPrompt }
				});
				messagesHistory.Add(new Dictionary<string, string>
				{
					{ "role", "user" },
					{ "content", userInput }
				});

				Dictionary<string, object> requestPayload = new Dictionary<string, object>
				{
					{ "model", "deepseek-chat" },
					{ "messages", messagesHistory },
					{ "temperature", GlobalVariables.temperature },
					{ "max_tokens", GlobalVariables.maxTokens },
					{ "stream", true },
					{ "stream_options", new Dictionary<string, object> { { "include_usage", true } } }
				};

				JavaScriptSerializer serializer = new JavaScriptSerializer();
				string payloadJson = serializer.Serialize(requestPayload);

				HttpWebRequest request = (HttpWebRequest)WebRequest.Create(GlobalVariables.apiUrl);
				request.Method = "POST";
				request.ContentType = "application/json";
				request.Headers.Add("Authorization", "Bearer " + GlobalVariables.apiKey);
				request.Timeout = 300000;
				request.ReadWriteTimeout = 300000;

				byte[] payloadBytes = Encoding.UTF8.GetBytes(payloadJson);
				request.ContentLength = payloadBytes.Length;
				using (Stream requestStream = request.GetRequestStream())
				{
					requestStream.Write(payloadBytes, 0, payloadBytes.Length);
				}

				HttpWebResponse response = (HttpWebResponse)request.GetResponse();
				Stream responseStream = response.GetResponseStream();
				StreamReader streamReader = new StreamReader(responseStream);
				while (!streamReader.EndOfStream)
				{
					string sseLine = streamReader.ReadLine();
					if (!sseLine.StartsWith("data: ") || Operators.CompareString(sseLine, "data: [DONE]", TextCompare: false) == 0)
					{
						continue;
					}

					string chunkJson = sseLine.Substring(6);
					ProcessStreamingResponse(chunkJson);
					try
					{
						Dictionary<string, object> chunkObj = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(chunkJson);
						if (chunkObj != null && chunkObj.ContainsKey("usage") && chunkObj["usage"] is Dictionary<string, object> usageDict && usageDict.ContainsKey("total_tokens"))
						{
							tokenUsed = (int)Math.Round(Convert.ToDouble(RuntimeHelpers.GetObjectValue(usageDict["total_tokens"])));
						}
					}
					catch (Exception)
					{
					}
				}

				ResetSegmentUsage();
				AccumulateSegmentUsage(tokenUsed, (long)Math.Round((DateTime.Now - requestStartTime).TotalMilliseconds));
			}
			catch (WebException webEx)
			{
				if (webEx.Status == WebExceptionStatus.Timeout)
				{
					UpdateStatus("❌ AI 请求超时");
				}
				else
				{
					Interaction.MsgBox("错误：" + webEx.Message);
				}
			}
			finally
			{
				btnDeepSeek1.Enabled = true;
			}
		}
	}

	private void ProcessStreamingResponseCheck(string jsonResponse)
	{
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, object> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, object>>(jsonResponse);
			if (dictionary == null || !dictionary.ContainsKey("choices"))
			{
				return;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(dictionary["choices"]);
			if (objectValue == null || !(objectValue is IEnumerable))
			{
				return;
			}
			foreach (object item in (IEnumerable)objectValue)
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(item);
				if (!(objectValue2 is Dictionary<string, object> dictionary2))
				{
					continue;
				}
				Dictionary<string, object> dictionary3 = (dictionary2.ContainsKey("delta") ? ((Dictionary<string, object>)dictionary2["delta"]) : null);
				if (dictionary3 != null && dictionary3.ContainsKey("content"))
				{
					rtbNote1.AppendText(dictionary3["content"].ToString());
					System.Windows.Forms.Application.DoEvents();
				}
				if (dictionary2.ContainsKey("finish_reason"))
				{
					string left = dictionary2["finish_reason"] as string;
					if (Operators.CompareString(left, "stop", TextCompare: false) == 0)
					{
						btnPasteToDoc.Enabled = true;
						btnDeepSeek1.Enabled = true;
						btnPrevParagraph.Enabled = true;
						btnSkip.Enabled = true;
						isProofed = false;
						ExtractEdits2();
						Thread.Sleep(50);
						revise();
						Thread.Sleep(200);
						proofEdits();
					}
				}
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Debug.WriteLine("解析流式数据时出错: " + ex2.Message);
			UpdateStatus("解析响应时出错: " + ex2.Message);
		}
	}

	private void ProcessStreamingResponse(string jsonResponse)
	{
		try
		{
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			Dictionary<string, object> dictionary = javaScriptSerializer.Deserialize<Dictionary<string, object>>(jsonResponse);
			if (dictionary == null || !dictionary.ContainsKey("choices"))
			{
				return;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(dictionary["choices"]);
			if (objectValue == null || !(objectValue is IEnumerable))
			{
				return;
			}
			foreach (object item in (IEnumerable)objectValue)
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(item);
				if (!(objectValue2 is Dictionary<string, object> dictionary2))
				{
					continue;
				}
				Dictionary<string, object> dictionary3 = (dictionary2.ContainsKey("delta") ? ((Dictionary<string, object>)dictionary2["delta"]) : null);
				if (dictionary3 != null && dictionary3.ContainsKey("content"))
				{
					rtbNote1.AppendText(dictionary3["content"].ToString());
					System.Windows.Forms.Application.DoEvents();
				}
				if (!dictionary2.ContainsKey("finish_reason"))
				{
					continue;
				}
				string left = dictionary2["finish_reason"] as string;
				if (Operators.CompareString(left, "stop", TextCompare: false) == 0)
				{
					if (Operators.CompareString(rtbAImsgs.Text, "", TextCompare: false) == 0)
					{
						rtbAImsgs.Text = rtbNote1.Text;
					}
					else
					{
						rtbAImsgs.Text = rtbAImsgs.Text + "\r\n" + rtbNote1.Text;
					}
					SkipToParagraphEnd();
					if (!isEndofDoc)
					{
						btnSkip_Click(this, new EventArgs());
					}
				}
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Debug.WriteLine("解析流式数据时出错: " + ex2.Message);
			UpdateStatus("解析响应时出错: " + ex2.Message);
		}
	}

	private bool ChineseCharsHaveSpace(string s)
	{
		Regex regex = new Regex("[\\u4e00-\\u9fff]\\s+[\\u4e00-\\u9fff]");
		return regex.IsMatch(s);
	}

	private void ExtractEdits()
	{
		GlobalVariables.edits.Clear();
		string[] array = Text.Split(new string[4] { "\r\n", "\n", "\\n", "\\r" }, StringSplitOptions.None);
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (!text.Contains("→") || !text.Contains("。理由："))
			{
				continue;
			}
			string[] array3 = text.Split(new string[1] { "→" }, StringSplitOptions.None);
			if (array3.Length == 2)
			{
				string originalStr = array3[0].Trim();
				originalStr = CommonFunctions.GetBetween(originalStr, "【", "】");
				string originalStr2 = array3[1].Split(new string[1] { "。理由：" }, StringSplitOptions.None)[0].Trim();
				originalStr2 = CommonFunctions.GetBetween(originalStr2, "【", "】");
				string value = "";
				if (array3[1].Contains("。理由："))
				{
					value = array3[1].Split(new string[1] { "。理由：" }, StringSplitOptions.None)[1].Split(new string[1] { "决定：" }, StringSplitOptions.None)[0].Trim();
				}
				string originalStr3 = array3[1].Split(new string[1] { "决定：" }, StringSplitOptions.None)[1].Trim();
				originalStr3 = CommonFunctions.GetBetween(originalStr3, "〖", "〗");
				string text2 = array3[1].Split(new string[1] { "建议：" }, StringSplitOptions.None)[1].Trim();
				text2 = CommonFunctions.GetBetween(originalStr3, "〖", "〗");
				bool flag = GlobalVariables.HasSuperscriptOrSubscript(originalStr2);
				if (Operators.CompareString(originalStr3, "不改", TextCompare: false) != 0 && Operators.CompareString(originalStr, originalStr2, TextCompare: false) != 0 && !flag && !ChineseCharsHaveSpace(originalStr))
				{
					GlobalVariables.edits.Add(new Dictionary<string, string>
					{
						{ "findText", originalStr },
						{ "replacedText", originalStr2 },
						{ "editReason", value },
						{ "decision", originalStr3 },
						{ "suggest", text2 }
					});
				}
			}
		}
		Thread.Sleep(500);
		UpdateStatus("已提取" + Conversions.ToString(GlobalVariables.edits.Count) + "条修改意见。");
		rtbNote1_Click(rtbNote1, new EventArgs());
	}

	private void ExtractEditsProof()
	{
		GlobalVariables.edits.Clear();
		string text = rtbNote1.Text;
		string text3 = "";
		string text4 = "";
		string text6 = "";
		string text7 = "";
		string[] array = text.Split(new string[4] { "\r\n", "\n", "\\n", "\\r" }, StringSplitOptions.None);
		string[] array2 = array;
		foreach (string text8 in array2)
		{
			if (!text8.Contains("→") || !text8.Contains("。理由："))
			{
				continue;
			}
			string[] array3 = text8.Split(new string[1] { "→" }, StringSplitOptions.None);
			if (array3.Length == 2)
			{
				text3 = array3[0].Trim();
				text3 = CommonFunctions.GetBetween(text3, "【", "】");
				text4 = array3[1].Split(new string[1] { "。理由：" }, StringSplitOptions.None)[0].Trim();
				text4 = CommonFunctions.GetBetween(text4, "【", "】");
				string value = "";
				if (array3[1].Contains("理由："))
				{
					value = array3[1].Split(new string[1] { "理由：" }, StringSplitOptions.None)[1].Split(new string[1] { "决定：" }, StringSplitOptions.None)[0].Trim();
				}
				text6 = CommonFunctions.GetBetween(array3[1], "决定：〖", "〗");
				text7 = CommonFunctions.GetBetween(array3[1], "建议：〖", "〗");
				if (Operators.CompareString(text6, "", TextCompare: false) == 0)
				{
					text6 = "改";
				}
				string value2 = FindDifferences(text3, text4);
				bool flag = GlobalVariables.HasSuperscriptOrSubscript(text4);
				GlobalVariables.edits.Add(new Dictionary<string, string>
				{
					{ "findText", text3 },
					{ "replacedText", text4 },
					{ "editReason", value },
					{ "decision", text6 },
					{ "suggest", text7 },
					{ "HLText", value2 }
				});
				Debug.Print(text6 + "-" + text7);
			}
		}
	}

	/// <summary>
	/// 从 rtbNote1 解析单句/单段审校结果并填入 GlobalVariables.edits，同时格式化回写预览文本。
	/// </summary>
	private void ExtractEdits2()
	{
		try
		{
			GlobalVariables.edits.Clear();
			string rawFeedback = rtbNote1.Text;
			int itemNumber = 0;
			string formattedOutput = "";
			string[] lines = rawFeedback.Split(new string[4] { "\r\n", "\n", "\\n", "\\r" }, StringSplitOptions.None);

			foreach (string line in lines)
			{
				if (!line.Contains("→") || !line.Contains("。理由："))
				{
					continue;
				}
				string[] arrowParts = line.Split(new string[1] { "→" }, StringSplitOptions.None);
				if (arrowParts.Length != 2)
				{
					continue;
				}

				string findText = CommonFunctions.GetBetween(arrowParts[0].Trim(), "【", "】");
				string replacedRaw = arrowParts[1].Split(new string[1] { "。理由：" }, StringSplitOptions.None)[0].Trim();
				string replacedText = CommonFunctions.GetBetween(replacedRaw, "【", "】");

				string editReason = "";
				if (arrowParts[1].Contains("。理由："))
				{
					editReason = arrowParts[1].Split(new string[1] { "。理由：" }, StringSplitOptions.None)[1]
						.Split(new string[1] { "决定：" }, StringSplitOptions.None)[0].Trim();
				}

				string decision = CommonFunctions.GetBetween(arrowParts[1], "决定：〖", "〗");
				string suggest = CommonFunctions.GetBetween(arrowParts[1], "建议：〖", "〗");
				if (Operators.CompareString(decision, "", TextCompare: false) == 0)
				{
					decision = "改";
				}

				string hlText = FindDifferences(findText, replacedText);
				bool hasScript = GlobalVariables.HasSuperscriptOrSubscript(replacedText);
				if (Operators.CompareString(decision, "不改", TextCompare: false) != 0
					&& Operators.CompareString(findText, "", TextCompare: false) != 0
					&& Operators.CompareString(findText, replacedText, TextCompare: false) != 0
					&& !hasScript
					&& !GlobalVariables.isErrorProof(editReason)
					&& !ChineseCharsHaveSpace(findText))
				{
					GlobalVariables.edits.Add(new Dictionary<string, string>
					{
						{ "findText", findText },
						{ "replacedText", replacedText },
						{ "editReason", editReason },
						{ "decision", decision },
						{ "suggest", suggest },
						{ "HLText", hlText }
					});
					Debug.Print(decision + "-" + suggest);
				}
			}

			Thread.Sleep(50);
			if (!isProofed)
			{
				foreach (Dictionary<string, string> edit in GlobalVariables.edits)
				{
					itemNumber = checked(itemNumber + 1);
					formattedOutput = formattedOutput
						+ Conversions.ToString(itemNumber) + ".【" + edit["findText"] + "】→【" + edit["replacedText"]
						+ "】。理由：" + edit["editReason"]
						+ "决定：〖" + edit["decision"] + "〗。建议：〖〗。\r\n\r\n";
				}
				rtbNote1.Text = formattedOutput;
				isProofed = true;
			}
			UpdateStatus("已提取" + Conversions.ToString(GlobalVariables.edits.Count) + "条修改意见。");
		}
		catch (Exception)
		{
		}
	}

	private void proofEdits()
	{
		string text = "";
		int num = 0;
		foreach (Dictionary<string, string> edit in GlobalVariables.edits)
		{
			num = checked(num + 1);
			string text2 = edit["findText"];
			string text3 = edit["replacedText"];
			string text4 = edit["decision"];
			string text5 = edit["editReason"];
			string text6 = edit["suggest"];
			text = text + Conversions.ToString(num) + ".【" + text2 + "】→【" + text3 + "】。理由：" + text5 + "决定：〖" + text4 + "〗。建议：〖" + text6 + "〗。\r\n";
		}
		rtbNote1.Text = text;
	}

	private void CallAPI(string sendMessage)
	{
		try
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("model", "deepseek-chat");
			dictionary.Add("messages", new List<object>
			{
				new Dictionary<string, string>
				{
					{ "role", "user" },
					{ "content", sendMessage }
				}
			});
			dictionary.Add("temperature", 0.1);
			dictionary.Add("max_tokens", 2000);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string s = javaScriptSerializer.Serialize(dictionary);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(GlobalVariables.apiUrl);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Accept = "application/json";
			httpWebRequest.Headers.Add("Authorization", "Bearer " + GlobalVariables.apiKey);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			using Stream stream2 = httpWebResponse.GetResponseStream();
			using StreamReader streamReader = new StreamReader(stream2);
			string text = streamReader.ReadToEnd();
			Dictionary<string, object> dictionary2 = javaScriptSerializer.Deserialize<Dictionary<string, object>>(text);
			if (dictionary2.ContainsKey("choices"))
			{
				object objectValue = RuntimeHelpers.GetObjectValue(dictionary2["choices"]);
				Dictionary<string, object> dictionary3 = null;
				if (objectValue is object[])
				{
					object[] array = (object[])objectValue;
					if (array.Length > 0)
					{
						dictionary3 = (Dictionary<string, object>)array[0];
					}
				}
				else if (objectValue is ArrayList)
				{
					ArrayList arrayList = (ArrayList)objectValue;
					if (arrayList.Count > 0)
					{
						dictionary3 = (Dictionary<string, object>)arrayList[0];
					}
				}
				if (dictionary3 != null && dictionary3.ContainsKey("message"))
				{
					Dictionary<string, object> dictionary4 = (Dictionary<string, object>)dictionary3["message"];
				}
			}
			else
			{
				rtbNote1.Text = "响应中未找到choices字段: " + text;
			}
		}
		catch (WebException ex)
		{
			WebException ex2 = ex;
			if (ex2.Response != null)
			{
				using StreamReader streamReader2 = new StreamReader(ex2.Response.GetResponseStream());
				string text2 = streamReader2.ReadToEnd();
				rtbNote1.Text = "API 错误 (" + Conversions.ToString((int)((HttpWebResponse)ex2.Response).StatusCode) + "): " + text2;
			}
			else
			{
				rtbNote1.Text = "网络错误: " + ex2.Message;
			}
		}
		catch (Exception ex3)
		{
			Exception ex4 = ex3;
			rtbNote1.Text = "错误: " + ex4.Message;
		}
	}

	private void LoadAllSegmentsToArray()
	{
		if (currentSelection == null)
		{
			try
			{
				collectDocx();
				if (currentSelection == null)
				{
					UpdateStatus("❌ 未检测到打开的 Word/WPS 文档", "Red");
					SegmentsList.Clear();
					PiecesTotal = 0;
					return;
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				UpdateStatus("❌ 无法连接 Word/WPS", "Red");
				SegmentsList.Clear();
				PiecesTotal = 0;
				return;
			}
		}
		try
		{
			if (NewLateBinding.LateGet(currentSelection, null, "Document", new object[0], null, null, null) == null)
			{
				UpdateStatus("❌ 文档已关闭，请重新打开", "Red");
				SegmentsList.Clear();
				PiecesTotal = 0;
				return;
			}
		}
		catch (Exception)
		{
			currentSelection = null;
			UpdateStatus("❌ 文档已关闭或连接失效", "Red");
			SegmentsList.Clear();
			PiecesTotal = 0;
			return;
		}
		SegmentsList.Clear();
		endOfDocumentCount = 0;
		isEndofDoc = false;
		string text = "";
		try
		{
			NewLateBinding.LateSet(currentSelection, null, "Start", new object[1] { 0 }, null, null);
			NewLateBinding.LateSet(currentSelection, null, "End", new object[1] { NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(currentSelection, null, "Document", new object[0], null, null, null), null, "Content", new object[0], null, null, null), null, "End", new object[0], null, null, null) }, null, null);
			text = Conversions.ToString(NewLateBinding.LateGet(currentSelection, null, "Text", new object[0], null, null, null));
		}
		catch (Exception ex3)
		{
			Exception ex4 = ex3;
			UpdateStatus("❌ 读取文档失败，文档可能已关闭", "Red");
			SegmentsList.Clear();
			PiecesTotal = 0;
			return;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			UpdateStatus("⚠\ufe0f 文档内容为空", "Orange");
			SegmentsList.Clear();
			PiecesTotal = 0;
			return;
		}
		List<string> list = new List<string>();
		int num = 1000;
		StringBuilder stringBuilder = new StringBuilder();
		int num2 = 0;
		string[] array = text.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
		string[] array2 = array;
		checked
		{
			foreach (string text2 in array2)
			{
				string value = text2 + "\r\n";
				int num3 = GlobalVariables.CountWords(value);
				if (num2 + num3 > num && stringBuilder.Length > 0)
				{
					list.Add(stringBuilder.ToString());
					stringBuilder.Clear();
					num2 = 0;
				}
				stringBuilder.Append(value);
				num2 += num3;
			}
			if (stringBuilder.Length > 10)
			{
				list.Add(stringBuilder.ToString());
			}
			foreach (string item in list)
			{
				SegmentsList.Add(new DocumentSegment
				{
					Content = item
				});
				System.Windows.Forms.Application.DoEvents();
			}
			try
			{
				if (SegmentsList.Count > 0)
				{
					string content = SegmentsList[0].Content;
					FirstLine = content.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
					char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
					char[] array3 = invalidFileNameChars;
					foreach (char c in array3)
					{
						FirstLine = FirstLine.Replace(c.ToString(), "");
					}
					FirstLine = FirstLine.Trim();
					if (FirstLine.Length > 50)
					{
						FirstLine = FirstLine.Substring(0, 50) + "…";
					}
				}
			}
			catch (Exception)
			{
				FirstLine = "无标题";
			}
			try
			{
				MoveToDocumentStart();
			}
			catch (Exception)
			{
			}
			PiecesTotal = SegmentsList.Count;
			UpdateStatus("✅ 全文已拆分：共 " + Conversions.ToString(SegmentsList.Count) + " 个片段，AI正在校对...", "Green");
		}
	}

	/// <summary>
	/// 更新进度条标签的方块进度显示。
	/// </summary>
	private void setProgress(double progressN)
	{
		try
		{
			int blockCount = checked((int)Math.Round(progressN * 10.0));
			lblProgress.Text = new string('▄', blockCount);
			lblProgress.ForeColor = Color.Green;
		}
		catch (Exception)
		{
		}
	}

	private async void SendNextSegment()
	{
		if (currentSendIndex >= articleSegments.Count)
		{
			UpdateStatus("✅ 所有片段AI审校完成！", "Green");
			Interaction.MsgBox("全部处理完毕！");
			return;
		}
		checked
		{
			PiecesN = currentSendIndex + 1;
			string userInput = articleSegments[currentSendIndex];
			UpdateStatus("✅ 已拆成" + Conversions.ToString(SegmentsList.Count) + "片段，约等" + Conversions.ToString(SegmentsList.Count * 16) + "秒。", "Green");
			SendToAI(userInput);
			currentSendIndex++;
			await Task.Delay(1500);
			SendNextSegment();
		}
	}

	private void MoveToDocumentStart()
	{
		try
		{
			if (currentSelection != null && NewLateBinding.LateGet(currentSelection, null, "Document", new object[0], null, null, null) != null)
			{
				NewLateBinding.LateCall(currentSelection, null, "HomeKey", new object[1] { 6 }, null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(currentSelection, null, "Collapse", new object[0], null, null, null, IgnoreReturn: true);
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task ProcessSingleSegmentAsync(string content, RichTextBox rtb)
	{
		await Task.Run(checked(() =>
		{
			DateTime now = DateTime.Now;
			int tokenUsed = 0;
			try
			{
				if (string.IsNullOrWhiteSpace(content))
				{
					rtb.Invoke((MethodInvoker)(() =>
					{
						rtb.AppendText("【无内容】");
					}));
					return;
				}
				int num = GlobalVariables.CountWords(content);
				int num2 = (int)Math.Round((double)num / 200.0 * (double)GlobalVariables.AnswerRate);
				string value = GlobalVariables.systemPrompt.Replace("10条", $"{num2}条").Replace("20条", $"{num2 * 2}条");
				ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
				List<Dictionary<string, object>> value2 = new List<Dictionary<string, object>>
				{
					new Dictionary<string, object>
					{
						{ "role", "system" },
						{ "content", value }
					},
					new Dictionary<string, object>
					{
						{ "role", "user" },
						{ "content", content }
					}
				};
				Dictionary<string, object> obj = new Dictionary<string, object>
				{
					{
						"model",
						GlobalVariables.AIversion
					},
					{ "messages", value2 },
					{
						"temperature",
						GlobalVariables.temperature
					},
					{
						"max_tokens",
						GlobalVariables.maxTokens
					},
					{ "stream", false },
					{
						"thinking",
						new Dictionary<string, string> { { "type", "disabled" } }
					}
				};
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				string text = javaScriptSerializer.Serialize(obj);
				Debug.WriteLine($"请求URL: {GlobalVariables.apiUrl}");
				Debug.WriteLine($"请求数据: {text}");
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(GlobalVariables.apiUrl);
				httpWebRequest.Method = "POST";
				httpWebRequest.ContentType = "application/json; charset=utf-8";
				httpWebRequest.Headers.Add("Authorization", "Bearer " + GlobalVariables.apiKey);
				httpWebRequest.Timeout = 300000;
				httpWebRequest.KeepAlive = false;
				httpWebRequest.ProtocolVersion = HttpVersion.Version11;
				byte[] bytes = Encoding.UTF8.GetBytes(text);
				httpWebRequest.ContentLength = bytes.Length;
				using (Stream stream = httpWebRequest.GetRequestStream())
				{
					stream.Write(bytes, 0, bytes.Length);
				}
				using WebResponse webResponse = httpWebRequest.GetResponse();
				using Stream stream2 = webResponse.GetResponseStream();
				using StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8);
				string text2 = streamReader.ReadToEnd();
				try
				{
					JavaScriptSerializer javaScriptSerializer2 = new JavaScriptSerializer();
					Dictionary<string, object> dictionary = javaScriptSerializer2.Deserialize<Dictionary<string, object>>(text2);
					if (dictionary != null && dictionary.ContainsKey("choices") && dictionary["choices"] is ArrayList { Count: >0 } arrayList && arrayList[0] is Dictionary<string, object> dictionary2 && dictionary2.ContainsKey("message") && dictionary2["message"] is Dictionary<string, object> dictionary3 && dictionary3.ContainsKey("content"))
					{
						string value3 = dictionary3["content"].ToString();
						if (!string.IsNullOrEmpty(value3))
						{
							rtb.Invoke((MethodInvoker)(() =>
							{
								rtb.AppendText(value3);
								rtb.ScrollToCaret();
							}));
						}
					}
					if (dictionary != null && dictionary.ContainsKey("usage") && dictionary["usage"] is Dictionary<string, object> dictionary4 && dictionary4.ContainsKey("total_tokens"))
					{
						tokenUsed = (int)Math.Round(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dictionary4["total_tokens"])));
					}
					AccumulateSegmentUsage(tokenUsed, (long)Math.Round((DateTime.Now - now).TotalMilliseconds));
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
					Debug.WriteLine($"JSON解析错误: {ex2.Message}");
					Debug.WriteLine($"错误数据: {text2}");
				}
			}
			catch (WebException ex3)
			{
				WebException ex4 = ex3;
				string text3 = "网络错误";
				string text4 = "";
				try
				{
					if (ex4.Response != null)
					{
						text4 = $"状态码: {((HttpWebResponse)ex4.Response).StatusCode}";
						using StreamReader streamReader2 = new StreamReader(ex4.Response.GetResponseStream());
						text3 = streamReader2.ReadToEnd();
					}
				}
				catch (Exception)
				{
				}
				string message = $"【HTTP错误】{ex4.Message}";
				if (!string.IsNullOrEmpty(text4))
				{
					message += $" - {text4}";
				}
				if (!string.IsNullOrEmpty(text3) && Operators.CompareString(text3, "网络错误", TextCompare: false) != 0)
				{
					message += $" - 详情: {text3}";
				}
				rtb.Invoke((MethodInvoker)(() =>
				{
					rtb.AppendText(message);
				}));
				Debug.WriteLine(message);
			}
			catch (Exception ex5)
			{
				Exception ex6 = ex5;
				string message2 = $"【错误】{ex6.Message}";
				if (ex6.InnerException != null)
				{
					message2 += $" - 内部错误: {ex6.InnerException.Message}";
				}
				rtb.Invoke((MethodInvoker)(() =>
				{
					rtb.AppendText(message2);
				}));
				Debug.WriteLine(message2);
			}
		}));
	}

	/// <summary>
	/// 汇总所有片段的 AI 二审结果，执行本地幻觉拦截、格式修复与差异高亮后存入 GlobalVariables.edits。
	/// </summary>
	private void SummarizeAllAIEdits()
	{
		GlobalVariables.edits.Clear();
		int segmentIndex = 0;
		if (SegmentsList == null || SegmentsList.Count == 0)
		{
			UpdateStatus("无片段可解析", "Blue");
			return;
		}
		int parsedLineCount = 0;
		checked
		{
			foreach (DocumentSegment segment in SegmentsList)
			{
				string feedbackText = segment.AIFeedback?.Trim();
				segmentIndex++;
				if (string.IsNullOrWhiteSpace(feedbackText))
				{
					continue;
				}
				try
				{
					string[] feedbackLines = feedbackText.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);
					foreach (string reviewLine in feedbackLines)
					{
						if (string.IsNullOrWhiteSpace(reviewLine) || !reviewLine.Contains("→"))
						{
							continue;
						}
						TextFormattingHelper.FixReviewMissingBrackets(reviewLine);
						if (TextFormattingHelper.IsHallucination(reviewLine))
						{
							continue;
						}
						string[] arrowParts = reviewLine.Split(new string[1] { "→" }, StringSplitOptions.None);
						if (arrowParts.Length < 2)
						{
							continue;
						}
						string findText = CommonFunctions.GetBetween(arrowParts[0].Trim(), "【", "】");
						string rightPart = arrowParts[1].Trim();
						string replacedText = CommonFunctions.GetBetween(rightPart, "【", "】");

						string editReason = "";
						if (rightPart.Contains("。理由："))
						{
							editReason = rightPart.Split(new string[1] { "。理由：" }, StringSplitOptions.None)[1];
							if (editReason.Contains("。决定："))
							{
								editReason = editReason.Split(new string[1] { "。决定：" }, StringSplitOptions.None)[0].Trim();
							}
						}

						string decision = "";
						if (rightPart.Contains("决定："))
						{
							decision = CommonFunctions.GetBetween(rightPart.Split(new string[1] { "决定：" }, StringSplitOptions.None)[1], "〖", "〗");
						}

						string suggest = "";
						if (rightPart.Contains("建议："))
						{
							suggest = CommonFunctions.GetBetween(rightPart.Split(new string[1] { "建议：" }, StringSplitOptions.None)[1], "〖", "〗");
						}

						if (Operators.CompareString(decision, "不改", TextCompare: false) != 0
							&& Operators.CompareString(findText, "", TextCompare: false) != 0
							&& Operators.CompareString(replacedText, "", TextCompare: false) != 0
							&& Operators.CompareString(findText, replacedText, TextCompare: false) != 0
							&& !GlobalVariables.isErrorProof(editReason)
							&& !ChineseCharsHaveSpace(findText))
						{
							replacedText = TextFormattingHelper.FormatCitationSuperscript(replacedText);
							replacedText = TextFormattingHelper.AutoFormatChemicalFormula(replacedText);
							replacedText = TextFormattingHelper.AddHighlightByCompare(findText, replacedText);
							GlobalVariables.edits.Add(new Dictionary<string, string>
							{
								{ "findText", findText.Trim() },
								{ "replacedText", replacedText.Trim() },
								{ "editReason", editReason.Trim() },
								{ "decision", decision.Trim() },
								{ "suggest", suggest.Trim() }
							});
						}
						parsedLineCount++;
					}
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
				}
			}
			Review();
		}
	}

	private void Review()
	{
		if (GlobalVariables.edits.Count == 0)
		{
			Interaction.MsgBox("请先解析汇总！");
			return;
		}
		if (GlobalVariables.edits.Count == 0)
		{
			MessageBox.Show("无审核内容");
			return;
		}
		currentIndex = 0;
		ShowCurrentRecord();
	}

	private async void StartBatchConcurrentSend(string actionLabel = "")
	{
		if (SegmentsList.Count == 0)
		{
			UpdateStatus("⚠\ufe0f 没有可发送的片段", "Red");
			return;
		}
		ResetSegmentUsage();
		PiecesTotal = SegmentsList.Count;
		currentBatch = 0;
		btnStart.Enabled = false;
		int num = 3;
		int count = SegmentsList.Count;
		checked
		{
			_ = (int)Math.Ceiling((double)count / (double)num);
			DateTime now = DateTime.Now;
			try
			{
				int num2 = SegmentsList.Count - 1;
				int num3 = num;
				for (int i = 0; ((num3 >> 31) ^ i) <= ((num3 >> 31) ^ num2); i += num3)
				{
					currentBatch++;
					rtb1.Clear();
					rtb2.Clear();
					rtb3.Clear();
					rtb4.Clear();
					rtb5.Clear();
					await Task.Delay(2000);
					List<int> list = new List<int>();
					int num4 = num - 1;
					for (int j = 0; j <= num4; j++)
					{
						if (i + j < count)
						{
							list.Add(i + j);
						}
					}
					List<Task> list2 = new List<Task>();
					unchecked
					{
						foreach (int item in list)
						{
							int num5 = item;
							RichTextBox rtb = null;
							switch (num5 % num)
							{
							case 0:
								rtb = rtb1;
								break;
							case 1:
								rtb = rtb2;
								break;
							case 2:
								rtb = rtb3;
								break;
							case 3:
								rtb = rtb4;
								break;
							case 4:
								rtb = rtb5;
								break;
							}
							list2.Add(ProcessSingleSegmentAsync(SegmentsList[num5].Content, rtb));
						}
						await Task.WhenAll(list2);
						foreach (int item2 in list)
						{
							switch (item2 % num)
							{
							case 0:
								SegmentsList[item2].AIFeedback = (string.IsNullOrWhiteSpace(rtb1.Text) ? "无返回" : rtb1.Text);
								break;
							case 1:
								SegmentsList[item2].AIFeedback = (string.IsNullOrWhiteSpace(rtb2.Text) ? "无返回" : rtb2.Text);
								break;
							case 2:
								SegmentsList[item2].AIFeedback = (string.IsNullOrWhiteSpace(rtb3.Text) ? "无返回" : rtb3.Text);
								break;
							case 3:
								SegmentsList[item2].AIFeedback = (string.IsNullOrWhiteSpace(rtb4.Text) ? "无返回" : rtb4.Text);
								break;
							case 4:
								SegmentsList[item2].AIFeedback = (string.IsNullOrWhiteSpace(rtb5.Text) ? "无返回" : rtb5.Text);
								break;
							}
						}
					}
				}
				_ = (int)Math.Round((DateTime.Now - now).TotalSeconds);
				UpdateStatus("AI一审结束，AI二审开始...");
				Debug.Print("AI一审结束，AI二审开始...");
				ProcessAllSegmentsWithAI(actionLabel);
				Debug.Print("AI二审已结束");
				SummarizeAllAIEdits();
				if (cboxAuto.Checked)
				{
					btnReplaceAll.Enabled = false;
					EditDocEx(fromStart: true);
				}
				else
				{
					btnReplaceAll.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				UpdateStatus("处理异常：" + ex3.Message, "Red");
			}
			finally
			{
				btnStart.Enabled = true;
			}
		}
	}

	/// <summary>
	/// AI 二审：将所有片段的一审结果逐一提交给复审提示词，过滤幻觉与无效建议并上报统计。
	/// </summary>
	private void ProcessAllSegmentsWithAI(string actionLabel = "")
	{
		if (SegmentsList == null || SegmentsList.Count == 0)
		{
			MessageBox.Show("没有可处理的片段");
			return;
		}
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		if (!CheckAndRecordUsage(SegmentsList.Count))
		{
			return;
		}
		checked
		{
			int lastIndex = SegmentsList.Count - 1;
			for (int i = 0; i <= lastIndex; i++)
			{
				DocumentSegment segment = SegmentsList[i];
				if (segment != null)
				{
					string primaryFeedback = segment.AIFeedback;
					if (!string.IsNullOrWhiteSpace(primaryFeedback))
					{
						UpdateStatus($"程序正在复审：{i + 1}/{SegmentsList.Count}", "Green");
						setProgress((double)(i + 1) / (double)SegmentsList.Count);
						System.Windows.Forms.Application.DoEvents();
						string reviewedFeedback = (segment.AIFeedback = SendToAI_NoStream(GlobalVariables.SecondaryReviewPrompt_Simple2, primaryFeedback));
						Debug.Print("=AI二审=====================================");
						Debug.Print(reviewedFeedback);
						Debug.Print("======================================");
					}
				}
			}
			int totalCount = SegmentsList.Count;
			int durationSeconds = (int)Math.Round((double)TaskDurationMs / 1000.0);
			int tokenUsed = (int)TaskTokenUsed;
			string logAction = actionLabel;
			if (string.IsNullOrEmpty(logAction))
			{
				logAction = (cboxAuto.Checked ? "全自动" : "批发送");
			}
			UpdateStatus("AI二审已完成！");
		}
	}

	private bool CheckAndRecordUsage(int recordCount)
	{
		checked
		{
			if (GlobalVariables.isYourAPI)
			{
				GlobalVariables.TAEN += recordCount;
				Interaction.SaveSetting("MyApp", "bin", "TAEN", Conversions.ToString(GlobalVariables.TAEN));
				return true;
			}
			if (GlobalVariables.apiN - GlobalVariables.TAEN <= 0)
			{
				Focus();
				Interaction.MsgBox("程序预置的开发者在DeepSeek申请的公用API密钥已过期，为了保障您使用deepseek API接口的私密性、稳定性、高效性，请从https://www.deepseek.com 官网右上角【API开放平台】申请您私有的API密钥，填入本程序【设置】菜单中的deepseek API输入框，更新后可继续使用。", MsgBoxStyle.OkOnly, GlobalVariables.softNameEN + GlobalVariables.softVersion);
				MyProject.Forms.Form2.Show();
				return false;
			}
			GlobalVariables.TAEN += recordCount;
			Interaction.SaveSetting("MyApp", "bin", "TAEN", Conversions.ToString(GlobalVariables.TAEN));
			return true;
		}
	}

	private string SendToAI_NoStream(string systemPrompt, string userPrompt)
	{
		DateTime now = DateTime.Now;
		int tokenUsed = 0;
		checked
		{
			try
			{
				List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
				list.Add(new Dictionary<string, string>
				{
					{ "role", "system" },
					{ "content", systemPrompt }
				});
				list.Add(new Dictionary<string, string>
				{
					{ "role", "user" },
					{ "content", userPrompt }
				});
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				dictionary.Add("model", "deepseek-chat");
				dictionary.Add("messages", list);
				dictionary.Add("temperature", 0.7);
				dictionary.Add("max_tokens", GlobalVariables.maxTokens);
				dictionary.Add("stream", false);
				dictionary.Add("thinking", new Dictionary<string, string> { { "type", "disabled" } });
				JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
				string s = javaScriptSerializer.Serialize(dictionary);
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(GlobalVariables.apiUrl);
				httpWebRequest.Method = "POST";
				httpWebRequest.ContentType = "application/json";
				httpWebRequest.Headers.Add("Authorization", "Bearer " + GlobalVariables.apiKey);
				httpWebRequest.ContentLength = bytes.Length;
				using (Stream stream = httpWebRequest.GetRequestStream())
				{
					stream.Write(bytes, 0, bytes.Length);
				}
				using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
				using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
				string input = streamReader.ReadToEnd();
				Dictionary<string, object> dictionary2 = javaScriptSerializer.Deserialize<Dictionary<string, object>>(input);
				if (dictionary2 != null && dictionary2.ContainsKey("choices") && dictionary2["choices"] is IEnumerable enumerable)
				{
					foreach (object item in enumerable)
					{
						object objectValue = RuntimeHelpers.GetObjectValue(item);
						if (!(objectValue is Dictionary<string, object> dictionary3) || !dictionary3.ContainsKey("message") || !(dictionary3["message"] is Dictionary<string, object> dictionary4) || !dictionary4.ContainsKey("content"))
						{
							continue;
						}
						if (dictionary2.ContainsKey("usage") && dictionary2["usage"] is Dictionary<string, object> dictionary5 && dictionary5.ContainsKey("total_tokens"))
						{
							tokenUsed = (int)Math.Round(Convert.ToDouble(RuntimeHelpers.GetObjectValue(dictionary5["total_tokens"])));
						}
						AccumulateSegmentUsage(tokenUsed, (long)Math.Round((DateTime.Now - now).TotalMilliseconds));
						return dictionary4["content"].ToString();
					}
				}
			}
			catch (Exception ex)
			{
				return "处理出错： " + ex.Message;
			}
			AccumulateSegmentUsage(tokenUsed, (long)Math.Round((DateTime.Now - now).TotalMilliseconds));
			return "";
		}
	}

	private string SendToAISync(string userInput)
	{
		checked
		{
			string result;
			if (string.IsNullOrWhiteSpace(userInput))
			{
				result = "";
			}
			else
			{
				try
				{
					int num = GlobalVariables.CountWords(userInput);
					int num2 = (int)Math.Round((double)num / 200.0 * (double)GlobalVariables.AnswerRate);
					string value = GlobalVariables.systemPrompt.Replace("10条", $"{num2}条").Replace("20条", $"{num2 * 2}条");
					ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
					List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
					list.Add(new Dictionary<string, string>
					{
						{ "role", "system" },
						{ "content", value }
					});
					list.Add(new Dictionary<string, string>
					{
						{ "role", "user" },
						{ "content", userInput }
					});
					Dictionary<string, object> dictionary = new Dictionary<string, object>();
					dictionary.Add("model", "deepseek-chat");
					dictionary.Add("messages", list);
					dictionary.Add("temperature", GlobalVariables.temperature);
					dictionary.Add("max_tokens", GlobalVariables.maxTokens);
					dictionary.Add("stream", false);
					dictionary.Add("thinking", new Dictionary<string, string> { { "type", "disabled" } });
					Dictionary<string, object> obj = dictionary;
					string s = new JavaScriptSerializer().Serialize(obj);
					HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(GlobalVariables.apiUrl);
					httpWebRequest.Method = "POST";
					httpWebRequest.ContentType = "application/json";
					httpWebRequest.Headers.Add("Authorization", "Bearer " + GlobalVariables.apiKey);
					httpWebRequest.Timeout = 300000;
					byte[] bytes = Encoding.UTF8.GetBytes(s);
					httpWebRequest.ContentLength = bytes.Length;
					using (new MemoryStream())
					{
						httpWebRequest.GetRequestStream().Write(bytes, 0, bytes.Length);
						using WebResponse webResponse = httpWebRequest.GetResponse();
						using Stream stream = webResponse.GetResponseStream();
						using StreamReader streamReader = new StreamReader(stream);
						string text = streamReader.ReadToEnd();
						result = "【AI 返回】" + text;
					}
				}
				catch (Exception ex)
				{
					Exception ex2 = ex;
					result = "【请求失败：】" + ex2.Message;
				}
			}
			return result;
		}
	}

	private void AutoCheck()
	{
		collectDocx();
		if (currentSelection == null)
		{
			UpdateStatus("❌ 未检测到打开的 Word/WPS 文档", "Red");
			return;
		}
		MoveToDocumentStart();
		LoadAllSegmentsToArray();
		if (SegmentsList.Count == 0)
		{
			UpdateStatus("⚠\ufe0f 文档内容为空或读取失败，请检查", "Red");
		}
		else
		{
			StartBatchConcurrentSend();
		}
	}

	/// <summary>
	/// 将手动输入框 rtbNote1 中的文本按 1000 词/字上限拆分为 SegmentsList 片段。
	/// </summary>
	private void LoadRtbSegmentsToArray()
	{
		checked
		{
			try
			{
				SegmentsList.Clear();
				GlobalVariables.edits.Clear();
				endOfDocumentCount = 0;
				isEndofDoc = false;

				string inputText = rtbNote1.Text.Trim();
				rtbNote1.Visible = false;
				if (string.IsNullOrWhiteSpace(inputText))
				{
					UpdateStatus("⚠\ufe0f 请先在文本框中粘贴内容", "Orange");
					return;
				}

				const int maxSegmentWords = 1000;
				List<string> rawSegments = new List<string>();
				StringBuilder segmentBuilder = new StringBuilder();
				int currentWordCount = 0;

				string[] lines = inputText.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
				foreach (string line in lines)
				{
					string lineWithNewline = line + "\r\n";
					int lineWords = GlobalVariables.CountWords(lineWithNewline);
					if (currentWordCount + lineWords > maxSegmentWords && segmentBuilder.Length > 0)
					{
						rawSegments.Add(segmentBuilder.ToString());
						segmentBuilder.Clear();
						currentWordCount = 0;
					}
					segmentBuilder.Append(lineWithNewline);
					currentWordCount += lineWords;
				}

				if (segmentBuilder.Length > 10)
				{
					rawSegments.Add(segmentBuilder.ToString());
				}

				foreach (string segmentContent in rawSegments)
				{
					SegmentsList.Add(new DocumentSegment { Content = segmentContent });
					System.Windows.Forms.Application.DoEvents();
				}

				if (SegmentsList.Count > 0)
				{
					string firstContent = SegmentsList[0].Content;
					FirstLine = firstContent.Split(new string[3] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
					foreach (char invalidChar in Path.GetInvalidFileNameChars())
					{
						FirstLine = FirstLine.Replace(invalidChar.ToString(), "");
					}
					FirstLine = FirstLine.Trim();
					if (FirstLine.Length > 50)
					{
						FirstLine = FirstLine.Substring(0, 50) + "…";
					}
				}

				PiecesTotal = SegmentsList.Count;
				UpdateStatus($"✅ 手动文本已拆分：{SegmentsList.Count + 1}个片段，AI正在审校。", "Green");
			}
			catch (Exception)
			{
			}
		}
	}

	/// <summary>
	/// 单发送入口：确保已连接 Word/WPS 后将当前选区/输入框文本分段并启动并发审校。
	/// </summary>
	private void OneCheck()
	{
		try
		{
			if (currentSelection == null)
			{
				collectDocx();
				if (currentSelection == null)
				{
					Interaction.MsgBox("无法创建临时 Word 文档，请检查 Word/WPS 是否安装正常。", MsgBoxStyle.Critical);
					return;
				}
			}
			LoadRtbSegmentsToArray();
			if (SegmentsList.Count > 0)
			{
				StartBatchConcurrentSend("单发送");
			}
		}
		catch (Exception)
		{
		}
	}

	private void TestDeepSeekApiOnStartup()
	{
		Task.Run(() =>
		{
			bool flag = false;
			try
			{
				flag = TestDeepSeekOnce();
			}
			catch (Exception)
			{
				flag = false;
			}
			if (!flag)
			{
				Invoke((MethodInvoker)(() =>
				{
					Interaction.MsgBox("API key不可用，请前往DeepSeek官网开放平台查询是否欠费，充值后立即可用。", MsgBoxStyle.Exclamation, GlobalVariables.softNameEN + GlobalVariables.softVersion);
					try
					{
						Process.Start("https://platform.deepseek.com/");
					}
					catch (Exception)
					{
					}
				}));
			}
		});
	}

	private bool TestDeepSeekOnce()
	{
		bool result;
		try
		{
			ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
			List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
			list.Add(new Dictionary<string, string>
			{
				{ "role", "user" },
				{ "content", "ping" }
			});
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("model", "deepseek-chat");
			dictionary.Add("messages", list);
			dictionary.Add("temperature", 0);
			dictionary.Add("max_tokens", 1);
			dictionary.Add("stream", false);
			JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
			string s = javaScriptSerializer.Serialize(dictionary);
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(GlobalVariables.apiUrl);
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/json";
			httpWebRequest.Headers.Add("Authorization", "Bearer " + GlobalVariables.apiKey);
			httpWebRequest.Timeout = 15000;
			httpWebRequest.ReadWriteTimeout = 15000;
			httpWebRequest.ContentLength = bytes.Length;
			using (Stream stream = httpWebRequest.GetRequestStream())
			{
				stream.Write(bytes, 0, bytes.Length);
			}
			using HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			if (httpWebResponse.StatusCode != HttpStatusCode.OK)
			{
				result = false;
			}
			else
			{
				using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
				string input = streamReader.ReadToEnd();
				result = javaScriptSerializer.Deserialize<Dictionary<string, object>>(input)?.ContainsKey("choices") ?? false;
			}
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

}
