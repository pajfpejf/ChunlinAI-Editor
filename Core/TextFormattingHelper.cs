using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ChunlinAIEditV170;

/// <summary>
/// 文本格式化、差异高亮与 AI 审校结果后处理辅助类。
/// </summary>
internal static class TextFormattingHelper
{
	/// <summary>
	/// 按科技出版规范对数字的整数与小数部分每三位添加空格分隔。
	/// </summary>
	public static string FormatNumberWithSpaces(string input)
	{
		string[] parts = input.Split('.');
		string integerPart = parts[0];
		string decimalPart = (parts.Length > 1) ? parts[1] : "";
		StringBuilder formattedBuilder = new StringBuilder();

		checked
		{
			for (int i = integerPart.Length - 1; i >= 0; i--)
			{
				formattedBuilder.Insert(0, integerPart[i]);
				unchecked
				{
					if (checked(integerPart.Length - i) % 3 == 0 && i != 0)
					{
						formattedBuilder.Insert(0, " ");
					}
				}
			}

			if (!string.IsNullOrEmpty(decimalPart))
			{
				formattedBuilder.Append('.');
				for (int j = 0; j < decimalPart.Length; j++)
				{
					formattedBuilder.Append(decimalPart[j]);
					if (unchecked(checked(j + 1) % 3) == 0 && j != decimalPart.Length - 1)
					{
						formattedBuilder.Append(' ');
					}
				}
			}
			return formattedBuilder.ToString();
		}
	}

	/// <summary>
	/// 自动为常见化学式与离子补全上标（└...┘）和下标（┌...┐）内部标记。
	/// </summary>
	public static string AutoFormatChemicalFormula(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return text;
		}
		if (text.Contains("┌") || text.Contains("┐") || text.Contains("└") || text.Contains("┘"))
		{
			return text;
		}

		string formattedText = text;
		Dictionary<string, string> formulaMap = new Dictionary<string, string>
		{
			{ "Li+", "Li└+┘" },
			{ "Na+", "Na└+┘" },
			{ "K+", "K└+┘" },
			{ "Ag+", "Ag└+┘" },
			{ "Cu+", "Cu└+┘" },
			{ "H+", "H└+┘" },
			{ "F-", "F└-┘" },
			{ "Cl-", "Cl└-┘" },
			{ "Br-", "Br└-┘" },
			{ "I-", "I└-┘" },
			{ "OH-", "OH└-┘" },
			{ "Mg2+", "Mg└2+┘" },
			{ "Ca2+", "Ca└2+┘" },
			{ "Ba2+", "Ba└2+┘" },
			{ "Zn2+", "Zn└2+┘" },
			{ "Fe2+", "Fe└2+┘" },
			{ "Cu2+", "Cu└2+┘" },
			{ "Mn2+", "Mn└2+┘" },
			{ "Co2+", "Co└2+┘" },
			{ "Ni2+", "Ni└2+┘" },
			{ "O2-", "O└2-┘" },
			{ "S2-", "S└2-┘" },
			{ "Al3+", "Al└3+┘" },
			{ "Fe3+", "Fe└3+┘" },
			{ "Cr3+", "Cr└3+┘" },
			{ "NH4+", "NH┌4┐└+┘" },
			{ "NO3-", "NO┌3┐└-┘" },
			{ "NO2-", "NO┌2┐└-┘" },
			{ "ClO4-", "ClO┌4┐└-┘" },
			{ "MnO4-", "MnO┌4┐└-┘" },
			{ "SO42-", "SO┌4┐└2-┘" },
			{ "SO32-", "SO┌3┐└2-┘" },
			{ "CO32-", "CO┌3┐└2-┘" },
			{ "CrO42-", "CrO┌4┐└2-┘" },
			{ "PO43-", "PO┌4┐└3-┘" },
			{ "H2O", "H┌2┐O" },
			{ "CO2", "CO┌2┐" },
			{ "CH4", "CH┌4┐" },
			{ "NH3", "NH┌3┐" },
			{ "H2SO4", "H┌2┐SO┌4┐" },
			{ "HNO3", "HNO┌3┐" },
			{ "NaOH", "NaOH" },
			{ "CaCO3", "CaCO┌3┐" },
			{ "NaCl", "NaCl" },
			{ "KCl", "KCl" },
			{ "MgO", "MgO" },
			{ "Al2O3", "Al┌2┐O┌3┐" },
			{ "Fe2O3", "Fe┌2┐O┌3┐" },
			{ "Fe3O4", "Fe┌3┐O┌4┐" }
		};

