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
/// 本地日志记录、使用统计上报、在线更新检查与授权辅助。
/// </summary>
public partial class ChunlinAIEditor
{
	private void InitializeLogFile()
	{
		appName = "【林智编】审改报告[" + DateTime.Now.ToString("yyyy-M-d-H") + "]";
		logFilePath = Path.Combine(System.Windows.Forms.Application.StartupPath, appName + ".txt");
		string noteStr = Conversions.ToString(DateTime.Now) + "\r\nAI工具：" + GlobalVariables.softNameEN + GlobalVariables.softVersion + "(" + GlobalVariables.AIversion + ")\r\n";
		LogEntry("", "", noteStr);
	}

	private void Initialize_declined_LogFile()
	{
		htmlTemplate = rtbReportTemplate.Text;
		EditTemplate = rtbEditTemplate.Text;
		IndexTemplate = rtbIndexTemplate.Text;
		appName = "【林智编】不改记录[" + GlobalVariables.softID + "]";
		declinedLogFilePath = Path.Combine(System.Windows.Forms.Application.StartupPath, appName + ".txt");
		string text = Conversions.ToString(DateTime.Now) + "\r\nAI工具：" + GlobalVariables.softNameEN + GlobalVariables.softVersion + "(" + GlobalVariables.AIversion + ")(" + GlobalVariables.softID + ")\r\n提示：本日志记录AI的错误记录（不改）,建议定期发给【林智编】开发者，更新知识库。\r\n";
		declined_LogEntry("");
	}

