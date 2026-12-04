using System;
using System.Threading.Tasks;

namespace ChunlinAIEditV170;

/// <summary>
/// 授权校验占位实现（缺失原版校验模块时的安全兜底，始终返回未授权）。
/// </summary>
internal static class ChunlinKeyInfo
{
	/// <summary>
	/// 本地序列号解析结果。
	/// </summary>
	public sealed class LocalParseResult
	{
		public bool IsValid { get; set; }

		public string UserId { get; set; } = "";

		public string ProductName { get; set; } = "";

		public int IsMember { get; set; }

		public DateTime ExpiresAt { get; set; } = DateTime.MinValue;

		public int DaysLeft { get; set; }

		public bool IsExpired { get; set; } = true;

		public string Message { get; set; } = "授权校验模块缺失，默认未授权";
	}

	/// <summary>
	/// 远程序列号详情查询结果。
	/// </summary>
	public sealed class KeyDetail
	{
		public bool IsValid { get; set; }

		public string KeyString { get; set; } = "";

		public string Message { get; set; } = "授权校验模块缺失，默认未授权";
	}

	/// <summary>
	/// 在线授权校验结果。
	/// </summary>
	public sealed class VerifyResult
	{
		public bool Success { get; set; }

		public string ProductName { get; set; } = "";

		public int IsMember { get; set; }

		public int DaysLeft { get; set; }

		public int UsageCount { get; set; }

		public string ExpiresAt { get; set; } = "";
	}

	/// <summary>
	/// 本地解析序列号（始终返回无效/未授权）。
	/// </summary>
	public static LocalParseResult ParseKeyLocal(string apiKey, string machineCode)
	{
		return new LocalParseResult();
	}

	/// <summary>
	/// 查询绑定的序列号详情（始终返回无效/未授权）。
	/// </summary>
	public static KeyDetail QueryApiKeyDetails(string email, string machineCode)
	{
		return new KeyDetail();
	}

	/// <summary>
	/// 异步校验序列号有效性（始终返回未授权）。
	/// </summary>
	public static Task<VerifyResult> VerifyKeyAsync(string apiKey, string machineCode)
	{
		return Task.FromResult(new VerifyResult());
	}
}