		foreach (KeyValuePair<string, string> entry in formulaMap)
		{
			if (formattedText.Contains(entry.Key))
			{
				formattedText = formattedText.Replace(entry.Key, entry.Value);
			}
		}
		return formattedText;
	}

	/// <summary>
	/// 将文献引用角标（如 [1]、[1-3]）包装为上标标记（└...┘）。
	/// </summary>
	public static string FormatCitationSuperscript(string inputText)
	{
		if (string.IsNullOrWhiteSpace(inputText))
		{
			return inputText;
		}
		if (inputText.Contains("└") || inputText.Contains("┘") || inputText.Contains("┌") || inputText.Contains("┐"))
		{
			return inputText;
		}
		const string citationPattern = "(?<=\\S|\\s)\\[\\d+[\\d\\-,]*\\]";
		return Regex.Replace(inputText, citationPattern, (Match match) => "└" + match.Value + "┘");
	}

	/// <summary>
	/// 对比原文本与修改后文本的前后缀差异，自动用『』包裹变更片段以便预览高亮。
	/// </summary>
	public static string AddHighlightByCompare(string originalText, string modifiedText)
	{
		if (string.IsNullOrWhiteSpace(modifiedText))
		{
			return modifiedText;
		}
		modifiedText = modifiedText.Replace("『』", "");
		if (modifiedText.Contains("『") && modifiedText.Contains("』"))
		{
			return modifiedText;
		}
		if (Operators.CompareString(originalText, modifiedText, TextCompare: false) == 0)
		{
			return modifiedText;
		}

		int minLength = Math.Min(originalText.Length, modifiedText.Length);
		checked
		{
			int prefixLength;
			for (prefixLength = 0; prefixLength < minLength && originalText[prefixLength] == modifiedText[prefixLength]; prefixLength++)
			{
			}
			int suffixLength;
			for (suffixLength = 0; suffixLength < minLength && originalText[originalText.Length - 1 - suffixLength] == modifiedText[modifiedText.Length - 1 - suffixLength]; suffixLength++)
			{
			}

			int diffEnd = modifiedText.Length - suffixLength;
			if (prefixLength >= diffEnd)
			{
				return modifiedText;
			}

			int highlightStart = Math.Max(0, prefixLength - 1);
			int highlightEnd = Math.Min(modifiedText.Length, diffEnd + 1);
			string prefix = modifiedText.Substring(0, highlightStart);
			string diffSegment = modifiedText.Substring(highlightStart, highlightEnd - highlightStart);
			string suffix = modifiedText.Substring(highlightEnd);
			return prefix + "『" + diffSegment + "』" + suffix;
		}
	}

	/// <summary>
	/// 修复 AI 输出中“→”后遗漏的【】括号。
	/// </summary>
	public static string FixReviewMissingBrackets(string reviewLine)
	{
		if (string.IsNullOrWhiteSpace(reviewLine))
		{
			return reviewLine;
		}
		const string missingBracketPattern = "→([^【】.]+?)。理由";
		return Regex.Replace(reviewLine, missingBracketPattern, "→【$1】。理由");
	}

	/// <summary>
	/// 检测审校意见行是否存在格式错乱或上下标幻觉标记（如多箭头或错配标记符）。
	/// </summary>
	public static bool IsHallucination(string reviewLine)
	{
		if (string.IsNullOrWhiteSpace(reviewLine))
		{
			return false;
		}
		int arrowCount = Information.UBound(Strings.Split(reviewLine, "→"));
		int bracketCount = Information.UBound(Strings.Split(reviewLine, "【"));
		bool hasMultiplePairs = arrowCount >= 2 && bracketCount >= 3;
		bool hasMismatchedScriptTags = Regex.IsMatch(reviewLine, "┌.+?┘");
		return hasMultiplePairs || hasMismatchedScriptTags;
	}
}
