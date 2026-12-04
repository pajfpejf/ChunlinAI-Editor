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
/// 审校结果预览与导出：HTML 模板渲染、WebBrowser 缩放与 PNG 导出。
/// </summary>
public partial class ChunlinAIEditor
{
	private void ExtractFirstLineToReplaceBox()
	{
		if (InvokeRequired)
		{
			Invoke((MethodInvoker)(() =>
			{
				ExtractFirstLineToReplaceBox();
			}));
			return;
		}
		string value = rtbNote1.Text.Split("\r\n".ToCharArray(), StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
		if (!string.IsNullOrEmpty(value))
		{
			Clipboard.SetText(value);
			rtbReplace1.SelectAll();
			rtbReplace1.Paste();
			rtbReplace1.ScrollToCaret();
			UpdateStatus("AI润色结果已自动填充");
		}
	}

	private void ExtractFirstLineWithFormatting()
	{
		int num = rtbNote1.Text.IndexOf("\r\n");
		if (num > 0)
		{
			rtbNote1.Select(0, num);
			rtbNote1.Copy();
			rtbReplace1.SelectAll();
			rtbReplace1.Paste();
		}
	}

	public string FindDifferences(string str1, string str2)
	{
		string text = "";
		if (string.IsNullOrEmpty(str1) || string.IsNullOrEmpty(str2))
		{
			return "";
		}
		int num = Math.Min(str1.Length, str2.Length);
		int num2 = -1;
		int num3 = -1;
		int num4 = 1;
		checked
		{
			int num5 = num - 1;
			for (num4 = 0; num4 <= num5; num4++)
			{
				if (str1[num4] != str2[num4])
				{
					num2 = num4;
					break;
				}
			}
			if (num2 == -1)
			{
				num2 = num - 1;
			}
			int num6 = num;
			for (num4 = 1; num4 <= num6; num4++)
			{
				if (str1[str1.Length - num4] != str2[str2.Length - num4])
				{
					num3 = str2.Length - num4;
					break;
				}
			}
			if (num3 == num2)
			{
				if (num2 > 0)
				{
					num2--;
				}
				else if (num2 == 0)
				{
					num3++;
				}
			}
			if (num3 == -1)
			{
				text = str2;
			}
			else
			{
				text = ((num2 <= 0 || num3 >= str2.Length || num3 - num2 <= 0) ? str2 : str2.Substring(num2, num3 - num2 + 1));
			}
			if (Operators.CompareString(text, "", TextCompare: false) == 0)
			{
				text = str2;
			}
			return text;
		}
	}

	private string CalculateDifference(string original, string modified)
	{
		int i = 0;
		for (; i < original.Length && i < modified.Length && original[i] == modified[i]; i = checked(i + 1))
		{
		}
		if (i < original.Length)
		{
			return original.Substring(i);
		}
		if (i < modified.Length)
		{
			return modified.Substring(i);
		}
		return "";
	}

	private void HighlightText(RichTextBox richTextBox, string HLText)
	{
		int selectionStart = richTextBox.SelectionStart;
		int selectionLength = richTextBox.SelectionLength;
		int num = 0;
		while (num < richTextBox.TextLength)
		{
			int num2 = richTextBox.Find(HLText, num, RichTextBoxFinds.None);
			if (num2 != -1)
			{
				richTextBox.SelectionStart = num2;
				richTextBox.SelectionLength = HLText.Length;
				richTextBox.SelectionColor = Color.Blue;
				richTextBox.SelectionBackColor = Color.Yellow;
				num = checked(num2 + HLText.Length);
				continue;
			}
			break;
		}
		richTextBox.SelectionStart = selectionStart;
		richTextBox.SelectionLength = selectionLength;
	}

	private void SetTextFormat(RichTextBox richTextBox, Color textColor, string highlightText = "")
	{
		int selectionStart = richTextBox.SelectionStart;
		int selectionLength = richTextBox.SelectionLength;
		richTextBox.Clear();
		richTextBox.Font = new Font("Microsoft YaHei", 10f, FontStyle.Regular);
		richTextBox.ForeColor = textColor;
		richTextBox.AppendText(richTextBox.Text);
		if (!string.IsNullOrEmpty(highlightText))
		{
			int num = 0;
			while (num < richTextBox.Text.Length)
			{
				num = richTextBox.Find(highlightText, num, RichTextBoxFinds.None);
				if (num != -1)
				{
					richTextBox.SelectionStart = num;
					richTextBox.SelectionLength = highlightText.Length;
					richTextBox.SelectionColor = Color.Red;
					num = checked(num + highlightText.Length);
					continue;
				}
				break;
			}
		}
		richTextBox.SelectionStart = selectionStart;
		richTextBox.SelectionLength = selectionLength;
	}

	public void HtmReport(string title, string JsonItems)
	{
		string path = Path.Combine(System.Windows.Forms.Application.StartupPath, "inc\\ReportTemplate.htm");
		if (File.Exists(path))
		{
			htmlTemplate = File.ReadAllText(path, Encoding.UTF8);
		}
		else
		{
			htmlTemplate = rtbReportTemplate.Text;
		}
		htmlTemplate = htmlTemplate.Replace("{{TITLE}}", title);
		htmlTemplate = htmlTemplate.Replace("{{JSONITEMS}}", JsonItems);
		htmlTemplate = htmlTemplate.Replace("{{SOFTWARE}}", GlobalVariables.softNameEN + GlobalVariables.softVersion);
		string path2 = Path.Combine(originalDir, "审改报告：" + FirstLine + ".htm");
		File.WriteAllText(path2, htmlTemplate, Encoding.UTF8);
	}

	/// <summary>
	/// 展示当前索引对应的审校记录预览，并在文档中高亮定位原文。
	/// </summary>
	private void ShowCurrentRecord()
	{
		try
		{
			if (currentIndex < 0)
			{
				currentIndex = 0;
			}
			if (currentIndex >= GlobalVariables.edits.Count)
			{
				currentIndex = checked(GlobalVariables.edits.Count - 1);
			}
			Dictionary<string, string> record = GlobalVariables.edits[currentIndex];
			string decision = record["decision"];
			ShowEditPreview(currentIndex);
			switch (decision)
			{
			case "改":
			case "可改":
				chkNotToReplace.Checked = false;
				break;
			case "不改":
				chkNotToReplace.Checked = true;
				break;
			}
			FindAndHighlight(record["findText"]);
		}
		catch (Exception)
		{
		}
	}

	private void SaveCurrentRecord(string FieldStr, bool YesOrNo)
	{
		if ((currentIndex < 0) | (currentIndex >= GlobalVariables.edits.Count))
		{
			return;
		}
		if (Operators.CompareString(FieldStr, "decision", TextCompare: false) != 0)
		{
			if (Operators.CompareString(FieldStr, "suggest", TextCompare: false) == 0)
			{
			}
		}
		else if (YesOrNo)
		{
			GlobalVariables.edits[currentIndex]["decision"] = "不改";
		}
		else
		{
			GlobalVariables.edits[currentIndex]["decision"] = "改";
		}
	}

	private void HighlightDiff(RichTextBox rtb1, RichTextBox rtb2)
	{
		rtb1.SelectAll();
		rtb1.SelectionBackColor = Color.LightYellow;
		rtb2.SelectAll();
		rtb2.SelectionBackColor = Color.LightGreen;
	}

	public void ShowEditPreview(int recordIndex)
	{
		if (recordIndex < 0 || recordIndex >= GlobalVariables.edits.Count)
		{
			MessageBox.Show("记录索引无效，请检查");
			return;
		}
		Dictionary<string, string> dict = GlobalVariables.edits[recordIndex];
		string dictValue = GetDictValue(dict, "findText");
		string dictValue2 = GetDictValue(dict, "replacedText");
		string dictValue3 = GetDictValue(dict, "editReason");
		string dictValue4 = GetDictValue(dict, "decision");
		string dictValue5 = GetDictValue(dict, "suggest");
		string text = "绿色";
		if (Operators.CompareString(dictValue4, "改", TextCompare: false) != 0)
		{
			text = ((Operators.CompareString(dictValue4, "可改", TextCompare: false) != 0) ? "灰色" : "绿色");
		}
		else
		{
			text = "红色";
		}
		if (Operators.CompareString(dictValue5, "需核", TextCompare: false) == 0)
		{
			text = "橙色";
		}
		switch (dictValue4)
		{
		case "不改":
			chkNotToReplace.Checked = true;
			break;
		case "可改":
			chkNotToReplace.Checked = false;
			break;
		case "改":
			chkNotToReplace.Checked = false;
			break;
		}
		string newValue = ProcessHighlight(dictValue2, text);
		string newValue2 = EscapeHtml(dictValue);
		string newValue3 = EscapeHtml(dictValue3);
		string path = Path.Combine(System.Windows.Forms.Application.StartupPath, "inc\\EditTemplate.htm");
		if (File.Exists(path))
		{
			EditTemplate = File.ReadAllText(path, Encoding.UTF8);
		}
		else
		{
			EditTemplate = rtbEditTemplate.Text;
		}
		EditTemplate = EditTemplate.Replace("{{ORIGINAL}}", newValue2);
		EditTemplate = EditTemplate.Replace("{{MODIFIED}}", newValue);
		EditTemplate = EditTemplate.Replace("{{REASON}}", newValue3);
		EditTemplate = EditTemplate.Replace("{{SOFTWARE}}", GlobalVariables.softNameEN + GlobalVariables.softVersion);
		string text2 = "";
		if (Operators.CompareString(dictValue4, "改", TextCompare: false) != 0)
		{
			text2 = ((Operators.CompareString(dictValue4, "可改", TextCompare: false) != 0) ? "badge-keep" : "badge-optional");
		}
		else
		{
			text2 = "badge-change";
		}
		EditTemplate = EditTemplate.Replace("{{DECISION}}", dictValue4);
		EditTemplate = EditTemplate.Replace("{{BADGE_EXTRA}}", text2);
		string text3 = "";
		if (Operators.CompareString(dictValue5, "需核", TextCompare: false) != 0)
		{
			text3 = ((Operators.CompareString(dictValue5, "不核", TextCompare: false) != 0) ? "" : "");
		}
		else
		{
			text3 = "suggest-verify";
			text2 = "badge-verify";
		}
		EditTemplate = EditTemplate.Replace("{{SUGGESTION}}", dictValue5);
		EditTemplate = EditTemplate.Replace("{{SUGGEST_EXTRA}}", text3);
		web1.DocumentText = EditTemplate;
	}

	private void WriteIndexHtm()
	{
		string path = Path.Combine(System.Windows.Forms.Application.StartupPath, "inc\\IndexTemplate.htm");
		if (File.Exists(path))
		{
			IndexTemplate = File.ReadAllText(path, Encoding.UTF8);
		}
		else
		{
			IndexTemplate = rtbIndexTemplate.Text;
		}
		IndexTemplate = IndexTemplate.Replace("{{SOFTWARE}}", GlobalVariables.softNameEN + GlobalVariables.softVersion);
		string text = Path.Combine(System.Windows.Forms.Application.StartupPath, "Readme.htm");
		File.WriteAllText(text, IndexTemplate, Encoding.UTF8);
		web1.Navigate(text);
	}

	private string GetDictValue(Dictionary<string, string> dict, string key)
	{
		if (dict != null && dict.ContainsKey(key))
		{
			return dict[key] ?? "";
		}
		return "";
	}

	private string ProcessHighlight(string text, string hlCode)
	{
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		string text2 = EscapeHtml(text);
		string highlightColor = GetHighlightColor(hlCode);
		string highlightBgColor = GetHighlightBgColor(hlCode);
		text2 = ProcessTagToHtml(text2, "┌", "┐", "sub", highlightColor, highlightBgColor);
		text2 = ProcessTagToHtml(text2, "└", "┘", "sup", highlightColor, highlightBgColor);
		text2 = ProcessTagToHtml(text2, "«", "»", "em", highlightColor, highlightBgColor);
		text2 = ProcessTagToHtml(text2, "╠", "╣", "strong", highlightColor, highlightBgColor);
		text2 = ProcessTagToHtml(text2, "┣", "┫", "strongem", highlightColor, highlightBgColor);
		return ProcessTagToHtml(text2, "『", "』", "highlight", highlightColor, highlightBgColor);
	}

	private string GetHighlightColor(string hlCode)
	{
		return hlCode switch
		{
			"红色" => "#d32f2f", 
			"绿色" => "#2e7d32", 
			"橙色" => "#ed6c02", 
			"灰色" => "#757575", 
			"蓝色" => "#1976d2", 
			_ => "#0066cc", 
		};
	}

	private string GetHighlightBgColor(string hlCode)
	{
		return hlCode switch
		{
			"红色" => "#ffebee", 
			"绿色" => "#e8f5e9", 
			"橙色" => "#fff3e0", 
			"灰色" => "#f5f5f5", 
			"蓝色" => "#e3f2fd", 
			_ => "#e6f0ff", 
		};
	}

	private string ProcessTagToHtml(string text, string startTag, string endTag, string htmlTag, string color, string bgColor)
	{
		string text2 = text;
		int startIndex = 0;
		checked
		{
			while (true)
			{
				int num = text2.IndexOf(startTag, startIndex);
				if (num == -1)
				{
					break;
				}
				int num2 = text2.IndexOf(endTag, num + startTag.Length);
				if (num2 == -1)
				{
					break;
				}
				string text3 = text2.Substring(num + startTag.Length, num2 - num - startTag.Length);
				if (string.IsNullOrEmpty(text3))
				{
					text2 = text2.Substring(0, num) + text2.Substring(num2 + endTag.Length);
					continue;
				}
				string text4 = "";
				switch (htmlTag)
				{
				case "sub":
					text4 = $"<sub class='fmt-sub' style='color:{color};background-color:{bgColor};'>{text3}</sub>";
					break;
				case "sup":
					text4 = $"<sup class='fmt-sup' style='color:{color};background-color:{bgColor};'>{text3}</sup>";
					break;
				case "em":
					text4 = $"<em class='fmt-em' style='color:{color};background-color:{bgColor};'>{text3}</em>";
					break;
				case "strong":
					text4 = $"<strong class='fmt-strong' style='color:{color};background-color:{bgColor};'>{text3}</strong>";
					break;
				case "strongem":
					text4 = $"<strong class='fmt-strong' style='color:{color};background-color:{bgColor};'><em class='fmt-em'>{text3}</em></strong>";
					break;
				case "highlight":
					text4 = $"<span class='highlight' style='color:{color};background-color:{bgColor};'>{text3}</span>";
					break;
				case "paren-highlight":
					return $"<span class='fmt-paren' style='color:{color};background-color:{bgColor};padding:0 2px;border-radius:3px;'>{text3}</span>";
				default:
					text4 = text3;
					break;
				}
				text2 = text2.Substring(0, num) + text4 + text2.Substring(num2 + endTag.Length);
				startIndex = num + text4.Length;
			}
			return text2;
		}
	}

	private string EscapeHtml(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return "";
		}
		string text2 = text;
		text2 = text2.Replace("&", "&amp;");
		text2 = text2.Replace("<", "&lt;");
		text2 = text2.Replace(">", "&gt;");
		text2 = text2.Replace("\"", "&quot;");
		return text2.Replace("'", "&#39;");
	}

