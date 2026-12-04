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
/// Word / WPS COM 互操作：文档连接、选区读取、高亮定位、替换与批注。
/// </summary>
public partial class ChunlinAIEditor
{
	private void WriteRtfToDocx(RichTextBox rtbSentence1, RichTextBox rtbNote1, string action)
	{
		string text = Path.Combine(System.Windows.Forms.Application.StartupPath, "EditedContent.docx");
		try
		{
			object objectValue = RuntimeHelpers.GetObjectValue(Interaction.CreateObject("Kwps.Application"));
			NewLateBinding.LateSet(objectValue, null, "Visible", new object[1] { true }, null, null);
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Documents", new object[0], null, null, null), null, "Add", new object[0], null, null, null));
			string data = $"{DateTime.Now}\r\nAI工具：{System.Windows.Forms.Application.ProductName} {System.Windows.Forms.Application.ProductVersion} ({GlobalVariables.AIversion})\r\n原句：{rtbSentence1.Rtf}\r\nAI回复：{rtbNote1.Rtf}\r\n操作：{action}\r\n";
			DataObject dataObject = new DataObject();
			dataObject.SetData(DataFormats.Rtf, autoConvert: true, data);
			Clipboard.Clear();
			Clipboard.SetDataObject(dataObject);
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Selection", new object[0], null, null, null), null, "Range", new object[0], null, null, null));
			NewLateBinding.LateCall(objectValue3, null, "Paste", new object[0], null, null, null, IgnoreReturn: true);
			object[] array = new object[1] { text };
			object[] array2 = array;
			bool[] array3 = new bool[1] { true };
			bool[] array4 = array3;
			NewLateBinding.LateCall(objectValue2, null, "SaveAs2", array, null, null, array3, IgnoreReturn: true);
			if (array4[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
			}
			NewLateBinding.LateCall(objectValue2, null, "Close", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(objectValue, null, "Quit", new object[0], null, null, null, IgnoreReturn: true);
			UpdateStatus("内容已成功写入到 DOCX 文件中。");
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("错误: " + ex2.Message);
		}
	}

	/// <summary>
	/// 将单句/单段文本连同系统提示词以流式（SSE）方式发送至 DeepSeek 接口并实时展示回复。
	/// </summary>
	private void ExtractDocumentInfo()
	{
		try
		{
			string input = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
			chineseTitle = ExtractDoc("标题：", "\\r");
			englishTitle = ExtractDoc("Title:", "\\r");
			chineseAbstract = ExtractDoc("摘要：", "\\r");
			englishAbstract = ExtractDoc("Abstract:", "\\r");
			chineseKeywords = ExtractDoc("关键词：", "\\r");
			englishKeywords = ExtractDoc("Keywords:", "\\r");
			chineseClassificationNumber = ExtractDoc("中图分类号：", "\\r");
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			MatchCollection matchCollection = Regex.Matches(input, "\\r图\\d+ [\\s\\S]*?\\r", RegexOptions.Multiline);
			foreach (Match item in matchCollection)
			{
				list.Add(item.Groups[0].Value.Trim());
			}
			MatchCollection matchCollection2 = Regex.Matches(input, "\\rFig[\\s\\S]*?\\d+[\\s\\S]*?\\r", RegexOptions.Multiline);
			foreach (Match item2 in matchCollection2)
			{
				list2.Add(item2.Groups[0].Value.Trim());
			}
			List<string> list3 = new List<string>();
			List<string> list4 = new List<string>();
			MatchCollection matchCollection3 = Regex.Matches(input, "\\r表\\d+[\\s\\S]*?\\r", RegexOptions.Multiline);
			foreach (Match item3 in matchCollection3)
			{
				list3.Add(item3.Groups[0].Value.Trim());
			}
			MatchCollection matchCollection4 = Regex.Matches(input, "\\rTable \\d+[\\s\\S]*?\\r", RegexOptions.Multiline);
			foreach (Match item4 in matchCollection4)
			{
				list4.Add(item4.Groups[0].Value.Trim());
			}
			string text = string.Join("\r\n", list) + "\r\n" + string.Join("\r\n", list2);
			string text2 = string.Join("\r\n", list3) + "\r\n" + string.Join("\r\n", list4);
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("文档访问错误: " + ex2.Message);
		}
	}

	private string ExtractDoc(string startStr, string endStr)
	{
		string input = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
		string pattern = startStr + "([\\s\\S]*?)" + endStr;
		Match match = Regex.Match(input, pattern, RegexOptions.Multiline);
		if (match.Success)
		{
			return match.Groups[1].Value.Trim();
		}
		return "";
	}

	private void ExtractTitles()
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
		string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
		if (array.Length >= 1)
		{
			chineseTitle = array[0].Trim();
		}
		checked
		{
			int num = array.Length - 1;
			for (int i = 1; i <= num; i++)
			{
				if (array[i].Trim().Length > 0)
				{
					englishTitle = array[i].Trim();
					break;
				}
			}
		}
	}

	private void ExtractAbstracts()
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
		string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
		checked
		{
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (array[i].Trim().StartsWith("摘要："))
				{
					chineseAbstract = array[i].Substring(3).Trim();
				}
				else if (array[i].Trim().StartsWith("Abstract:"))
				{
					englishAbstract = array[i].Substring(8).Trim();
				}
			}
		}
	}

	private void ExtractKeywords()
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
		string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
		checked
		{
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (array[i].Trim().StartsWith("关键词："))
				{
					chineseKeywords = array[i].Substring(3).Trim();
				}
				else if (array[i].Trim().StartsWith("Keywords:") || array[i].Trim().StartsWith("Key words:"))
				{
					englishKeywords = array[i].Substring(9).Trim();
				}
			}
		}
	}

	private void ExtractClassificationNumber()
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
		string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
		checked
		{
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (array[i].Trim().StartsWith("中图分类号："))
				{
					chineseClassificationNumber = array[i].Substring(6).Trim();
					break;
				}
			}
		}
	}

	private void ExtractChartTitles()
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
		string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
		checked
		{
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (array[i].Trim().StartsWith("图") || array[i].Trim().StartsWith("Figure") || array[i].Trim().StartsWith("Fig."))
				{
					string text2 = array[i].Trim();
					if (i + 1 < array.Length)
					{
						text2 = text2 + Environment.NewLine + array[i + 1].Trim();
					}
					chartTitles.Add(text2);
				}
			}
		}
	}

	private void ExtractSectionTitles()
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
		string[] array = text.Split(new string[1] { Environment.NewLine }, StringSplitOptions.None);
		checked
		{
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Regex.IsMatch(array[i].Trim(), "^\\d+(\\.\\d+)*$"))
				{
					sectionTitles.Add(array[i].Trim());
				}
			}
		}
	}

	private void OpenWpsMenuItem_Click(object sender, EventArgs e)
	{
		try
		{
			wpsApp = RuntimeHelpers.GetObjectValue(Interaction.GetObject(null, "Kwps.Application"));
			currentDoc = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(wpsApp, null, "ActiveDocument", new object[0], null, null, null));
			currentSelection = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(wpsApp, null, "Selection", new object[0], null, null, null));
			NewLateBinding.LateSet(currentSelection, null, "Start", new object[1] { 0 }, null, null);
			NewLateBinding.LateSet(currentSelection, null, "End", new object[1] { 0 }, null, null);
			ExtractTitles();
			ExtractAbstracts();
			ExtractKeywords();
			ExtractClassificationNumber();
			ExtractChartTitles();
			ExtractSectionTitles();
			MessageBox.Show("中文标题: " + chineseTitle + "\r\n英文标题: " + englishTitle + "\r\n中文摘要: " + chineseAbstract + "\r\n英文摘要: " + englishAbstract + "\r\n中文关键词: " + chineseKeywords + "\r\n英文关键词: " + englishKeywords + "\r\n中图分类号: " + chineseClassificationNumber + "\r\n图表标题: " + string.Join("\r\n", chartTitles) + "\r\n章节标题: " + string.Join("\r\n", sectionTitles));
			ReadCurrentParagraphFromCursor();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("无法打开WPS文档: " + ex2.Message);
		}
	}

	/// <summary>
	/// 将 GlobalVariables.edits 中的修改建议依次应用到预览框 rtbReplace1 并高亮变更部分。
	/// </summary>
	private void ApplyEdits()
	{
		try
		{
			rtbReplace1.Rtf = rtbSentence1.Rtf;
			foreach (Dictionary<string, string> edit in GlobalVariables.edits)
			{
				string findText = edit["findText"];
				string replacedText = edit["replacedText"];
				string decision = edit["decision"];
				int searchStart = 0;

				while (searchStart < rtbReplace1.TextLength)
				{
					int foundIndex = rtbReplace1.Find(findText, searchStart, RichTextBoxFinds.None);
					if (foundIndex == -1)
					{
						break;
					}

					if ((Operators.CompareString(decision, "改", TextCompare: false) == 0)
						| (Operators.CompareString(decision, "可改", TextCompare: false) == 0))
					{
						rtbReplace1.Select(foundIndex, findText.Length);
						rtbReplace1.SelectedText = replacedText;
						foundIndex = rtbReplace1.Find(replacedText, searchStart, RichTextBoxFinds.None);
						rtbReplace1.Select(foundIndex, replacedText.Length);
						HighlightText(rtbReplace1, replacedText);
					}
					searchStart = checked(foundIndex + replacedText.Length - 1);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void NoteToDocx()
	{
		object obj = null;
		object obj2 = null;
		object obj3 = null;
		object obj4 = null;
		string text = "[林智编" + GlobalVariables.softVersion + "]AI修改意见：\r\n";
		checked
		{
			try
			{
				try
				{
					obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
				}
				catch (Exception)
				{
					obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
				}
				if (obj == null || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					UpdateStatus("没有打开的 Word/WPS 文档。");
					return;
				}
				obj2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null));
				obj3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null));
				if (obj3 == null || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj3, null, "Paragraphs", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					UpdateStatus("当前选择无效。");
					return;
				}
				int num = 1;
				foreach (Dictionary<string, string> edit in GlobalVariables.edits)
				{
					if (chkNote.Checked)
					{
						text = text + Conversions.ToString(num) + ". 【" + edit["findText"] + "】→【" + edit["replacedText"] + "】。理由：" + edit["editReason"] + "。\r\n作者确认：同意改 or 不改\r\n\r\n";
						num++;
					}
					else if (Operators.CompareString(edit["suggest"], "需核", TextCompare: false) == 0)
					{
						text = text + Conversions.ToString(num) + ". 【" + edit["findText"] + "】→【" + edit["replacedText"] + "】。理由：" + edit["editReason"] + "。\r\n作者确认：同意改 or 不改\r\n\r\n";
						num++;
					}
				}
				NewLateBinding.LateCall(obj3, null, "MoveUp", new object[2] { 5, 1 }, new string[2] { "Unit", "Count" }, null, null, IgnoreReturn: true);
				obj4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(obj3, null, "Paragraphs", new object[1] { 1 }, null, null, null), null, "Range", new object[0], null, null, null));
				object[] array;
				bool[] array2;
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj4, null, "Comments", new object[0], null, null, null), null, "Add", array = new object[2] { obj4, text }, null, null, array2 = new bool[2] { true, true }, IgnoreReturn: true);
				if (array2[0])
				{
					obj4 = RuntimeHelpers.GetObjectValue(array[0]);
				}
				if (array2[1])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(string));
				}
				UpdateStatus("批注已添加至上一段末尾。");
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				UpdateStatus("添加批注出错：" + ex2.Message);
			}
			finally
			{
				if (obj4 != null)
				{
					Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj4));
				}
				if (obj3 != null)
				{
					Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj3));
				}
				if (obj2 != null)
				{
					Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj2));
				}
				if (obj != null)
				{
					Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj));
				}
			}
		}
	}

	private void PasteRtfToWps(RichTextBox richTextBox, object wpsApp, object wpsDoc)
	{
		string rtfFromRichTextBox = CommonFunctions.GetRtfFromRichTextBox(richTextBox);
		IDataObject dataObject = new DataObject();
		dataObject.SetData(DataFormats.Rtf, autoConvert: true, rtfFromRichTextBox);
		Clipboard.Clear();
		Clipboard.SetDataObject(dataObject);
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(wpsApp, null, "Selection", new object[0], null, null, null), null, "Range", new object[0], null, null, null));
		NewLateBinding.LateCall(objectValue, null, "Paste", new object[0], null, null, null, IgnoreReturn: true);
	}

	private void SelectCurrentParagraph()
	{
		checked
		{
			try
			{
				selectParagraphRecursionDepth++;
				if (selectParagraphRecursionDepth > 50)
				{
					throw new Exception("超过最大递归深度");
				}
				long num = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "Start", new object[0], null, null, null));
				object[] array;
				bool[] array2;
				object obj = NewLateBinding.LateGet(currentDoc, null, "Range", array = new object[2] { num, num }, null, null, array2 = new bool[2] { true, true });
				if (array2[0])
				{
					num = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(long));
				}
				if (array2[1])
				{
					num = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(long));
				}
				object objectValue = RuntimeHelpers.GetObjectValue(obj);
				object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Paragraphs", new object[1] { 1 }, null, null, null));
				sentenceStart = Conversions.ToLong(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Range", new object[0], null, null, null), null, "Start", new object[0], null, null, null));
				sentenceEnd = Conversions.ToLong(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Range", new object[0], null, null, null), null, "End", new object[0], null, null, null));
				if (sentenceEnd - sentenceStart <= 1)
				{
					NewLateBinding.LateCall(currentSelection, null, "Move", new object[2] { 4, 1 }, null, null, null, IgnoreReturn: true);
					NewLateBinding.LateCall(currentSelection, null, "Collapse", new object[1] { 1 }, null, null, null, IgnoreReturn: true);
					SelectCurrentParagraph();
				}
				selectParagraphRecursionDepth = 0;
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				selectParagraphRecursionDepth = 0;
				if (ex2.Message.Contains("超出范围"))
				{
					sentenceStart = Conversions.ToLong(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Range", new object[0], null, null, null), null, "End", new object[0], null, null, null));
					sentenceEnd = Conversions.ToLong(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Range", new object[0], null, null, null), null, "End", new object[0], null, null, null));
					UpdateStatus("已到达文档末尾");
				}
				else
				{
					UpdateStatus($"段落选择错误：{ex.Message} (位置：{sentenceStart}-{sentenceEnd})", "Red");
				}
			}
		}
	}

	private void ReadCurrentParagraph()
	{
		try
		{
			long num = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "End", new object[0], null, null, null));
			NewLateBinding.LateCall(currentSelection, null, "Collapse", new object[1] { 1 }, null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(currentSelection, null, "MoveStart", new object[2] { 4, 0 }, null, null, null, IgnoreReturn: true);
			sentenceStart = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "Start", new object[0], null, null, null));
			sentenceEnd = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "End", new object[0], null, null, null));
			if (sentenceEnd > sentenceStart)
			{
				object instance = currentSelection;
				object[] array = new object[2];
				ref long reference = ref sentenceStart;
				array[0] = reference;
				ref long reference2 = ref sentenceEnd;
				array[1] = reference2;
				object[] array2 = array;
				bool[] array3 = new bool[2] { true, true };
				bool[] array4 = array3;
				NewLateBinding.LateCall(instance, null, "SetRange", array, null, null, array3, IgnoreReturn: true);
				if (array4[0])
				{
					reference = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(long));
				}
				if (array4[1])
				{
					reference2 = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(long));
				}
				CopySelectionToClipboard();
				rtbSentence1.Rtf = Clipboard.GetData(DataFormats.Rtf).ToString();
				rtbReplace1.Rtf = rtbSentence1.Rtf;
				rtbReplace1.SelectAll();
				rtbReplace1.SelectionStart = 0;
				UpdateStatus("当前段落已加载", "Green");
			}
			else
			{
				NewLateBinding.LateCall(currentSelection, null, "MoveEnd", new object[2] { 4, 1 }, null, null, null, IgnoreReturn: true);
				UpdateStatus("未找到段落结束符，已选择部分文本", "Blue");
			}
			if (Operators.CompareString(rtbSentence1.Text.Trim(), "", TextCompare: false) == 0)
			{
				ReadCurrentParagraphFromCursor();
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("读取当前段落错误: " + ex2.Message, "Red");
		}
	}

	private void ReadCurrentParagraphFromCursor()
	{
		try
		{
			if (currentSelection == null || currentDoc == null)
			{
				UpdateStatus("未连接到文档。");
				return;
			}
			long num = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "Start", new object[0], null, null, null));
			object instance = currentDoc;
			object[] array = new object[2] { num, num };
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, true };
			bool[] array4 = array3;
			object obj = NewLateBinding.LateGet(instance, null, "Range", array, null, null, array3);
			if (array4[0])
			{
				num = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(long));
			}
			if (array4[1])
			{
				num = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(long));
			}
			object objectValue = RuntimeHelpers.GetObjectValue(obj);
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Paragraphs", new object[1] { 1 }, null, null, null));
			sentenceStart = Conversions.ToLong(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Range", new object[0], null, null, null), null, "Start", new object[0], null, null, null));
			sentenceEnd = Conversions.ToLong(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Range", new object[0], null, null, null), null, "End", new object[0], null, null, null));
			if (sentenceEnd > sentenceStart)
			{
				string value = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Range", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
				if (!string.IsNullOrWhiteSpace(value))
				{
					rtbNote1.Text = value;
					object instance2 = currentSelection;
					object[] array5 = new object[2];
					ref long reference = ref sentenceStart;
					array5[0] = reference;
					ref long reference2 = ref sentenceEnd;
					array5[1] = reference2;
					array2 = array5;
					bool[] array6 = new bool[2] { true, true };
					array4 = array6;
					NewLateBinding.LateCall(instance2, null, "SetRange", array5, null, null, array6, IgnoreReturn: true);
					if (array4[0])
					{
						reference = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(long));
					}
					if (array4[1])
					{
						reference2 = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(long));
					}
					CopySelectionToClipboard();
					if (Clipboard.ContainsData(DataFormats.Rtf))
					{
						rtbSentence1.Rtf = Clipboard.GetData(DataFormats.Rtf).ToString();
						rtbReplace1.Rtf = rtbSentence1.Rtf;
						rtbReplace1.SelectAll();
						rtbReplace1.SelectionStart = 0;
					}
					UpdateStatus("当前段落已加载（从光标处）", "Green");
				}
				else
				{
					UpdateStatus("当前段落为空");
				}
			}
			else
			{
				UpdateStatus("当前段落为空");
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("读取当前段落失败: " + ex2.Message, "Red");
		}
	}

	private void MoveToPreviousParagraphByRegex()
	{
		try
		{
			long num = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "Start", new object[0], null, null, null));
			string input = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Content", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
			string pattern = "\\r\\n\\s*\\r\\n";
			MatchCollection matchCollection = Regex.Matches(input, pattern);
			Match match = null;
			foreach (Match item in matchCollection)
			{
				if (item.Index < num)
				{
					match = item;
					continue;
				}
				break;
			}
			if (match != null)
			{
				Match match3 = null;
				foreach (Match item2 in matchCollection)
				{
					if (item2.Index < match.Index)
					{
						match3 = item2;
						continue;
					}
					break;
				}
				int num2 = ((match3 != null) ? checked(match3.Index + match3.Length) : 0);
				int num3 = match.Index;
				object[] array;
				bool[] array2;
				NewLateBinding.LateCall(currentSelection, null, "SetRange", array = new object[2] { num2, num3 }, null, null, array2 = new bool[2] { true, true }, IgnoreReturn: true);
				if (array2[0])
				{
					num2 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(int));
				}
				if (array2[1])
				{
					num3 = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(int));
				}
				sentenceStart = num2;
				sentenceEnd = num3;
				CopySelectionToClipboard();
				rtbSentence1.Rtf = Clipboard.GetData(DataFormats.Rtf).ToString();
				rtbReplace1.Rtf = rtbSentence1.Rtf;
				rtbReplace1.SelectAll();
				rtbReplace1.SelectionStart = 0;
				UpdateStatus("已加载上一段", "Green");
			}
			else
			{
				UpdateStatus("已经是第一段", "Green");
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("读取上一段失败: " + ex2.Message, "Red");
		}
	}

	private void MoveToPreviousParagraph()
	{
		try
		{
			NewLateBinding.LateCall(currentSelection, null, "Move", new object[2] { 4, -1 }, null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(currentSelection, null, "Collapse", new object[1] { 1 }, null, null, null, IgnoreReturn: true);
			ReadCurrentParagraphFromCursor();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("无法移动到上一段: " + ex2.Message, "Red");
		}
	}

	private void MoveToNextParagraph()
	{
		try
		{
			NewLateBinding.LateCall(currentSelection, null, "Move", new object[2] { 4, 1 }, null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(currentSelection, null, "Collapse", new object[1] { 1 }, null, null, null, IgnoreReturn: true);
			ReadNextSentence();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("无法移动到下一段: " + ex2.Message, "Blue");
			collectDocx();
		}
	}

	private void ReadNextSentence(bool removeEmptyLines = false)
	{
		try
		{
			if (Operators.ConditionalCompareObjectGreaterEqual(NewLateBinding.LateGet(currentSelection, null, "End", new object[0], null, null, null), NewLateBinding.LateGet(NewLateBinding.LateGet(currentDoc, null, "Range", new object[0], null, null, null), null, "End", new object[0], null, null, null), TextCompare: false))
			{
				UpdateStatus("已到文档末尾", "Blue");
				btnReplace.Enabled = false;
				btnSkip.Enabled = false;
				return;
			}
			SelectCurrentParagraph();
			if (sentenceEnd > sentenceStart)
			{
				object instance = currentSelection;
				object[] array = new object[2];
				ref long reference = ref sentenceStart;
				array[0] = reference;
				ref long reference2 = ref sentenceEnd;
				array[1] = reference2;
				object[] array2 = array;
				bool[] array3 = new bool[2] { true, true };
				bool[] array4 = array3;
				NewLateBinding.LateCall(instance, null, "SetRange", array, null, null, array3, IgnoreReturn: true);
				if (array4[0])
				{
					reference = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(long));
				}
				if (array4[1])
				{
					reference2 = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(long));
				}
				CopySelectionToClipboard();
				rtbSentence1.Rtf = Clipboard.GetData(DataFormats.Rtf).ToString();
				rtbReplace1.Rtf = rtbSentence1.Rtf;
				rtbReplace1.SelectAll();
				rtbReplace1.SelectionStart = 0;
			}
			else
			{
				NewLateBinding.LateCall(currentSelection, null, "MoveEnd", new object[2] { 4, 1 }, null, null, null, IgnoreReturn: true);
				rtbSentence1.Text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentSelection, null, "Text", new object[0], null, null, null), null, "Trim", new object[0], null, null, null));
				rtbReplace1.Text = "";
				UpdateStatus("未找到句子结束符，已选择段落", "Blue");
			}
			if (removeEmptyLines && Operators.CompareString(rtbSentence1.Text, Environment.NewLine, TextCompare: false) == 0)
			{
				NewLateBinding.LateCall(currentSelection, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
				UpdateStatus("空行已删除", "Blue");
				ReadCurrentParagraphFromCursor();
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("读取错误: " + ex2.Message, "Red");
		}
	}

	private void CopySelectionToClipboard()
	{
		originalClipboardContent = Clipboard.GetDataObject();
		Clipboard.Clear();
		NewLateBinding.LateCall(currentSelection, null, "Copy", new object[0], null, null, null, IgnoreReturn: true);
		Thread.Sleep(100);
	}

	private void SelectCurrentSentence()
	{
		long num = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "Start", new object[0], null, null, null));
		object instance = currentDoc;
		object instance2;
		object[] array = new object[2]
		{
			num,
			NewLateBinding.LateGet(instance2 = NewLateBinding.LateGet(currentDoc, null, "Range", new object[0], null, null, null), null, "End", new object[0], null, null, null)
		};
		object[] array2 = array;
		bool[] array3 = new bool[2] { true, true };
		bool[] array4 = array3;
		object obj = NewLateBinding.LateGet(instance, null, "Range", array, null, null, array3);
		if (array4[0])
		{
			num = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(long));
		}
		if (array4[1])
		{
			NewLateBinding.LateSetComplex(instance2, null, "End", new object[1] { array2[1] }, null, null, OptimisticSet: true, RValueBase: true);
		}
		object objectValue = RuntimeHelpers.GetObjectValue(obj);
		string text = Conversions.ToString(NewLateBinding.LateGet(objectValue, null, "Text", new object[0], null, null, null));
		int num2 = -1;
		checked
		{
			int num3 = text.Length - 1;
			for (int i = 0; i <= num3; i++)
			{
				char c = text[i];
				if (chineseEndChars.Contains(c))
				{
					num2 = i;
					break;
				}
				if (englishEndChars.Contains(c))
				{
					if (i >= text.Length - 1)
					{
						num2 = i;
						break;
					}
					char c2 = text[i + 1];
					if (c == '.' && char.IsDigit(c2))
					{
						continue;
					}
					if (char.IsWhiteSpace(c2) || extraEndChars.Contains(c2))
					{
						num2 = i;
						break;
					}
				}
				if (extraEndChars.Contains(c))
				{
					num2 = i;
					break;
				}
			}
			sentenceStart = num;
			if (num2 >= 0)
			{
				sentenceEnd = num + num2 + 1;
				return;
			}
			object instance3 = currentSelection;
			object[] array5 = new object[2] { num, num };
			array2 = array5;
			bool[] array6 = new bool[2] { true, true };
			array4 = array6;
			NewLateBinding.LateCall(instance3, null, "SetRange", array5, null, null, array6, IgnoreReturn: true);
			if (array4[0])
			{
				num = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(long));
			}
			if (array4[1])
			{
				num = (long)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(long));
			}
			NewLateBinding.LateCall(currentSelection, null, "MoveEnd", new object[2] { 1, 1 }, null, null, null, IgnoreReturn: true);
			sentenceEnd = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "End", new object[0], null, null, null));
		}
	}

	private bool ContainsBreakSymbols(string text)
	{
		return text.Contains("\f") || text.Contains("\u000e") || text.Contains("\v") || text.Contains("\t");
	}

	private void ReleaseCOMObjects()
	{
		try
		{
			if (currentSelection != null)
			{
				Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(currentSelection));
			}
			if (currentDoc != null)
			{
				Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(currentDoc));
			}
			if (wpsApp != null)
			{
				Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(wpsApp));
			}
		}
		catch (Exception)
		{
		}
		finally
		{
			currentSelection = null;
			currentDoc = null;
			wpsApp = null;
		}
	}

	private void ReadMultipleParagraphs()
	{
		checked
		{
			try
			{
				isEndofDoc = false;
				long num = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "Start", new object[0], null, null, null));
				int num2 = 0;
				int num3 = 0;
				string text = "";
				while (true)
				{
					long num4 = Conversions.ToLong(NewLateBinding.LateGet(currentSelection, null, "End", new object[0], null, null, null));
					NewLateBinding.LateCall(currentSelection, null, "MoveEnd", new object[2] { 4, 1 }, null, null, null, IgnoreReturn: true);
					if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(currentSelection, null, "End", new object[0], null, null, null), num4, TextCompare: false))
					{
						isEndofDoc = true;
						break;
					}
					string text2 = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(currentSelection, null, "Text", new object[0], null, null, null), null, "TrimEnd", new object[2] { '\r', '\a' }, null, null, null));
					if (string.IsNullOrWhiteSpace(text2))
					{
						isEndofDoc = true;
						break;
					}
					int num5 = GlobalVariables.CountWords(text2);
					if (num2 + num5 > 4000)
					{
						break;
					}
					if (((Strings.InStr(text2, "参考文献") > 0) | (Strings.InStr(text2, "Reference") > 0)) && !isReference)
					{
						isReference = true;
						break;
					}
					num2 += num5;
					text = text + text2 + "\r\n";
					num3++;
				}
				if (isEndofDoc)
				{
					endOfDocumentCount++;
					btnPrevParagraph.Enabled = true;
				}
				if (num2 <= 0)
				{
					UpdateStatus("⚠\ufe0f 无内容", "Red");
					return;
				}
				PiecesN++;
				UpdateStatus("读取 " + Conversions.ToString(num3) + " 段 " + Conversions.ToString(Conversion.Int((double)num2 / 4.0)) + " 字", "Green");
				CopySelectionToClipboard();
				rtbSentence1.Rtf = Clipboard.GetData(DataFormats.Rtf).ToString();
				rtbReplace1.Rtf = rtbSentence1.Rtf;
				rtbReplace1.SelectAll();
				rtbReplace1.SelectionStart = 0;
				btnDeepSeek1_Click(this, new EventArgs());
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				UpdateStatus("读取错误：" + ex2.Message, "Red");
			}
		}
	}

	private void ReadSelectedParagraphs()
	{
		object obj = null;
		try
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
			}
			catch (Exception)
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			if (obj == null || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
			{
				UpdateStatus("请先打开 Word/WPS 并加载文档。");
				return;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null));
			if (objectValue == null || NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null) == null)
			{
				UpdateStatus("请先在文档中选中内容。");
				return;
			}
			sel_txt_start = Conversions.ToInteger(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null), null, "Start", new object[0], null, null, null));
			sel_txt_end = Conversions.ToInteger(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null), null, "End", new object[0], null, null, null));
			string value = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null), null, "Text", new object[0], null, null, null));
			if (string.IsNullOrWhiteSpace(value))
			{
				UpdateStatus("选中的内容为空。");
				return;
			}
			Clipboard.Clear();
			NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null), null, "Copy", new object[0], null, null, null, IgnoreReturn: true);
			Thread.Sleep(100);
			if (Clipboard.ContainsData(DataFormats.Rtf))
			{
				rtbSentence1.Rtf = Clipboard.GetData(DataFormats.Rtf).ToString();
				rtbReplace1.Rtf = rtbSentence1.Rtf;
				rtbReplace1.SelectAll();
				rtbReplace1.SelectionStart = 0;
				UpdateStatus("已读取 RTF 格式文本。");
			}
			else
			{
				UpdateStatus("未获取 RTF 格式，使用纯文本。");
			}
			rtbNote1.Text = value;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("读取失败：" + ex2.Message);
		}
		finally
		{
			if (obj != null)
			{
				Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj));
			}
		}
	}

	/// <summary>
	/// 通过 COM 附着当前打开的 Word 或 WPS 进程，绑定活动文档与选区对象。
	/// </summary>
	private void collectDocx()
	{
		object activeOfficeApp = null;
		appName = "";
		try
		{
			try
			{
				activeOfficeApp = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
				appName = "Word";
			}
			catch (Exception)
			{
				try
				{
					activeOfficeApp = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
					appName = "WPS";
				}
				catch (Exception)
				{
					Focus();
					Timer1.Enabled = true;
					UpdateStatus("等待 Word 或 WPS 加载文档。");
					return;
				}
			}
			if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(activeOfficeApp, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
			{
				UpdateStatus("当前没有打开的 " + appName + " 文档。");
				return;
			}
			wpsApp = RuntimeHelpers.GetObjectValue(activeOfficeApp);
			currentDoc = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(wpsApp, null, "ActiveDocument", new object[0], null, null, null));
			currentSelection = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(wpsApp, null, "Selection", new object[0], null, null, null));
			docxFilePath = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(wpsApp, null, "ActiveDocument", new object[0], null, null, null), null, "FullName", new object[0], null, null, null));
			UpdateStatus("已连接到 " + appName + "。");
		}
		catch (Exception ex)
		{
			UpdateStatus("连接文档失败: " + ex.Message);
		}
	}

	private void ProcessParagraph(object rng)
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null), null, "TrimStart", new object[0], null, null, null));
		if (Strings.InStr(text, "参考文献") > 0)
		{
			Focus();
			Interaction.MsgBox("现在开始修订参考文献，本程序仅对文献格式进行修订，不查验文献真伪、不补全信息，请知悉！");
		}
		if (Regex.IsMatch(text, "^\\[\\d+\\]"))
		{
			CorrectReferenceFormat(RuntimeHelpers.GetObjectValue(rng));
		}
		else
		{
			CorrectBodyFormat((Range)rng);
		}
	}

	private void CorrectReferenceFormat(object rng)
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
		text = text.Replace("]", "] ");
		text = text.Replace("] .", "]. ");
		text = text.Replace(" [", "[");
		text = text.Replace("，", ",");
		text = text.Replace(", ", ",");
		text = text.Replace("  ", " ");
		text = text.Replace(": ", ":");
		string between = CommonFunctions.GetBetween(text, "] ", ". ");
		if (!string.IsNullOrEmpty(between))
		{
			text = text.Replace("] " + between + ". ", "] " + between.ToUpper() + ". ").Replace("ET AL", "et al");
		}
		try
		{
			object instance = NewLateBinding.LateGet(rng, null, "Font", new object[0], null, null, null);
			NewLateBinding.LateSetComplex(instance, null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Italic", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Subscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Superscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Underline", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(instance, null, "Reset", new object[0], null, null, null, IgnoreReturn: true);
			instance = null;
		}
		catch (Exception)
		{
		}
		NewLateBinding.LateSet(rng, null, "Text", new object[1] { text }, null, null);
		CorrectChemicalSubSup(RuntimeHelpers.GetObjectValue(rng));
	}

	private void CorrectNumberFormattingWithHighlight(Range rng)
	{
		string pattern = "(?<![a-zA-Z])\\b\\d{1,3}(?:\\d{3})*(?:\\.\\d+)?\\b(?![a-zA-Z])";
		Regex regex = new Regex(pattern);
		string input = rng.Text;
		MatchCollection matchCollection = regex.Matches(input);
		checked
		{
			int num = matchCollection.Count - 1;
			for (int i = num; i >= 0; i += -1)
			{
				Match match = matchCollection[i];
				string value = match.Value;
				if (!value.Contains(" ") && !value.Contains(","))
				{
					string text = FormatNumberWithSpaces(value);
					Document document = rng.Document;
					object Start = rng.Start + match.Index;
					object End = rng.Start + match.Index + match.Length;
					Range range = document.Range(ref Start, ref End);
					range.Text = text;
					range.HighlightColorIndex = WdColorIndex.wdYellow;
					Thread.Sleep(50);
				}
			}
		}
	}

	private void CorrectChemicalSubSup(object rng)
	{
		string input = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
		MatchCollection matchCollection = Regex.Matches(input, "\\)\\s*([0-9n]+(?:-[0-9]+)?)(?!\\w)", RegexOptions.IgnoreCase);
		foreach (Match item in matchCollection)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
			{
				Operators.SubtractObject(Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item.Groups[0].Index), item.Groups[0].Length), item.Groups[1].Length),
				Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item.Groups[0].Index), item.Groups[0].Length)
			}, null, null, null));
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { Operators.CompareString(item.Groups[1].Value.ToLower(), "n", TextCompare: false) == 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSet(objectValue, null, "HighlightColorIndex", new object[1] { 3 }, null, null);
		}
		MatchCollection matchCollection2 = Regex.Matches(input, "(?<=[A-Za-z])(\\d+)|([\\+-]+)", RegexOptions.IgnoreCase);
		foreach (Match item2 in matchCollection2)
		{
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
			{
				Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item2.Index),
				Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item2.Index), item2.Length)
			}, null, null, null));
			if (item2.Value.All((char c) => char.IsDigit(c)))
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateSet(objectValue2, null, "HighlightColorIndex", new object[1] { 3 }, null, null);
		}
		Regex regex = new Regex("(?<=[A-Za-z])(\\d+[\\+-])(?!\\s)", RegexOptions.IgnoreCase);
		foreach (Match item3 in regex.Matches(input))
		{
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
			{
				Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item3.Index),
				Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item3.Index), item3.Length)
			}, null, null, null));
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSet(objectValue3, null, "HighlightColorIndex", new object[1] { 3 }, null, null);
		}
	}

	private void CorrectChemicalSub(object rng)
	{
		string input = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
		MatchCollection matchCollection = Regex.Matches(input, "\\)\\s*([0-9n]+)(?!\\w)", RegexOptions.IgnoreCase);
		foreach (Match item in matchCollection)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
			{
				Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item.Index), 1),
				Operators.SubtractObject(Operators.AddObject(Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item.Index), 1), item.Length), 1)
			}, null, null, null));
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			if (Operators.CompareString(item.Groups[1].Value.ToLower(), "n", TextCompare: false) == 0)
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			}
			else
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			}
			NewLateBinding.LateSet(objectValue, null, "HighlightColorIndex", new object[1] { 3 }, null, null);
		}
		Regex regex = new Regex("([A-Z][a-z]?)(\\d*)([\\+-]?)", RegexOptions.IgnoreCase);
		foreach (Match item2 in regex.Matches(input))
		{
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
			{
				Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item2.Groups[1].Index),
				Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item2.Groups[1].Index), item2.Groups[1].Length)
			}, null, null, null));
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSet(objectValue2, null, "HighlightColorIndex", new object[1] { 3 }, null, null);
			if (item2.Groups[2].Success && item2.Groups[2].Length > 0)
			{
				object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
				{
					Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item2.Groups[2].Index),
					Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item2.Groups[2].Index), item2.Groups[2].Length)
				}, null, null, null));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue3, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSet(objectValue3, null, "HighlightColorIndex", new object[1] { 3 }, null, null);
			}
			if (item2.Groups[3].Success && item2.Groups[3].Length > 0)
			{
				object objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
				{
					Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item2.Groups[3].Index),
					Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), item2.Groups[3].Index), item2.Groups[3].Length)
				}, null, null, null));
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue4, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSet(objectValue4, null, "HighlightColorIndex", new object[1] { 3 }, null, null);
			}
		}
	}

	/// <summary>
	/// 按自定义化学式规则表对 Word/WPS 选区内的上下标进行批量格式化并高亮。
	/// </summary>
	private void ReviseCustomChemical(object rng)
	{
		try
		{
			string rangeText = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
			foreach (KeyValuePair<string, List<Tuple<int, int, string>>> rule in chemicalRules)
			{
				string keyword = rule.Key;
				int matchIndex = 0;
				while ((matchIndex = rangeText.IndexOf(keyword, matchIndex, StringComparison.OrdinalIgnoreCase)) >= 0)
				{
					object matchedRange = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
					{
						Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), matchIndex),
						Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), matchIndex), keyword.Length)
					}, null, null, null));

					foreach (Tuple<int, int, string> span in rule.Value)
					{
						int offset = span.Item1;
						int length = span.Item2;
						string scriptType = span.Item3;
						object targetRange = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(rng, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
						{
							Operators.AddObject(NewLateBinding.LateGet(matchedRange, null, "Start", new object[0], null, null, null), offset),
							Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(matchedRange, null, "Start", new object[0], null, null, null), offset), length)
						}, null, null, null));
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(targetRange, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { Operators.CompareString(scriptType, "sub", TextCompare: false) == 0 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(targetRange, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { Operators.CompareString(scriptType, "super", TextCompare: false) == 0 }, null, null, OptimisticSet: false, RValueBase: true);
						NewLateBinding.LateSet(targetRange, null, "HighlightColorIndex", new object[1] { 3 }, null, null);
					}
					matchIndex = checked(matchIndex + keyword.Length);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void CorrectNumberUnitSpacingWithHighlight(Range rng)
	{
		string pattern = "(?<![A-Za-z])(\\d+)([A-Za-z]+(?![A-Za-z0-9])(?<!%|°))";
		Regex regex = new Regex(pattern);
		string text = rng.Text;
		MatchCollection matchCollection = regex.Matches(text);
		checked
		{
			int num = matchCollection.Count - 1;
			for (int i = num; i >= 0; i += -1)
			{
				Match match = matchCollection[i];
				if (match.Index > 1)
				{
					string input = text.Substring(match.Index - 2, 2);
					if (Regex.IsMatch(input, "[A-Za-z]\\d$"))
					{
						continue;
					}
				}
				Document document = rng.Document;
				object Start = rng.Start + match.Groups[1].Index + match.Groups[1].Length;
				object End = rng.Start + match.Groups[1].Index + match.Groups[1].Length;
				Range range = document.Range(ref Start, ref End);
				range.Text = " ";
				range.HighlightColorIndex = WdColorIndex.wdBrightGreen;
				Thread.Sleep(50);
			}
		}
	}

	private string FormatNumberWithSpaces(string input)
	{
		string[] array = input.Split('.');
		string text = array[0];
		string text2 = ((array.Length > 1) ? array[1] : "");
		if (text.Length < 4)
		{
			return input;
		}
		StringBuilder stringBuilder = new StringBuilder();
		checked
		{
			int num = text.Length - 1;
			for (int i = num; i >= 0; i += -1)
			{
				stringBuilder.Insert(0, text[i]);
				unchecked
				{
					if (checked(text.Length - i) % 3 == 0 && i != 0)
					{
						stringBuilder.Insert(0, " ");
					}
				}
			}
			if (!string.IsNullOrEmpty(text2))
			{
				stringBuilder.Append('.');
				int num2 = text2.Length - 1;
				for (int j = 0; j <= num2; j++)
				{
					stringBuilder.Append(text2[j]);
					if (unchecked(checked(j + 1) % 3) == 0 && j != text2.Length - 1)
					{
						stringBuilder.Append(' ');
					}
				}
			}
			return stringBuilder.ToString();
		}
	}

	/// <summary>
	/// 逐句规范化正文中的年份范围连接符、化学式、数字单位空格与参考文献上标。
	/// </summary>
	private void CorrectBodyFormat(Range rng)
	{
		try
		{
			foreach (Range range in rng.Sentences)
			{
				Range duplicate = range.Duplicate;
				Find find = duplicate.Find;
				find.ClearFormatting();
				find.Text = "([0-9]{4})-([0-9]{4})";
				find.MatchWildcards = true;
				find.Replacement.Text = "\\1—\\2";
				find.Forward = true;
				find.Wrap = WdFindWrap.wdFindStop;
				object missing = RuntimeHelpers.GetObjectValue(Missing.Value);
				object replaceAll = 2;
				find.Execute(ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref missing, ref replaceAll, ref missing, ref missing, ref missing, ref missing);

				if (!range.Text.Contains("编号") && !Regex.IsMatch(range.Text, "\\d年") && !Regex.IsMatch(range.Text, "\\d—\\d") && !Regex.IsMatch(range.Text, "\\d-\\d"))
				{
					range.Select();
					CorrectChemicalSubSup(range);
					ReviseCustomChemical(range);
					CorrectNumberUnitSpacingWithHighlight(range);
					SetReferenceSuperscript(range);
					Thread.Sleep(50);
				}
			}
		}
		catch (Exception ex)
		{
			Focus();
			UpdateStatus("发生错误：" + ex.Message);
		}
	}

	private void SkipToParagraphEnd()
	{
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			catch (Exception)
			{
				Focus();
				Interaction.MsgBox("请先打开 Word 或 WPS 并加载文档。", MsgBoxStyle.Exclamation);
				return;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			Focus();
			Interaction.MsgBox("当前没有打开的文档。", MsgBoxStyle.Exclamation);
			return;
		}
		NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Collapse", new object[1] { 0 }, new string[1] { "Direction" }, null, null, IgnoreReturn: true);
	}

	private void EditDocEx(bool fromStart)
	{
		UpdateStatus("程序正在修改word稿件，请耐心等待。");
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			catch (Exception)
			{
				Focus();
				Interaction.MsgBox("请先打开 Word 或 WPS 并加载文档。", MsgBoxStyle.Exclamation);
				return;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			Focus();
			Interaction.MsgBox("当前没有打开的文档。", MsgBoxStyle.Exclamation);
			return;
		}
		bool flag = Conversions.ToBoolean(NewLateBinding.LateGet(obj, null, "Visible", new object[0], null, null, null));
		bool flag2 = Conversions.ToBoolean(NewLateBinding.LateGet(obj, null, "ScreenUpdating", new object[0], null, null, null));
		try
		{
			NewLateBinding.LateSet(obj, null, "Visible", new object[1] { true }, null, null);
			NewLateBinding.LateSet(obj, null, "ScreenUpdating", new object[1] { false }, null, null);
		}
		catch (Exception)
		{
		}
		checked
		{
			try
			{
				object obj2 = ((!fromStart) ? RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Range", new object[0], null, null, null), null, "Duplicate", new object[0], null, null, null)) : RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null), null, "Content", new object[0], null, null, null)));
				ToggleRevision();
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				string text = "";
				int num4 = 0;
				int count = GlobalVariables.edits.Count;
				string text2 = Conversions.ToString(NewLateBinding.LateGet(obj, null, "UserName", new object[0], null, null, null));
				if (!GlobalVariables.isAuthored)
				{
					if (!string.IsNullOrEmpty(text2) && text2.Contains("林智编"))
					{
						text2 = "User";
					}
					NewLateBinding.LateSet(obj, null, "UserName", new object[1] { "林智编" + GlobalVariables.softVersion }, null, null);
				}
				object[] array2;
				bool[] array4;
				foreach (Dictionary<string, string> edit in GlobalVariables.edits)
				{
					num4++;
					string text3 = edit["findText"].Trim();
					string text4 = edit["replacedText"].Trim();
					string text5 = edit["editReason"];
					string text6 = edit["decision"];
					string text7 = edit["suggest"];
					if (text6.Contains("不改"))
					{
						num3++;
						continue;
					}
					num2++;
					string highlightMode = ((Operators.CompareString(text6, "改", TextCompare: false) == 0) ? "红色" : "绿色");
					if (Operators.CompareString(text7, "需核", TextCompare: false) == 0)
					{
						highlightMode = "橙色";
					}
					object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj2, null, "Duplicate", new object[0], null, null, null));
					object instance = NewLateBinding.LateGet(objectValue, null, "Find", new object[0], null, null, null);
					NewLateBinding.LateCall(instance, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
					NewLateBinding.LateSetComplex(instance, null, "Text", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance, null, "MatchCase", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance, null, "MatchWholeWord", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance, null, "Forward", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance, null, "Wrap", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance, null, "Format", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					instance = null;
					if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Find", new object[0], null, null, null), null, "Execute", new object[0], null, null, null)))
					{
						int num5;
						if (!fromStart)
						{
							object[] array = new object[1] { obj2 };
							array2 = array;
							bool[] array3 = new bool[1] { true };
							array4 = array3;
							object operand = NewLateBinding.LateGet(objectValue, null, "InRange", array, null, null, array3);
							if (array4[0])
							{
								obj2 = RuntimeHelpers.GetObjectValue(array2[0]);
							}
							num5 = (Conversions.ToBoolean(Operators.NotObject(operand)) ? 1 : 0);
						}
						else
						{
							num5 = 0;
						}
						if (Conversions.ToBoolean(unchecked((byte)num5) != 0))
						{
							continue;
						}
						NewLateBinding.LateSet(objectValue, null, "HighlightColorIndex", new object[1] { 7 }, null, null);
						ReplaceAndFormatInWord(RuntimeHelpers.GetObjectValue(objectValue), text4, RuntimeHelpers.GetObjectValue(obj), highlightMode);
						if (chkNote.Checked || Operators.CompareString(text7, "需核", TextCompare: false) == 0)
						{
							num++;
							string text8 = Conversions.ToString(ClearSymbol(text4));
							string text9 = string.Format("修改：【{0}】→【{1}】{2}理由：{3}", text3, text8, "\r\n", text5);
							if (Operators.CompareString(text7, "需核", TextCompare: false) == 0)
							{
								text9 += "\r\n建议：『需核』";
							}
							if (GlobalVariables.isAuthored)
							{
								InsertCommentWithStyle(RuntimeHelpers.GetObjectValue(obj), RuntimeHelpers.GetObjectValue(objectValue), text2, text9, highlightMode);
							}
							else
							{
								InsertCommentWithStyle(RuntimeHelpers.GetObjectValue(obj), RuntimeHelpers.GetObjectValue(objectValue), Conversions.ToString(Operators.ConcatenateObject(NewLateBinding.LateGet(obj, null, "UserName", new object[0], null, null, null), GlobalVariables.softVersion)), text9, highlightMode);
							}
						}
					}
					string text10 = ((Operators.CompareString(text6, "可改", TextCompare: false) == 0) ? "partial" : "");
					string text11 = ((Operators.CompareString(text7, "不核", TextCompare: false) == 0) ? "noverify" : "");
					string text12 = EscapeHtml(text3);
					string text13 = EscapeHtml(text4);
					string text14 = EscapeHtml(text5);
					text13 = text13.Replace("『", "<span class=\"mod-highlight\">").Replace("』", "</span>");
					text13 = text13.Replace("┌", "<span class=\"mod-highlight\"><sub>").Replace("┐", "</sub></span>");
					text13 = text13.Replace("└", "<span class=\"mod-highlight\"><sup>").Replace("┘", "</sup></span>");
					text13 = text13.Replace("«", "<span class=\"mod-highlight\"><i>").Replace("»", "</i></span>");
					text13 = text13.Replace("╠", "<span class=\"mod-highlight\"><b>").Replace("╣", "</b></span>");
					text13 = text13.Replace("┣", "<span class=\"mod-highlight\"><b><i>").Replace("┫", "</i></b></span>");
					string text15 = $"{{no:{num2},before:\"{text12}\",after:'{text13}',reason:\"{text14}\",decision:\"{text6}\",decisionClass:\"{text10}\",suggest:\"{text7}\",suggestClass:\"{text11}\"}},";
					text = text + text15 + "\r\n";
					setProgress((double)num4 / (double)count);
				}
				NewLateBinding.LateSet(obj, null, "UserName", new object[1] { text2 }, null, null);
				object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null));
				object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Range", new object[2] { 0, 0 }, null, null, null));
				NewLateBinding.LateCall(objectValue3, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				string commentText = "温馨提示：本文采用智能编校，请逐一审核。\r\n审核后，若同意修改，请删除那一条批注；\r\n若不同意修改或修改错误，请保留那条批注，\r\n并在批注中回复您的意见。";
				object objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Range", new object[2] { 0, 0 }, null, null, null));
				NewLateBinding.LateCall(objectValue4, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				InsertCommentWithStyle(RuntimeHelpers.GetObjectValue(obj), RuntimeHelpers.GetObjectValue(objectValue4), text2, commentText, "");
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "HomeKey", new object[1] { 6 }, null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Collapse", new object[0], null, null, null, IgnoreReturn: true);
				HtmReport(FirstLine, text);
				WriteLog();
				originalDir = Path.GetDirectoryName(Conversions.ToString(NewLateBinding.LateGet(objectValue2, null, "FullName", new object[0], null, null, null)));
				originalName = Path.GetFileName(Conversions.ToString(NewLateBinding.LateGet(objectValue2, null, "FullName", new object[0], null, null, null)));
				newFileName = "AI修改：" + originalName;
				newFullPath = Path.Combine(originalDir, newFileName);
				object[] array5 = new object[1];
				ref string reference = ref newFullPath;
				array5[0] = reference;
				array2 = array5;
				NewLateBinding.LateCall(objectValue2, null, "SaveAs2", array5, null, null, array4 = new bool[1] { true }, IgnoreReturn: true);
				if (array4[0])
				{
					reference = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
				}
			}
			finally
			{
				try
				{
					NewLateBinding.LateSet(obj, null, "ScreenUpdating", new object[1] { flag2 }, null, null);
					NewLateBinding.LateSet(obj, null, "Visible", new object[1] { flag }, null, null);
				}
				catch (Exception)
				{
				}
				UpdateStatus("恭喜：替换完成！", "Orange");
			}
		}
	}

	private object ClearSymbol(string inputStr)
	{
		string text = "";
		text = inputStr.Replace("『", "").Replace("』", "").Replace("┌", "")
			.Replace("┐", "")
			.Replace("└", "")
			.Replace("┘", "");
		return text.Replace("«", "").Replace("»", "").Replace("╠", "")
			.Replace("╣", "")
			.Replace("┣", "")
			.Replace("┫", "");
	}

	private void EditDoc3()
	{
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			catch (Exception)
			{
				Focus();
				Interaction.MsgBox("请先打开 Word 或 WPS 并加载文档。", MsgBoxStyle.Exclamation);
				return;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			Focus();
			Interaction.MsgBox("当前没有打开的文档。", MsgBoxStyle.Exclamation);
			return;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null), null, "Duplicate", new object[0], null, null, null));
		ToggleRevision();
		int num = 0;
		string text = "";
		int num2 = 0;
		string text2 = "";
		checked
		{
			foreach (Dictionary<string, string> edit in GlobalVariables.edits)
			{
				string text3 = edit["findText"].Trim();
				string text4 = edit["replacedText"].Trim();
				string text5 = edit["editReason"];
				string text6 = edit["decision"];
				string text7 = edit["suggest"];
				string text8 = "绿色";
				text8 = ((Operators.CompareString(text6, "改", TextCompare: false) != 0) ? "绿色" : "红色");
				if (Operators.CompareString(text7, "需核", TextCompare: false) == 0)
				{
					text8 = "橙色";
				}
				if (text6.Contains("不改"))
				{
					num2++;
					text2 = text2 + Conversions.ToString(num2) + ".【" + text3 + "】不能改为【" + text4 + "】\r\n";
					continue;
				}
				object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Duplicate", new object[0], null, null, null));
				object instance = NewLateBinding.LateGet(objectValue3, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance, null, "Text", new object[1] { text3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Forward", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Wrap", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Format", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "MatchCase", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				instance = null;
				while (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Find", new object[0], null, null, null), null, "Execute", new object[0], null, null, null)))
				{
					objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Find", new object[0], null, null, null), null, "Parent", new object[0], null, null, null));
					object[] array;
					bool[] array2;
					object operand = NewLateBinding.LateGet(objectValue3, null, "InRange", array = new object[1] { objectValue2 }, null, null, array2 = new bool[1] { true });
					if (array2[0])
					{
						objectValue2 = RuntimeHelpers.GetObjectValue(array[0]);
					}
					if (Conversions.ToBoolean(Operators.NotObject(operand)))
					{
						break;
					}
					NewLateBinding.LateSet(objectValue3, null, "HighlightColorIndex", new object[1] { 7 }, null, null);
					ReplaceAndFormatInWord(RuntimeHelpers.GetObjectValue(objectValue3), text4, RuntimeHelpers.GetObjectValue(obj), text8);
					object objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue3, null, "Duplicate", new object[0], null, null, null));
					NewLateBinding.LateCall(objectValue4, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
					Debug.Print(text7);
					string text9 = "";
					if (GlobalVariables.isAuthored)
					{
						text9 = "【林智编" + GlobalVariables.softVersion + "】";
					}
					if (Operators.CompareString(text7, "需核", TextCompare: false) == 0)
					{
						num++;
						string commentText = text9 + "修改\r\n【" + text3 + "】\r\n【" + text4 + "】\r\n理由" + text5 + "\r\n建议：『需核』\r\n请答复【改】 Or 【不改】";
						InsertCommentWithStyle(RuntimeHelpers.GetObjectValue(obj), RuntimeHelpers.GetObjectValue(objectValue4), text9, commentText, text8);
					}
					if (Operators.ConditionalCompareObjectEqual(Operators.ModObject(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue3, null, "Find", new object[0], null, null, null), null, "Found", new object[0], null, null, null), GlobalVariables.SpeedFactor), 0, TextCompare: false))
					{
						System.Windows.Forms.Application.DoEvents();
					}
					NewLateBinding.LateCall(objectValue3, null, "Collapse", new object[1] { 0 }, null, null, null, IgnoreReturn: true);
				}
			}
			double num3 = Math.Round((double)num2 / (double)GlobalVariables.edits.Count * 100.0, 1);
			text2 = "批号[" + DateTime.Now.ToString("yyyy-M-d-H-m-s") + "]  不改率：" + Conversions.ToString(num2) + "/" + Conversions.ToString(GlobalVariables.edits.Count) + " = " + Conversions.ToString(num3) + "%\r\n" + text2;
			declined_LogEntry(text2);
			text = rtbNote1.Text;
			double num4 = Math.Round((double)num / (double)GlobalVariables.edits.Count * 100.0, 1);
			text = "批号[" + DateTime.Now.ToString("yyyy-M-d-H-m-s") + "]  不改率：" + Conversions.ToString(num2) + "/" + Conversions.ToString(GlobalVariables.edits.Count) + " = " + Conversions.ToString(num3) + "%，需核率：" + Conversions.ToString(num) + "/" + Conversions.ToString(GlobalVariables.edits.Count) + " = " + Conversions.ToString(num4) + "%\r\nAI回复：\r\n" + text;
			LogEntry("", "", text);
			UpdateStatus("选中区内 替换+高亮+批注 已全部完成！");
			try
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Collapse", new object[1] { 0 }, null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "MoveEnd", new object[2] { 4, 1 }, new string[2] { "Unit", "Count" }, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Collapse", new object[1] { 0 }, null, null, null, IgnoreReturn: true);
			}
			catch (Exception)
			{
			}
		}
	}

	private void InsertCommentWithStyle(object app, object rng, string userName, string commentText, string highlightMode)
	{
		checked
		{
			try
			{
				string text = Conversions.ToString(NewLateBinding.LateGet(app, null, "UserName", new object[0], null, null, null));
				string text2 = Conversions.ToString(NewLateBinding.LateGet(app, null, "UserInitials", new object[0], null, null, null));
				NewLateBinding.LateSet(app, null, "UserName", new object[1] { userName }, null, null);
				NewLateBinding.LateSet(app, null, "UserInitials", new object[1] { "" }, null, null);
				object objectValue = default;
				for (int i = 0; i < commentText.Length; i += 220)
				{
					string text3 = commentText.Substring(i, Math.Min(220, commentText.Length - i));
					object[] array;
					bool[] array2;
					object obj = NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(app, null, "ActiveDocument", new object[0], null, null, null), null, "Comments", new object[0], null, null, null), null, "Add", array = new object[2] { rng, text3 }, null, null, array2 = new bool[2] { true, true });
					if (array2[0])
					{
						rng = RuntimeHelpers.GetObjectValue(array[0]);
					}
					if (array2[1])
					{
						text3 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[1]), typeof(string));
					}
					objectValue = RuntimeHelpers.GetObjectValue(obj);
				}
				NewLateBinding.LateSet(app, null, "UserName", new object[1] { text }, null, null);
				NewLateBinding.LateSet(app, null, "UserInitials", new object[1] { text2 }, null, null);
				string text4 = Conversions.ToString(NewLateBinding.LateGet(app, null, "UserInitials", new object[0], null, null, null));
				NewLateBinding.LateSet(app, null, "UserName", new object[1] { userName }, null, null);
				NewLateBinding.LateSet(app, null, "UserInitials", new object[1] { "" }, null, null);
				object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null));
				NewLateBinding.LateSet(objectValue2, null, "HighlightColorIndex", new object[1] { 0 }, null, null);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				ProcessHighlight_Comment(RuntimeHelpers.GetObjectValue(objectValue2), "『", "』", "红色");
				ProcessFormat_Comment(RuntimeHelpers.GetObjectValue(objectValue2), "┌", "┐", "下标");
				ProcessFormat_Comment(RuntimeHelpers.GetObjectValue(objectValue2), "└", "┘", "上标");
				ProcessFormat_Comment(RuntimeHelpers.GetObjectValue(objectValue2), "«", "»", "斜体");
				ProcessFormat_Comment(RuntimeHelpers.GetObjectValue(objectValue2), "╠", "╣", "粗体");
				ProcessFormat_Comment(RuntimeHelpers.GetObjectValue(objectValue2), "┣", "┫", "黑斜体");
				object instance = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance, null, "Text", new object[1] { "┌*┐" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "Text", new object[1] { "\\1" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "MatchWildcards", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(instance, null, "Execute", new object[2] { 2, 1 }, new string[2] { "Replace", "Wrap" }, null, null, IgnoreReturn: true);
				instance = null;
				object instance2 = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance2, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance2, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance2, null, "Text", new object[1] { "└*┘" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance2, null, "Replacement", new object[0], null, null, null), null, "Text", new object[1] { "\\1" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance2, null, "MatchWildcards", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance2, null, "Replacement", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(instance2, null, "Execute", new object[2] { 2, 1 }, new string[2] { "Replace", "Wrap" }, null, null, IgnoreReturn: true);
				instance2 = null;
				object instance3 = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance3, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance3, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance3, null, "Text", new object[1] { "«*»" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance3, null, "Replacement", new object[0], null, null, null), null, "Text", new object[1] { "\\1" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance3, null, "MatchWildcards", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance3, null, "Replacement", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(instance3, null, "Execute", new object[2] { 2, 1 }, new string[2] { "Replace", "Wrap" }, null, null, IgnoreReturn: true);
				instance3 = null;
				object instance4 = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance4, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance4, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance4, null, "Text", new object[1] { "╠*╣" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance4, null, "Replacement", new object[0], null, null, null), null, "Text", new object[1] { "\\1" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance4, null, "MatchWildcards", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance4, null, "Replacement", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(instance4, null, "Execute", new object[2] { 2, 1 }, new string[2] { "Replace", "Wrap" }, null, null, IgnoreReturn: true);
				instance4 = null;
				object instance5 = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance5, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance5, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance5, null, "Text", new object[1] { "\"*\"" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance5, null, "MatchWildcards", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance5, null, "Replacement", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Color", new object[1] { 16711680 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(instance5, null, "Execute", new object[2] { 0, 1 }, new string[2] { "Replace", "Wrap" }, null, null, IgnoreReturn: true);
				instance5 = null;
				object instance6 = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance6, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance6, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance6, null, "Text", new object[1] { "『*』" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance6, null, "MatchWildcards", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance6, null, "Replacement", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Color", new object[1] { 16711680 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(instance6, null, "Execute", new object[2] { 0, 1 }, new string[2] { "Replace", "Wrap" }, null, null, IgnoreReturn: true);
				instance6 = null;
				object instance7 = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance7, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance7, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance7, null, "Text", new object[1] { "【改】" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance7, null, "Replacement", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Color", new object[1] { 16711680 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(instance7, null, "Execute", new object[2] { 0, 1 }, new string[2] { "Replace", "Wrap" }, null, null, IgnoreReturn: true);
				instance7 = null;
				object instance8 = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
				NewLateBinding.LateCall(instance8, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(instance8, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
				NewLateBinding.LateSetComplex(instance8, null, "Text", new object[1] { "【不改】" }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(instance8, null, "Replacement", new object[0], null, null, null), null, "Font", new object[0], null, null, null), null, "Color", new object[1] { 16711680 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateCall(instance8, null, "Execute", new object[2] { 0, 1 }, new string[2] { "Replace", "Wrap" }, null, null, IgnoreReturn: true);
				instance8 = null;
				NewLateBinding.LateSet(app, null, "UserName", new object[1] { text }, null, null);
				NewLateBinding.LateSet(app, null, "UserInitials", new object[1] { text4 }, null, null);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
			}
		}
	}

	private void ProcessFormat_Comment(object rng, string startTag, string endTag, string formatType)
	{
		int length = startTag.Length;
		int length2 = endTag.Length;
		while (true)
		{
			string text = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				break;
			}
			int num = text.IndexOf(startTag);
			if (num == -1)
			{
				break;
			}
			int num2 = text.IndexOf(endTag, checked(num + length));
			if (num2 == -1)
			{
				break;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue, null, "Start", new object[1] { Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num), length) }, null, null);
			NewLateBinding.LateSet(objectValue, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			switch (Strings.LCase(formatType))
			{
			case "下标":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "上标":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "斜体":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "粗体":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "红色":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Color", new object[1] { Information.RGB(200, 0, 0) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { Information.RGB(255, 220, 220) }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "橙色":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Color", new object[1] { Information.RGB(200, 100, 0) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { Information.RGB(255, 240, 200) }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "绿色":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Color", new object[1] { Information.RGB(0, 120, 0) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { Information.RGB(220, 255, 220) }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			default:
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Color", new object[1] { Information.RGB(0, 0, 180) }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { Information.RGB(220, 240, 255) }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			}
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue2, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			NewLateBinding.LateSet(objectValue2, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue2, null, "Start", new object[0], null, null, null), length2) }, null, null);
			NewLateBinding.LateCall(objectValue2, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue3, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num) }, null, null);
			NewLateBinding.LateSet(objectValue3, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue3, null, "Start", new object[0], null, null, null), length) }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
		}
	}

	private void ProcessQuotes_Comment(object rng)
	{
		while (true)
		{
			string text = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				break;
			}
			int num = text.IndexOf("\"");
			if (num == -1)
			{
				break;
			}
			int num2 = text.IndexOf("\"", checked(num + 1));
			if (num2 == -1)
			{
				break;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue, null, "Start", new object[1] { Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num), 1) }, null, null);
			NewLateBinding.LateSet(objectValue, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Color", new object[1] { Information.RGB(200, 0, 0) }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { Information.RGB(255, 220, 220) }, null, null, OptimisticSet: false, RValueBase: true);
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue2, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num) }, null, null);
			NewLateBinding.LateSet(objectValue2, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue2, null, "Start", new object[0], null, null, null), 1) }, null, null);
			NewLateBinding.LateCall(objectValue2, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue3, null, "Start", new object[1] { Operators.SubtractObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2), 1) }, null, null);
			NewLateBinding.LateSet(objectValue3, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue3, null, "Start", new object[0], null, null, null), 1) }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
		}
	}

	private void ProcessHighlight_Comment(object rng, string startTag, string endTag, string mode)
	{
		int length = startTag.Length;
		int length2 = endTag.Length;
		int num3 = default;
		int num4 = default;
		while (true)
		{
			string text = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				break;
			}
			int num = text.IndexOf(startTag);
			if (num == -1)
			{
				break;
			}
			int num2 = text.IndexOf(endTag, checked(num + length));
			if (num2 == -1)
			{
				break;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue, null, "Start", new object[1] { Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num), length) }, null, null);
			NewLateBinding.LateSet(objectValue, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			switch (Strings.LCase(mode))
			{
			case "红色":
				num3 = Information.RGB(200, 0, 0);
				num4 = Information.RGB(255, 220, 220);
				break;
			case "橙色":
				num3 = Information.RGB(200, 100, 0);
				num4 = Information.RGB(255, 240, 200);
				break;
			case "绿色":
				num3 = Information.RGB(0, 120, 0);
				num4 = Information.RGB(220, 255, 220);
				break;
			case "下标":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "上标":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Subscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "斜体":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Italic", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "粗体":
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			default:
				num3 = Information.RGB(0, 0, 180);
				num4 = Information.RGB(220, 240, 255);
				break;
			}
			if ((Operators.CompareString(mode, "下标", TextCompare: false) != 0) & (Operators.CompareString(mode, "上标", TextCompare: false) != 0) & (Operators.CompareString(mode, "斜体", TextCompare: false) != 0) & (Operators.CompareString(mode, "粗体", TextCompare: false) != 0))
			{
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Color", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
			}
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue2, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			NewLateBinding.LateSet(objectValue2, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue2, null, "Start", new object[0], null, null, null), length2) }, null, null);
			NewLateBinding.LateCall(objectValue2, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue3, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num) }, null, null);
			NewLateBinding.LateSet(objectValue3, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue3, null, "Start", new object[0], null, null, null), length) }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
		}
	}

	private void ReplaceAndFormatInWord(object rng, string replText, object app, string highlightMode)
	{
		int num = Conversions.ToInteger(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null));
		NewLateBinding.LateCall(rng, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
		try
		{
			object instance = NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null);
			NewLateBinding.LateSetComplex(instance, null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Italic", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Subscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Superscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Underline", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(instance, null, "Reset", new object[0], null, null, null, IgnoreReturn: true);
			instance = null;
		}
		catch (Exception)
		{
		}
		checked
		{
			for (int i = 0; i < replText.Length; i += 220)
			{
				string text = replText.Substring(i, Math.Min(220, replText.Length - i));
				object[] array;
				bool[] array2;
				NewLateBinding.LateCall(objectValue, null, "InsertAfter", array = new object[1] { text }, null, null, array2 = new bool[1] { true }, IgnoreReturn: true);
				if (array2[0])
				{
					text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array[0]), typeof(string));
				}
				NewLateBinding.LateCall(objectValue, null, "Collapse", new object[1] { 0 }, null, null, null, IgnoreReturn: true);
			}
			NewLateBinding.LateSet(rng, null, "Start", new object[1] { num }, null, null);
			NewLateBinding.LateSet(rng, null, "End", new object[1] { NewLateBinding.LateGet(objectValue, null, "End", new object[0], null, null, null) }, null, null);
			FormatRevision(RuntimeHelpers.GetObjectValue(rng), highlightMode);
		}
	}

	private void FormatRevision(object rng, string highlightMode)
	{
		ProcessTag_FixedColor(RuntimeHelpers.GetObjectValue(rng), "┣", "┫", "BoldItalic");
		ProcessTag_FixedColor(RuntimeHelpers.GetObjectValue(rng), "┌", "┐", "Subscript");
		ProcessTag_FixedColor(RuntimeHelpers.GetObjectValue(rng), "└", "┘", "Superscript");
		ProcessTag_FixedColor(RuntimeHelpers.GetObjectValue(rng), "«", "»", "Italic");
		ProcessTag_FixedColor(RuntimeHelpers.GetObjectValue(rng), "╠", "╣", "Bold");
		ProcessHighlight_Dynamic(RuntimeHelpers.GetObjectValue(rng), highlightMode);
	}

	private void ProcessTag_FixedColor(object rng, string startTag, string endTag, string fmt)
	{
		int length = startTag.Length;
		int length2 = endTag.Length;
		while (true)
		{
			string text = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				break;
			}
			int num = text.IndexOf(startTag);
			if (num == -1)
			{
				break;
			}
			int num2 = text.IndexOf(endTag, checked(num + length));
			if (num2 == -1)
			{
				break;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue, null, "Start", new object[1] { Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num), length) }, null, null);
			NewLateBinding.LateSet(objectValue, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			object instance = NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null);
			NewLateBinding.LateSetComplex(instance, null, "Bold", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Italic", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Subscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Superscript", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			switch (fmt)
			{
			case "Subscript":
				NewLateBinding.LateSetComplex(instance, null, "Subscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "Superscript":
				NewLateBinding.LateSetComplex(instance, null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "Italic":
				NewLateBinding.LateSetComplex(instance, null, "Italic", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "Bold":
				NewLateBinding.LateSetComplex(instance, null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			case "BoldItalic":
				NewLateBinding.LateSetComplex(instance, null, "Bold", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				NewLateBinding.LateSetComplex(instance, null, "Italic", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				break;
			}
			NewLateBinding.LateSetComplex(instance, null, "Color", new object[1] { Information.RGB(0, 0, 180) }, null, null, OptimisticSet: false, RValueBase: true);
			instance = null;
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { Information.RGB(220, 240, 255) }, null, null, OptimisticSet: false, RValueBase: true);
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue2, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			NewLateBinding.LateSet(objectValue2, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue2, null, "Start", new object[0], null, null, null), length2) }, null, null);
			NewLateBinding.LateCall(objectValue2, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue3, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num) }, null, null);
			NewLateBinding.LateSet(objectValue3, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue3, null, "Start", new object[0], null, null, null), length) }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
		}
	}

	private void ProcessHighlight_Dynamic(object rng, string mode)
	{
		string text = "『";
		string text2 = "』";
		int length = text.Length;
		int length2 = text2.Length;
		while (true)
		{
			string text3 = Conversions.ToString(NewLateBinding.LateGet(rng, null, "Text", new object[0], null, null, null));
			if (Operators.CompareString(text3, "", TextCompare: false) == 0)
			{
				break;
			}
			int num = text3.IndexOf(text);
			if (num == -1)
			{
				break;
			}
			int num2 = text3.IndexOf(text2, checked(num + length));
			if (num2 == -1)
			{
				break;
			}
			object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue, null, "Start", new object[1] { Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num), length) }, null, null);
			NewLateBinding.LateSet(objectValue, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			int num3;
			int num4;
			switch (Strings.LCase(mode))
			{
			case "红色":
				num3 = Information.RGB(200, 0, 0);
				num4 = Information.RGB(255, 220, 220);
				break;
			case "橙色":
				num3 = Information.RGB(200, 100, 0);
				num4 = Information.RGB(255, 240, 200);
				break;
			case "绿色":
				num3 = Information.RGB(0, 120, 0);
				num4 = Information.RGB(220, 255, 220);
				break;
			default:
				num3 = Information.RGB(0, 0, 180);
				num4 = Information.RGB(220, 240, 255);
				break;
			}
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Color", new object[1] { num3 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { num4 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Shading", new object[0], null, null, null), null, "Texture", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue2, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num2) }, null, null);
			NewLateBinding.LateSet(objectValue2, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue2, null, "Start", new object[0], null, null, null), length2) }, null, null);
			NewLateBinding.LateCall(objectValue2, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
			object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(rng, null, "Duplicate", new object[0], null, null, null));
			NewLateBinding.LateSet(objectValue3, null, "Start", new object[1] { Operators.AddObject(NewLateBinding.LateGet(rng, null, "Start", new object[0], null, null, null), num) }, null, null);
			NewLateBinding.LateSet(objectValue3, null, "End", new object[1] { Operators.AddObject(NewLateBinding.LateGet(objectValue3, null, "Start", new object[0], null, null, null), length) }, null, null);
			NewLateBinding.LateCall(objectValue3, null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
		}
	}

	private void ToggleRevision(bool isOn = true)
	{
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
		}
		try
		{
			NewLateBinding.LateCall(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "CommandBars", new object[0], null, null, null), null, "FindControl", new object[1] { 204 }, new string[1] { "ID" }, null, null), null, "Execute", new object[0], null, null, null, IgnoreReturn: true);
			if (!isOn)
			{
				NewLateBinding.LateCall(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "CommandBars", new object[0], null, null, null), null, "FindControl", new object[1] { 204 }, new string[1] { "ID" }, null, null), null, "Execute", new object[0], null, null, null, IgnoreReturn: true);
			}
			return;
		}
		catch (Exception)
		{
		}
		try
		{
			NewLateBinding.LateCall(obj, null, "Activate", new object[0], null, null, null, IgnoreReturn: true);
			SendKeys.Send("^+e");
			if (!isOn)
			{
				SendKeys.Send("^+e");
			}
		}
		catch (Exception)
		{
		}
	}

	private void EditDoc()
	{
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			catch (Exception)
			{
				Focus();
				Interaction.MsgBox("请先打开 Word 或 WPS 并加载文档。", MsgBoxStyle.Exclamation);
				return;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			Focus();
			Interaction.MsgBox("当前没有打开的文档。", MsgBoxStyle.Exclamation);
			return;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null));
		Clipboard.Clear();
		Clipboard.SetData(DataFormats.Rtf, rtbReplace1.Rtf);
		NewLateBinding.LateCall(objectValue, null, "Paste", new object[0], null, null, null, IgnoreReturn: true);
		Thread.Sleep(50);
		NoteToDocx();
		UpdateStatus("已粘贴");
	}

	public void HighlightReplaced()
	{
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			catch (Exception)
			{
				Interaction.MsgBox("请先打开 Word 或 WPS 并加载文档。", MsgBoxStyle.Exclamation);
				return;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			Interaction.MsgBox("当前没有打开的文档。", MsgBoxStyle.Exclamation);
			return;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null));
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null), null, "Text", new object[0], null, null, null), null, "Trim", new object[0], null, null, null), "", TextCompare: false))
		{
			Interaction.MsgBox("请先选中要处理的部分文本。", MsgBoxStyle.Exclamation);
			return;
		}
		foreach (Dictionary<string, string> edit in GlobalVariables.edits)
		{
			string text = edit["replacedText"].Trim();
			string text2 = edit["editReason"];
			string text3 = edit["decision"];
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Range", new object[0], null, null, null), null, "Duplicate", new object[0], null, null, null));
			object instance = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
			NewLateBinding.LateCall(instance, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateSetComplex(instance, null, "Text", new object[1] { text }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "Text", new object[1] { "" }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Forward", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Wrap", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "Format", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateSetComplex(instance, null, "MatchCase", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
			NewLateBinding.LateCall(instance, null, "Execute", new object[0], null, null, null, IgnoreReturn: true);
			instance = null;
			while (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null), null, "Found", new object[0], null, null, null)))
			{
				objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null), null, "Parent", new object[0], null, null, null));
				NewLateBinding.LateSet(objectValue2, null, "HighlightColorIndex", new object[1] { 7 }, null, null);
				NewLateBinding.LateCall(objectValue2, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
				string text4 = "修改理由：" + text2 + "\r\n决定：" + text3;
				try
				{
					object instance2 = NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null), null, "Comments", new object[0], null, null, null);
					object[] array = new object[2] { objectValue2, text4 };
					object[] array2 = array;
					bool[] array3 = new bool[2] { true, true };
					bool[] array4 = array3;
					NewLateBinding.LateCall(instance2, null, "Add", array, null, null, array3, IgnoreReturn: true);
					if (array4[0])
					{
						objectValue2 = RuntimeHelpers.GetObjectValue(array2[0]);
					}
					if (array4[1])
					{
						text4 = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(string));
					}
				}
				catch (Exception)
				{
				}
				NewLateBinding.LateCall(objectValue2, null, "Collapse", new object[1] { 0 }, null, null, null, IgnoreReturn: true);
				NewLateBinding.LateCall(NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null), null, "Execute", new object[0], null, null, null, IgnoreReturn: true);
			}
		}
		Interaction.MsgBox("已高亮全部替换位置并完成批注。", MsgBoxStyle.Information);
	}

	public void TrimEditsAdv()
	{
		checked
		{
			int num = GlobalVariables.edits.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				Dictionary<string, string> dictionary = GlobalVariables.edits[i];
				string text = dictionary["findText"];
				string text2 = dictionary["replacedText"];
				if (!text.Contains(" ") && !text2.Contains(" "))
				{
					int j;
					for (j = 0; j < text.Length - 4 && j < text2.Length - 4 && text[j] == text2[j]; j++)
					{
					}
					int k;
					for (k = 0; k < text.Length - j - 4 && k < text2.Length - j - 4 && text[text.Length - 1 - k] == text2[text2.Length - 1 - k]; k++)
					{
					}
					string text3 = text.Substring(j, text.Length - j - k);
					string text4 = text2.Substring(j, text2.Length - j - k);
					if (text3.Length == 0 && j > 0)
					{
						text3 = text.Substring(Math.Max(0, j - 1), 2);
					}
					if (text4.Length == 0 && j > 0)
					{
						text4 = text2.Substring(Math.Max(0, j - 1), 2);
					}
					dictionary["findText"] = text3;
					dictionary["replacedText"] = text4;
				}
			}
		}
	}

	private void SetReferenceSuperscript(object sel)
	{
		string text = Conversions.ToString(NewLateBinding.LateGet(sel, null, "Text", new object[0], null, null, null));
		checked
		{
			if (!Regex.IsMatch(text.TrimStart(), "^\\[\\d+\\]"))
			{
				MatchCollection matchCollection = Regex.Matches(text, "\\[([\\d,\\-]+)\\]");
				int num = matchCollection.Count - 1;
				for (int i = num; i >= 0; i += -1)
				{
					Match match = matchCollection[i];
					object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(sel, null, "Document", new object[0], null, null, null), null, "Range", new object[2]
					{
						Operators.AddObject(NewLateBinding.LateGet(sel, null, "Start", new object[0], null, null, null), match.Index),
						Operators.AddObject(Operators.AddObject(NewLateBinding.LateGet(sel, null, "Start", new object[0], null, null, null), match.Index), match.Length)
					}, null, null, null));
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue, null, "Font", new object[0], null, null, null), null, "Superscript", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
				}
			}
		}
	}

	private void ReviseCurrentParagraph()
	{
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			catch (Exception)
			{
				Focus();
				Interaction.MsgBox("请先打开 Word 或 WPS 并加载文档。", MsgBoxStyle.Exclamation);
				return;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			Focus();
			Interaction.MsgBox("当前没有打开的文档。", MsgBoxStyle.Exclamation);
			return;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Paragraphs", new object[1] { 1 }, null, null, null));
		if (objectValue3 != null)
		{
			object objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue3, null, "Range", new object[0], null, null, null));
			ProcessParagraph(RuntimeHelpers.GetObjectValue(objectValue4));
			NewLateBinding.LateSet(obj, null, "Visible", new object[1] { true }, null, null);
			NewLateBinding.LateCall(obj, null, "Activate", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(objectValue4, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
		}
	}

	private void ReviseAll()
	{
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			catch (Exception)
			{
				Focus();
				Interaction.MsgBox("请先打开 Word 或 WPS 并加载文档。", MsgBoxStyle.Exclamation);
				return;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			Focus();
			Interaction.MsgBox("当前没有打开的文档。", MsgBoxStyle.Exclamation);
			return;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Paragraphs", new object[1] { 1 }, null, null, null));
		while (objectValue3 != null)
		{
			object objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue3, null, "Range", new object[0], null, null, null));
			ProcessParagraph(RuntimeHelpers.GetObjectValue(objectValue4));
			NewLateBinding.LateSet(obj, null, "Visible", new object[1] { true }, null, null);
			NewLateBinding.LateCall(obj, null, "Activate", new object[0], null, null, null, IgnoreReturn: true);
			NewLateBinding.LateCall(objectValue4, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
			try
			{
				objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue3, null, "Next", new object[0], null, null, null));
			}
			catch (Exception)
			{
				break;
			}
			Thread.Sleep(200);
		}
		Focus();
		Interaction.MsgBox("格式修订已完成。", MsgBoxStyle.Information);
	}

	private void FindAndHighlight(string findText)
	{
		object obj = null;
		try
		{
			obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
		}
		catch (Exception)
		{
			try
			{
				obj = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			}
			catch (Exception)
			{
				Focus();
				Interaction.MsgBox("请先打开 Word 或 WPS 并加载文档。", MsgBoxStyle.Exclamation);
				return;
			}
		}
		if (Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
		{
			Focus();
			Interaction.MsgBox("当前没有打开的文档。", MsgBoxStyle.Exclamation);
			return;
		}
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null));
		object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Content", new object[0], null, null, null));
		object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Content", new object[0], null, null, null));
		NewLateBinding.LateSet(objectValue3, null, "HighlightColorIndex", new object[1] { 0 }, null, null);
		object instance = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
		NewLateBinding.LateCall(instance, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateSetComplex(instance, null, "Text", new object[1] { findText }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(instance, null, "Forward", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(instance, null, "Wrap", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(instance, null, "Format", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(instance, null, "MatchCase", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
		NewLateBinding.LateSetComplex(instance, null, "MatchWholeWord", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
		instance = null;
		if (Conversions.ToBoolean(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null), null, "Execute", new object[0], null, null, null)))
		{
			NewLateBinding.LateSet(objectValue2, null, "HighlightColorIndex", new object[1] { 7 }, null, null);
			object instance2 = NewLateBinding.LateGet(obj, null, "ActiveWindow", new object[0], null, null, null);
			object[] array = new object[2] { objectValue2, true };
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, false };
			bool[] array4 = array3;
			NewLateBinding.LateCall(instance2, null, "ScrollIntoView", array, null, null, array3, IgnoreReturn: true);
			if (array4[0])
			{
				objectValue2 = RuntimeHelpers.GetObjectValue(array2[0]);
			}
			UpdateStatus($"已高亮定位：【{findText}】", "Green");
		}
		else
		{
			UpdateStatus($"未找到：【{findText}】", "Orange");
		}
	}

	private int GetWordWpsStatus()
	{
		try
		{
			object wordApp = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
			if (wordApp != null)
			{
				try
				{
					return (!Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(wordApp, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false)) ? 1 : 2;
				}
				catch (Exception)
				{
					return 1;
				}
			}
		}
		catch (Exception)
		{
		}
		try
		{
			object wpsAppInstance = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Kwps.Application"));
			if (wpsAppInstance != null)
			{
				try
				{
					return (!Operators.ConditionalCompareObjectGreater(NewLateBinding.LateGet(NewLateBinding.LateGet(wpsAppInstance, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false)) ? 1 : 2;
				}
				catch (Exception)
				{
					return 1;
				}
			}
		}
		catch (Exception)
		{
		}
		return 0;
	}

}
