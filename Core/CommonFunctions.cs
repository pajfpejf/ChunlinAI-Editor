using System;
using System.Collections.Generic;
using System.Management;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ChunlinAIEditV170;

[StandardModule]
public sealed class CommonFunctions
{
	public static string SNd;

	public static string SNu;

	public static string Email;

	public static string SN;

	public static string SNlx;

	public static bool AuDataLab;

	public static bool AuSegCapacity;

	public static bool AuGITT;

	public static bool AuPseudoCap;

	public static bool AudQdV;

	public static bool AuSPT;

	public static bool AuRotaSurf;

	public static object[] Disks;

	public static int times;

	public static int TotalTimes;

	public static int leftTimes;

	public static DateTime DeadLine;

	public static DateTime FirstDate;

	public static bool Authored;

	public static bool uAuthored;

	public static object AuthoredStr;

	public static object lineK;

	public static object lineB;

	public static object ExpA;

	public static object ExpB;

	public static object Version;

	public static string[] vMaxMin;

	public static string[] expAB;

	public static string[,] JsonData = new string[31, 7];

	public static string leftDays;

	public static string note;

	public static string SJS0;

	public static string SJS1;

	public static string SJS2;

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "GetVolumeInformationA", ExactSpelling = true, SetLastError = true)]
	public static extern long MymachineC([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpRootPathName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpVolumeNameBuffer, long nVolumeNameSize, long lpVolumeSerialNumber, long lpMaximumComponentLength, long lpFileSystemFlags, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileSystemNameBuffer, long nFileSystemNameSize);

	[DllImport("shell32.dll", CharSet = CharSet.Ansi, EntryPoint = "ShellExecuteA", ExactSpelling = true, SetLastError = true)]
	public static extern long ShellExecute(long hWnd, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpOperation, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFile, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpParameters, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpDirectory, long nShowCmd);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "GetVolumeInformationA", ExactSpelling = true, SetLastError = true)]
	public static extern long GetVolumeInformation([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpRootPathName, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpVolumeNameBuffer, long nVolumeNameSize, long lpVolumeSerialNumber, long lpMaximumComponentLength, long lpFileSystemFlags, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpFileSystemNameBuffer, long nFileSystemNameSize);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "GetDriveTypeA", ExactSpelling = true, SetLastError = true)]
	public static extern long GetDriveType([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpRootPathName);

	public static string GetDiskSerialNumber(string driveLetter)
	{
		string result = "";
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT * FROM Win32_LogicalDisk WHERE DriveType=3 AND DeviceID='" + driveLetter + ":'");
			foreach (ManagementObject item in managementObjectSearcher.Get())
			{
				string text = item["DeviceID"].ToString();
				string text2 = item["VolumeSerialNumber"].ToString();
				result = text2;
			}
		}
		catch (ManagementException ex)
		{
			ManagementException ex2 = ex;
			Console.WriteLine("WMI查询失败：" + ex2.Message);
		}
		catch (Exception ex3)
		{
			Exception ex4 = ex3;
			Console.WriteLine("获取磁盘信息时出错：" + ex4.Message);
		}
		return result;
	}

	public static string GetBetween(string originalStr, string startStr, string endStr)
	{
		int num = originalStr.IndexOf(startStr);
		if (num == -1)
		{
			return "";
		}
		checked
		{
			int num2 = originalStr.IndexOf(endStr, num + startStr.Length);
			if (num2 == -1)
			{
				return "";
			}
			return originalStr.Substring(num + startStr.Length, num2 - num - startStr.Length);
		}
	}

	public static string GetTimestampLast4Digits()
	{
		checked
		{
			long num = (long)Math.Round(DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds);
			return num.ToString().PadLeft(4, '0').Substring(num.ToString().Length - 4);
		}
	}

	public static string GetBetween0(string input, string startBracket, string endBracket)
	{
		string pattern = Regex.Escape(startBracket) + "(.*?)" + Regex.Escape(endBracket);
		Regex regex = new Regex(pattern, RegexOptions.Singleline);
		Match match = regex.Match(input);
		if (match.Success)
		{
			return match.Groups[1].Value.Trim();
		}
		return string.Empty;
	}

	public static bool IsValidEmail(string email)
	{
		if (string.IsNullOrWhiteSpace(email))
		{
			return false;
		}
		string pattern = "^[^@\\s]+@[^@\\s]+\\.[^@\\s]+$";
		return Regex.IsMatch(email, pattern);
	}

	public static string GetRtfFromRichTextBox(RichTextBox richTextBox)
	{
		string text = richTextBox.Text.Replace(Environment.NewLine, "").Replace("\r\n", "").Replace("\n", "")
			.Replace("\r", "");
		return richTextBox.Rtf;
	}

	public static string EncryptToAlpha(ref string text)
	{
		string text2 = "";
		int num = Strings.Len(text);
		for (int i = 1; i <= num; i = checked(i + 1))
		{
			int num2 = Strings.Asc(Strings.Mid(text, i, 1));
			int num3 = num2 / 16;
			int num4 = num2 % 16;
			text2 = checked(text2 + Conversions.ToString(Strings.Chr(65 + num3)) + Conversions.ToString(Strings.Chr(65 + num4)));
		}
		return text2;
	}

	/// <summary>
	/// 将双字母编码的十六进制文本解码为原始字符串。
	/// </summary>
	public static string DecryptFromAlpha(ref string encryptedText)
	{
		string decrypted = "";
		checked
		{
			try
			{
				int length = Strings.Len(encryptedText);
				for (int i = 1; i <= length; i += 2)
				{
					int highNibble = Strings.Asc(Strings.Mid(encryptedText, i, 1)) - 65;
					int lowNibble = Strings.Asc(Strings.Mid(encryptedText, i + 1, 1)) - 65;
					int charCode = highNibble * 16 + lowNibble;
					decrypted += Conversions.ToString(Strings.Chr(charCode));
				}
			}
			catch (Exception)
			{
				// 保持与原 VB On Error 一致的容错语义：解码异常时返回已解码部分
			}
			return decrypted;
		}
	}

	public static bool ContainsString(string str1, string str2)
	{
		if (string.IsNullOrEmpty(str1) | string.IsNullOrEmpty(str2))
		{
			return false;
		}
		return str1.Contains(str2);
	}

	public static DateTime GetDateAfterDays(int n)
	{
		return DateTime.Today.AddDays(n);
	}

	public static string RtfTransformor(string textString)
	{
		const string rtfHeader = "{\\rtf1\\ansi\\deff0{\\fonttbl{\\f0\\fcharset0 Microsoft YaHei;}}\\pard ";
		const string rtfFooter = "\\par}";
		textString = textString.Replace("\\", "\\\\");
		textString = textString.Replace("{", "\\{");
		textString = textString.Replace("}", "\\}");
		return $"{rtfHeader}{textString}{rtfFooter}";
	}

	public static string ClearAllHighlightsAndComments(bool includeComments = true, bool includeHighlights = true)
	{
		object obj = null;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		int num2 = 0;
		string text = "";
		checked
		{
			string result;
			try
			{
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
						result = "错误：请先打开 Word 或 WPS 并加载文档。";
						goto end_IL_0015;
					}
				}
				if (obj == null || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					result = "错误：当前没有打开的文档。";
				}
				else
				{
					object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null));
					if (includeHighlights)
					{
						try
						{
							object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Paragraphs", new object[1] { 1 }, null, null, null));
							while (objectValue2 != null)
							{
								try
								{
									object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Range", new object[0], null, null, null));
									if (Operators.ConditionalCompareObjectNotEqual(NewLateBinding.LateGet(objectValue3, null, "HighlightColorIndex", new object[0], null, null, null), 0, TextCompare: false))
									{
										NewLateBinding.LateSet(objectValue3, null, "HighlightColorIndex", new object[1] { 0 }, null, null);
										num++;
									}
								}
								catch (Exception)
								{
								}
								try
								{
									objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "Next", new object[0], null, null, null));
								}
								catch (Exception)
								{
									break;
								}
							}
							object objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Content", new object[0], null, null, null));
							object instance = NewLateBinding.LateGet(objectValue4, null, "Find", new object[0], null, null, null);
							NewLateBinding.LateCall(instance, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
							NewLateBinding.LateSetComplex(instance, null, "Highlight", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(instance, null, "Text", new object[1] { "" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "Text", new object[1] { "" }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateCall(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
							NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "Highlight", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(instance, null, "Forward", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateSetComplex(instance, null, "Wrap", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
							NewLateBinding.LateCall(instance, null, "Execute", new object[1] { 2 }, new string[1] { "Replace" }, null, null, IgnoreReturn: true);
							instance = null;
							stringBuilder.AppendLine("已清除高亮");
						}
						catch (Exception ex)
						{
							Exception ex2 = ex;
							text = text + "清除高亮时出错：" + ex2.Message + "\r\n";
						}
					}
					if (includeComments)
					{
						try
						{
							object objectValue5 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Comments", new object[0], null, null, null));
							num2 = Conversions.ToInteger(NewLateBinding.LateGet(objectValue5, null, "Count", new object[0], null, null, null));
							if (num2 > 0)
							{
								int num3 = num2;
								for (int i = num3; i >= 1; i += -1)
								{
									try
									{
										NewLateBinding.LateCall(NewLateBinding.LateIndexGet(objectValue5, new object[1] { i }, null), null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
									}
									catch (Exception)
									{
									}
								}
								stringBuilder.AppendLine("已清除 " + Conversions.ToString(num2) + " 条批注");
							}
							else
							{
								stringBuilder.AppendLine("文档中没有批注");
							}
						}
						catch (Exception ex3)
						{
							Exception ex4 = ex3;
							text = text + "清除批注时出错：" + ex4.Message + "\r\n";
						}
					}
					try
					{
						NewLateBinding.LateSet(obj, null, "ScreenUpdating", new object[1] { true }, null, null);
						NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "ActiveWindow", new object[0], null, null, null), null, "View", new object[0], null, null, null), null, "Type", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					}
					catch (Exception)
					{
					}
					result = ((!string.IsNullOrEmpty(text)) ? ("清除完成（部分操作失败）：\r\n" + stringBuilder.ToString() + "\r\n" + text) : ("清除完成！\r\n" + stringBuilder.ToString()));
				}
				end_IL_0015:;
			}
			catch (Exception ex5)
			{
				Exception ex6 = ex5;
				result = "清除失败：" + ex6.Message;
			}
			finally
			{
				if (obj != null)
				{
					try
					{
						Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj));
					}
					catch (Exception)
					{
					}
				}
			}
			return result;
		}
	}

	public static string ClearHighlights()
	{
		return ClearAllHighlightsAndComments(includeComments: false);
	}

	public static string ClearComments()
	{
		return ClearAllHighlightsAndComments(includeComments: true, includeHighlights: false);
	}

	public static string ClearAll()
	{
		return ClearAllHighlightsAndComments();
	}

	public static string ResetDocumentFormat()
	{
		object obj = null;
		StringBuilder stringBuilder = new StringBuilder();
		string result;
		try
		{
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
					result = "错误：请先打开 Word 或 WPS 并加载文档。";
					goto end_IL_0009;
				}
			}
			if (obj == null || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
			{
				result = "错误：当前没有打开的文档。";
			}
			else
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null));
				object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null));
				bool flag = Conversions.ToBoolean(NewLateBinding.LateGet(obj, null, "ScreenUpdating", new object[0], null, null, null));
				NewLateBinding.LateSet(obj, null, "ScreenUpdating", new object[1] { false }, null, null);
				try
				{
					NewLateBinding.LateCall(objectValue2, null, "WholeStory", new object[0], null, null, null, IgnoreReturn: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Shading", new object[0], null, null, null), null, "Texture", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Shading", new object[0], null, null, null), null, "ForegroundPatternColor", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Shading", new object[0], null, null, null), null, "Texture", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Shading", new object[0], null, null, null), null, "ForegroundPatternColor", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Paragraphs", new object[0], null, null, null), null, "Shading", new object[0], null, null, null), null, "Texture", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Paragraphs", new object[0], null, null, null), null, "Shading", new object[0], null, null, null), null, "BackgroundPatternColor", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue2, null, "Paragraphs", new object[0], null, null, null), null, "Shading", new object[0], null, null, null), null, "ForegroundPatternColor", new object[1] { 0 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSet(objectValue2, null, "HighlightColorIndex", new object[1] { 0 }, null, null);
					object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Content", new object[0], null, null, null));
					object instance = NewLateBinding.LateGet(objectValue3, null, "Find", new object[0], null, null, null);
					NewLateBinding.LateCall(instance, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
					NewLateBinding.LateSetComplex(instance, null, "Highlight", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance, null, "Text", new object[1] { "" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "Text", new object[1] { "" }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateCall(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "Highlight", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance, null, "Forward", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateSetComplex(instance, null, "Wrap", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
					NewLateBinding.LateCall(instance, null, "Execute", new object[1] { 2 }, new string[1] { "Replace" }, null, null, IgnoreReturn: true);
					instance = null;
					NewLateBinding.LateSetComplex(NewLateBinding.LateGet(objectValue2, null, "Font", new object[0], null, null, null), null, "Color", new object[1] { Information.RGB(0, 0, 0) }, null, null, OptimisticSet: false, RValueBase: true);
					object objectValue4 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Comments", new object[0], null, null, null));
					int num = Conversions.ToInteger(NewLateBinding.LateGet(objectValue4, null, "Count", new object[0], null, null, null));
					int num2 = num;
					for (int i = num2; i >= 1; i = checked(i + -1))
					{
						try
						{
							NewLateBinding.LateCall(NewLateBinding.LateIndexGet(objectValue4, new object[1] { i }, null), null, "Delete", new object[0], null, null, null, IgnoreReturn: true);
						}
						catch (Exception)
						{
						}
					}
					NewLateBinding.LateCall(objectValue2, null, "HomeKey", new object[1] { 6 }, null, null, null, IgnoreReturn: true);
					NewLateBinding.LateCall(objectValue2, null, "Collapse", new object[0], null, null, null, IgnoreReturn: true);
					stringBuilder.AppendLine("✓ 文字底纹已清除（包括范围、字体、段落）");
					stringBuilder.AppendLine("✓ 高亮已清除");
					stringBuilder.AppendLine("✓ 字体颜色已重置为黑色");
					stringBuilder.AppendLine("✓ 已删除 " + Conversions.ToString(num) + " 条批注");
				}
				finally
				{
					NewLateBinding.LateSet(obj, null, "ScreenUpdating", new object[1] { flag }, null, null);
				}
				result = "文档格式已重置！\r\n" + stringBuilder.ToString();
			}
			end_IL_0009:;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			result = "重置失败：" + ex2.Message;
		}
		finally
		{
			if (obj != null)
			{
				try
				{
					Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj));
				}
				catch (Exception)
				{
				}
			}
		}
		return result;
	}

	public static string AutoCorrectDocument(Dictionary<string, string> customDict = null)
	{
		object obj = null;
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		Dictionary<string, string> dictionary = ((customDict == null || customDict.Count <= 0) ? GlobalVariables.GetFindReplaceDict() : customDict);
		string result;
		try
		{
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
					result = "错误：请先打开 Word 或 WPS 并加载文档。";
					goto end_IL_0030;
				}
			}
			if (obj == null || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(obj, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
			{
				result = "错误：当前没有打开的文档。";
			}
			else
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(obj, null, "ActiveDocument", new object[0], null, null, null));
				bool flag = Conversions.ToBoolean(NewLateBinding.LateGet(obj, null, "ScreenUpdating", new object[0], null, null, null));
				NewLateBinding.LateSet(obj, null, "ScreenUpdating", new object[1] { false }, null, null);
				try
				{
					foreach (KeyValuePair<string, string> item in dictionary)
					{
						try
						{
							string key = item.Key;
							string value = item.Value;
							if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value) && Operators.CompareString(key, value, TextCompare: false) != 0)
							{
								object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "Content", new object[0], null, null, null));
								object instance = NewLateBinding.LateGet(objectValue2, null, "Find", new object[0], null, null, null);
								NewLateBinding.LateCall(instance, null, "ClearFormatting", new object[0], null, null, null, IgnoreReturn: true);
								NewLateBinding.LateSetComplex(instance, null, "Text", new object[1] { key }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(NewLateBinding.LateGet(instance, null, "Replacement", new object[0], null, null, null), null, "Text", new object[1] { value }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance, null, "Forward", new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance, null, "Wrap", new object[1] { 1 }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance, null, "Format", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance, null, "MatchCase", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateSetComplex(instance, null, "MatchWholeWord", new object[1] { false }, null, null, OptimisticSet: false, RValueBase: true);
								NewLateBinding.LateCall(instance, null, "Execute", new object[1] { 2 }, new string[1] { "Replace" }, null, null, IgnoreReturn: true);
								instance = null;
								stringBuilder.AppendLine("✓ " + key + " → " + value);
								num = checked(num + 1);
							}
						}
						catch (Exception ex)
						{
							Exception ex2 = ex;
							stringBuilder.AppendLine("✗ 处理失败：" + item.Key + " - " + ex2.Message);
						}
					}
					NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "HomeKey", new object[1] { 6 }, null, null, null, IgnoreReturn: true);
					NewLateBinding.LateCall(NewLateBinding.LateGet(obj, null, "Selection", new object[0], null, null, null), null, "Collapse", new object[0], null, null, null, IgnoreReturn: true);
					stringBuilder.Insert(0, "自动更正完成！\r\n共处理 " + Conversions.ToString(num) + " 项\r\n----------------------------\r\n");
				}
				finally
				{
					NewLateBinding.LateSet(obj, null, "ScreenUpdating", new object[1] { flag }, null, null);
				}
				result = stringBuilder.ToString();
			}
			end_IL_0030:;
		}
		catch (Exception ex3)
		{
			Exception ex4 = ex3;
			result = "自动更正失败：" + ex4.Message;
		}
		finally
		{
			if (obj != null)
			{
				try
				{
					Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(obj));
				}
				catch (Exception)
				{
				}
			}
		}
		return result;
	}
}