	private void web1_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
	{
		try
		{
			web1.Document.Body.Style = "overflow: auto;";
			if (zoomPercentValue != 100)
			{
				ApplyZoomToWebBrowser();
			}
		}
		catch (Exception)
		{
		}
	}

	private void ApplyZoomToWebBrowser()
	{
		try
		{
			if (web1 != null && (object)web1.Document != null && (object)web1.Document.Body != null)
			{
				double num = 1.0;
				switch (zoomPercentValue)
				{
				case 100:
					num = 1.0;
					break;
				case 130:
					num = 1.3;
					break;
				case 150:
					num = 1.5;
					break;
				}
				string text = "document.body.style.zoom = '" + num.ToString(CultureInfo.InvariantCulture) + "';";
				web1.Document.InvokeScript("eval", new object[1] { text });
			}
		}
		catch (Exception)
		{
		}
	}

	private string SanitizeFileName(string fileName, string replacementChar = "")
	{
		if (string.IsNullOrEmpty(fileName))
		{
			return "未命名";
		}
		char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
		string text = fileName;
		char[] array = invalidFileNameChars;
		foreach (char c in array)
		{
			text = text.Replace(c.ToString(), replacementChar);
		}
		string[] array2 = new string[40]
		{
			"\"", "'", "`", "~", "@", "#", "$", "%", "^", "&",
			"*", "(", ")", "+", "=", "{", "}", "[", "]", "|",
			"\\", ":", ";", "<", ">", "?", "/", "，", "。", "；",
			"：", "？", "！", "\", \"", "‘", "’", "·", "…", "—", "～"
		};
		string[] array3 = array2;
		foreach (string oldValue in array3)
		{
			text = text.Replace(oldValue, replacementChar);
		}
		text = text.Trim();
		text = text.TrimEnd('.');
		text = text.TrimStart('.');
		if (text.Length > 200)
		{
			text = text.Substring(0, 200);
		}
		if (string.IsNullOrEmpty(text))
		{
			text = "审改报告";
		}
		return text;
	}