	private void WriteLog()
	{
		string text = "";
		string text2 = "";
		int num = 0;
		int num2 = 0;
		checked
		{
			foreach (Dictionary<string, string> edit in GlobalVariables.edits)
			{
				string text5 = edit["findText"].Trim();
				string inputStr = edit["replacedText"].Trim();
				string right = edit["editReason"];
				string text6 = edit["decision"];
				string left = edit["suggest"];
				bool flag = Operators.ConditionalCompareObjectEqual(text5, ClearSymbol(inputStr), TextCompare: false);
				if ((Operators.CompareString(text6, "不改", TextCompare: false) == 0) & !flag)
				{
					num2++;
					text = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text + Conversions.ToString(num2) + ". 【" + text5 + "】不用改为【", ClearSymbol(inputStr)), "】"), "\r\n"));
				}
				if ((Operators.CompareString(text6, "改", TextCompare: false) == 0) | (Operators.CompareString(text6, "可改", TextCompare: false) == 0))
				{
					num++;
					text2 = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(text2 + Conversions.ToString(num) + ". 【" + text5 + "】→【", ClearSymbol(inputStr)), "】。理由："), right), "。决定："), text6), "。"));
					if (Operators.CompareString(left, "需核", TextCompare: false) == 0)
					{
						text2 += "建议：需人工审核。";
					}
					text2 += "\r\n";
				}
			}
			double num3 = Math.Round((double)num2 / (double)GlobalVariables.edits.Count * 100.0, 1);
			string text7 = "不改率：" + Conversions.ToString(num2) + "/" + Conversions.ToString(GlobalVariables.edits.Count) + " = " + Conversions.ToString(num3) + "%";
			appName = "【林智编】不改记录[" + GlobalVariables.softID + "]";
			declinedLogFilePath = Path.Combine(System.Windows.Forms.Application.StartupPath, appName + ".txt");
			text = "批号[" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "]  " + text7 + "\r\n" + text + "\r\n";
			if (File.Exists(declinedLogFilePath))
			{
				File.AppendAllText(declinedLogFilePath, Environment.NewLine);
			}
			else
			{
				File.Create(declinedLogFilePath).Close();
			}
			File.AppendAllText(declinedLogFilePath, text);
			appName = "【林智编】审改报告[" + DateTime.Now.ToString("yyyy-MM-dd") + "]";
			logFilePath = Path.Combine(System.Windows.Forms.Application.StartupPath, appName + ".txt");
			text2 = "批号[" + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + "]  " + text7 + "\r\n" + text2 + "\r\n";
			if (File.Exists(logFilePath))
			{
				File.AppendAllText(logFilePath, Environment.NewLine);
			}
			else
			{
				File.Create(logFilePath).Close();
			}
			File.AppendAllText(logFilePath, text2);
		}
	}

	/// <summary>
	/// 将单条审校记录写入本地日志文件。
	/// </summary>
	private void LogEntry(string originalText, string aiReply, string NoteStr)
	{
		try
		{
			if (File.Exists(logFilePath))
			{
				File.AppendAllText(logFilePath, Environment.NewLine);
			}
			else
			{
				File.Create(logFilePath).Close();
			}

			string entryLine = "【" + originalText + "】→【" + aiReply + "】。理由：" + NoteStr + "\r\n";
			if ((Operators.CompareString(originalText, "", TextCompare: false) != 0) & (Operators.CompareString(aiReply, "", TextCompare: false) != 0))
			{
				File.AppendAllText(logFilePath, entryLine);
			}
			File.AppendAllText(logFilePath, entryLine);
		}
		catch (Exception)
		{
		}
	}

	/// <summary>
	/// 将被拒绝/跳过的 AI 修改建议写入拒绝日志。
	/// </summary>
	private void declined_LogEntry(string AI_Eidit)
	{
		try
		{
			if (File.Exists(declinedLogFilePath))
			{
				File.AppendAllText(declinedLogFilePath, Environment.NewLine);
			}
			else
			{
				File.Create(declinedLogFilePath).Close();
			}
			File.AppendAllText(declinedLogFilePath, AI_Eidit);
		}
		catch (Exception)
		{
		}
	}

	private bool IsExpired()
	{
		return false;
	}

	public string ExtractTime(string jsonString, string key)
	{
		string pattern = $"'{Regex.Escape(key)}':'([^']*)'";
		Regex regex = new Regex(pattern);
		Match match = regex.Match(jsonString);
		if (match.Success)
		{
			return match.Groups[1].Value;
		}
		return "Not found";
	}

	private void CheckUpdateAsync()
	{
	}

	private int CompareVersion(string v1, string v2)
	{
		v1 = v1.Trim().ToLower().Replace("v", "");
		v2 = v2.Trim().ToLower().Replace("v", "");
		checked
		{
			int result;
			try
			{
				string[] array = v1.Split('.');
				string[] array2 = v2.Split('.');
				int num = Math.Max(array.Length, array2.Length) - 1;
				int num2 = 0;
				while (true)
				{
					if (num2 <= num)
					{
						int num3 = ((num2 < array.Length) ? int.Parse(array[num2]) : 0);
						int num4 = ((num2 < array2.Length) ? int.Parse(array2[num2]) : 0);
						if (num3 > num4)
						{
							result = 1;
							break;
						}
						if (num3 < num4)
						{
							result = -1;
							break;
						}
						num2++;
						continue;
					}
					result = 0;
					break;
				}
			}
			catch (Exception)
			{
				result = string.Compare(v1, v2);
			}
			return result;
		}
	}

	private void lblUpdateNotify_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(updateDownloadUrl))
		{
			try
			{
				Process.Start(updateDownloadUrl);
				UpdateStatus("正在打开下载链接...", "Green");
				TimerNotifyFlash.Enabled = false;
				lblUpdateNotify.BackColor = Color.Transparent;
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				UpdateStatus("打开下载链接失败: " + ex2.Message, "Red");
			}
		}
	}

	private void TimerNotifyFlash_Tick(object sender, EventArgs e)
	{
		if (updateNotifyFlashCount % 2 == 0)
		{
			lblUpdateNotify.BackColor = Color.LightPink;
		}
		else
		{
			lblUpdateNotify.BackColor = Color.Transparent;
		}
		checked
		{
			updateNotifyFlashCount++;
			if (updateNotifyFlashCount > 10)
			{
				TimerNotifyFlash.Enabled = false;
				lblUpdateNotify.BackColor = Color.Transparent;
				updateNotifyFlashCount = 0;
			}
		}
	}

	public void SendUsageLog(string actionStr, int pointsUsed = 0, int durationSeconds = 0, int tokenUsed = 0)
	{
	}

	private string GetLocalIPAddress()
	{
		string result;
		try
		{
			string hostName = Dns.GetHostName();
			IPAddress[] hostAddresses = Dns.GetHostAddresses(hostName);
			IPAddress[] array = hostAddresses;
			int num = 0;
			while (true)
			{
				if (num < array.Length)
				{
					IPAddress iPAddress = array[num];
					if (iPAddress.AddressFamily == AddressFamily.InterNetwork)
					{
						result = iPAddress.ToString();
						break;
					}
					num = checked(num + 1);
					continue;
				}
				result = "127.0.0.1";
				break;
			}
		}
		catch (Exception)
		{
			result = "unknown";
		}
		return result;
	}

	private string GetDiskSerialNumber()
	{
		string result;
		try
		{
			result = "TEST-SERIAL-NO";
		}
		catch (Exception)
		{
			result = "unknown";
		}
		return result;
	}

	public static Task<Dictionary<string, object>> VerifyKeyWithStats(string apiKey)
	{
		return Task.FromResult(new Dictionary<string, object>
		{
			["success"] = true,
			["message"] = "已禁用远程校验"
		});
	}

	private static async Task<string> GetJsonAsync(string url)
	{
		HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(url);
		httpWebRequest.Method = "GET";
		httpWebRequest.Timeout = 10000;
		using HttpWebResponse httpWebResponse = (HttpWebResponse)(await httpWebRequest.GetResponseAsync());
		using StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream());
		return await streamReader.ReadToEndAsync();
	}

	private static Dictionary<string, object> ParseJsonToDict(string json)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		try
		{
			dictionary["success"] = json.Contains("\"success\":true") || json.Contains("\"success\": true");
			dictionary["code"] = ExtractIntValue(json, "code");
			dictionary["message"] = ExtractStringValue(json, "message");
			dictionary["user_id"] = ExtractStringValue(json, "user_id");
			dictionary["product_code"] = ExtractStringValue(json, "product_code");
			dictionary["product_name"] = ExtractStringValue(json, "product_name");
			dictionary["expires_at"] = ExtractStringValue(json, "expires_at");
			dictionary["days_left"] = ExtractIntValue(json, "days_left");
			dictionary["is_member"] = ExtractIntValue(json, "is_member");
			dictionary["usage_count"] = ExtractIntValue(json, "usage_count");
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			dictionary["success"] = false;
			dictionary["message"] = "解析失败: " + ex2.Message;
		}
		return dictionary;
	}

	private static string ExtractStringValue(string json, string key)
	{
		string text = "\"" + key + "\":\"";
		int num = json.IndexOf(text);
		if (num == -1)
		{
			return "";
		}
		checked
		{
			num += text.Length;
			int num2 = json.IndexOf("\"", num);
			if (num2 == -1)
			{
				return "";
			}
			return json.Substring(num, num2 - num);
		}
	}

	private static int ExtractIntValue(string json, string key)
	{
		string text = "\"" + key + "\":";
		int num = json.IndexOf(text);
		if (num == -1)
		{
			return 0;
		}
		checked
		{
			for (num += text.Length; num < json.Length && json[num] == ' '; num++)
			{
			}
			int i;
			for (i = num; i < json.Length && (char.IsDigit(json[i]) || json[i] == '-'); i++)
			{
			}
			if (i == num)
			{
				return 0;
			}
			string s = json.Substring(num, i - num);
			int result = 0;
			int.TryParse(s, out result);
			return result;
		}
	}

	private string LoadApiKeyFromRegistry()
	{
		string result;
		try
		{
			result = Interaction.GetSetting("MyApp", "License", "ChunlinAPIkey");
		}
		catch (Exception)
		{
			result = "";
		}
		return result;
	}

}