	private async void SaveWebPageToPng(string FileNm)
	{
		int num = web1.Height;
		int num2 = Height;
		int top = Top;
		int num3 = Panel2.Height;
		int scrollTop = 0;
		checked
		{
			try
			{
				btnSaveWebPage.Visible = false;
				Dictionary<string, string> dict = GlobalVariables.edits[currentIndex];
				GetDictValue(dict, "findText");
				GetDictValue(dict, "replacedText");
				string dictValue = GetDictValue(dict, "editReason");
				GetDictValue(dict, "decision");
				GetDictValue(dict, "suggest");
				string arg = SanitizeFileName(FileNm);
				string arg2 = SanitizeFileName(dictValue);
				string arg3 = DateTime.Now.ToString("yyyyMMdd_HHmmss");
				string text = $"{arg}{arg2}_{arg3}";
				if (text.Length > 200)
				{
					text = text.Substring(0, 200);
				}
				await WaitForPageReady();
				int num4 = GetWebPageFullHeight();
				if (num4 < num)
				{
					num4 = num;
				}
				if ((object)web1.Document != null && (object)web1.Document.Body != null)
				{
					scrollTop = web1.Document.Body.ScrollTop;
				}
				web1.Height = num4;
				int num5 = num4 - num;
				Panel2.Height = web1.Height + 10;
				Height = web1.Height + 15;
				Top = top - num5;
				await Task.Delay(200);
				System.Windows.Forms.Application.DoEvents();
				if ((object)web1.Document != null && (object)web1.Document.Body != null)
				{
					web1.Document.Body.ScrollTop = 0;
				}
				await Task.Delay(100);
				using Bitmap bitmap = new Bitmap(web1.Width, web1.Height);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.CompositingQuality = CompositingQuality.HighQuality;
					graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
					Point point = web1.PointToScreen(Point.Empty);
					graphics.CopyFromScreen(point.X, point.Y, 0, 0, web1.Size);
				}
				using SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "PNG图片|*.png";
				saveFileDialog.DefaultExt = "png";
				saveFileDialog.FileName = text;
				saveFileDialog.RestoreDirectory = true;
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					bitmap.Save(saveFileDialog.FileName, ImageFormat.Png);
					UpdateStatus("保存成功", "Green");
				}
				else
				{
					UpdateStatus("已取消保存");
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				UpdateStatus($"保存失败: {ex3.Message}", "Red");
				MessageBox.Show(string.Format("保存失败:{0}{1}", "\r\n", ex3.Message), "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			finally
			{
				web1.Height = num;
				Height = num2;
				Panel2.Height = num3;
				Top = top;
				if ((object)web1.Document != null && (object)web1.Document.Body != null)
				{
					web1.Document.Body.ScrollTop = scrollTop;
				}
				System.Windows.Forms.Application.DoEvents();
				btnSaveWebPage.Visible = true;
			}
		}
	}

	private async Task WaitForPageReady()
	{
		while (web1.ReadyState != WebBrowserReadyState.Complete)
		{
			await Task.Delay(100);
			System.Windows.Forms.Application.DoEvents();
		}
		await Task.Delay(300);
	}

	private int GetWebPageFullHeight()
	{
		int result;
		try
		{
			if ((object)web1.Document == null || (object)web1.Document.Body == null)
			{
				result = web1.Height;
			}
			else
			{
				string text = "document.documentElement.scrollHeight || document.body.scrollHeight;";
				object objectValue = RuntimeHelpers.GetObjectValue(web1.Document.InvokeScript("eval", new object[1] { text }));
				result = ((objectValue == null || !Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(objectValue))) ? web1.Height : Convert.ToInt32(RuntimeHelpers.GetObjectValue(objectValue)));
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			result = web1.Height;
		}
		return result;
	}

}
