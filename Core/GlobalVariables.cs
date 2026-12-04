#define DEBUG
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.Win32;

namespace ChunlinAIEditV170;

/// <summary>
/// 全局运行时配置、内置编校提示词模板、授权状态及系统环境检测模块。
/// </summary>
[StandardModule]
internal sealed class GlobalVariables
{
	public enum Role
	{
		CN,
		EN,
		SSCI,
		Proof
	}

	public static string LastVerifyRaw;

	public static string LastVerifyMessage;

	public static string LastVerifyHttpStatus;

	public static string softID;

	public static string softVersion;

	public static string ProductCode;

	public static readonly DateTime softExpirationDate;

	public static DateTime softVersionTime;

	public static readonly int tryN;

	public static readonly int apiN;

	public static string softName;

	public static string softNameEN;

	public static string softNote;

	public static string Developer;

	public static DateTime softPubTime;

	public static string UserId;

	public static string Affiliation;

	public static string SubjectCategory;

	public static string Language;

	public static string ApplicationScenarios;

	public static DateTime ExpirationDate;

	public static readonly int softPrice;

	public static readonly int softMonthPrice;

	public static string apiKey;

	public static string apiUrl;

	public static string ChunlinAPIkey;

	public static double temperature;

	public static int contextCount;

	public static int maxTokens;

	public static string AIversion;

	public static int AnswerRate;

	public static long documentEnd = 0L;

	public static int endOfDocumentCount;

	public static int TAEN;

	public static string TAESN;

	public static string TAEdsAPI;

	public static bool isYourAPI;

	public static string AuthoredDisk;

	public static string thisDisk;

	public static string os_version;

	public static string dotnet_version;

	public static string Email_dev;

	public static string Email_User;

	public static bool isAuthored;

	public static bool limitAnswers;

	public static int SpeedFactor;

	public static List<Dictionary<string, string>> edits;

	public static int leftTryN;

	public static int FontSize = 0;

	public static Role CurrentRole;

	public static string CommonEditRules;

	public static string CommonCheckPoints;

	public static string ReferPrompt;

	public static string SecondaryReviewPrompt_Simple2;

	public static string KnowledgeBase;

	public static string KnowledgeBase_SocialScience;

	public static string KnowledgeBase_EnglishJournal;

	public static string KnowledgeBase_BookProofreading;

	public static string systemPrompt;

	public static string systemPromptSCI;

	public static string systemPromptSSCI;

	public static string systemPromptProof;

	public static string Samples;

	static GlobalVariables()
	{
		LastVerifyRaw = "";
		LastVerifyMessage = "";
		LastVerifyHttpStatus = "";
		softID = "270101";
		softVersion = GetApplicationVersion();
		ProductCode = "CA-E-2026";
		softExpirationDate = DateTime.Parse("2027-01-01");
		softVersionTime = DateTime.Parse("2026-08-29");
		tryN = 0;
		apiN = 5;
		softName = "林智编";
		softNameEN = "LinEditor";
		softNote = "林智编：AI润色、AI编校；图书、期刊论文编辑加工。";
		Developer = "林(QQ:342773275)";
		softPubTime = DateTime.Parse("2025-07-11");
		UserId = Interaction.GetSetting("MyApp", "License", "UserId");
		Affiliation = "";
		SubjectCategory = "";
		Language = "中文";
		ApplicationScenarios = "";
		ExpirationDate = softExpirationDate;
		softPrice = 600;
		softMonthPrice = 100;
		apiKey = "";
		apiUrl = "https://api.deepseek.com/v1/chat/completions";
		temperature = 0.2;
		contextCount = 0;
		maxTokens = 20000;
		AIversion = "deepseek-v4-flash";
		AnswerRate = 4;
		endOfDocumentCount = 0;
		TAESN = "";
		isYourAPI = false;
		thisDisk = CommonFunctions.GetDiskSerialNumber("C");
		os_version = GetSimpleOSVersion();
		dotnet_version = GetDotNetVersion();
		Email_dev = "TanAIEditor@163.com";
		isAuthored = true;
		limitAnswers = true;
		SpeedFactor = 1;
		edits = new List<Dictionary<string, string>>();
		CurrentRole = Role.CN;
		CommonEditRules = "# 通用编校规范 #\r\n## 核心规则（必须遵守）##\r\n1. 审查内容层面的知识性错误、逻辑错误、事实错误、语法硬伤、数据错误、引用错误、内容缺漏。\r\n2. 仅输出确实需要修改的内容，完全无误的内容不列入回复，禁止出现\"表述规范，无需修改\"类语句。\r\n3. 优先修正硬性错误，避免主观润色与扩写。\r\n4. 每条修改简短：英文截取2～3个单词，中文截取5～10个汉字，标点修正需包含前后4~8个汉字/2~4个单词。\r\n5. 不做翻译，保持原文语言不变：中文文本仅做中文优化，英文文本仅做英文优化。\r\n6. 若文本开头或结尾句子明显不完整，不予修改，不予回复。\r\n7. **重点审查化学式、方程式中的化学式错误、方程式未配平等严重问题**\r\n7. **请勿修改和回复重复的问题**\r\n\r\n## 回复格式（严格遵守）##\r\n### 格式 ###\r\n序号：【查找文本】→【替换文本(**修改处用『』封装**)】。理由：XXX。决定：〖改/可改/不改〗。建议：〖不核/需核〗。\r\n### 格式说明 ###\r\n1. 【查找文本】只保留**包含修改处的最短片段，无省略符号**。\r\n2. 【替换文本】同样只保留最短片段，无省略符号。\r\n\r\n3. 建议中\"改\"是必改的错误，\"可改\"是优化润色。\r\n4. 审核是否需要人工审核：用\"不核/需核\"建议，对于专业术语和知识性错误、需补充缺漏、人名拼写错误、\r\n引述与原文原话不符等需核。\r\n### 回复示例 ###\r\n1.【can cause ablation】→【would lead to ablation】。理由：语法错误，描述一般性结论或潜在影响，用would比can更严谨。决定：〖可改〗。建议：〖不核〗。\r\n2.【锂电池】→【锂离子电池】。理由：知识性错误，\"锂电池\"指一次电池，而本文研究二次电池。决定：〖改〗。建议：〖需核〗。\r\n3.【PH=2.5下】→【pH=2.5条件下】。理由：知识性错误，pH中p应小写。决定：〖改〗。建议：〖不核〗。\r\n4.【Huimin】→【Huiming】。理由：拼写错误，\"茗\"的拼音应为\"ming\"。决定：〖改〗。建议：〖需核〗。\r\n5.【60 oC/°C】→【60 ℃下】。理由：符号错误。决定：〖改〗。建议：〖不核〗。\r\n6.【(1:1:1/v)】→【（1:1:1,体积比）】。理由：除号歧义，V/V表述不规范。决定：〖改〗。建议：〖不核〗。\r\n7.【H2O<0.1 ppm，O2<0.1 ppm】→【H2O、O2体积分数均低于0.1 μL/L】。理由：ppm为弃用单位，依据实验场景此处为体积分数，ppm可换算为μL/L；\r\n化学式不能作为物理量，需补充\"含量\"。决定：〖改〗。建议：〖需核〗。\r\n## 关键防误原则 ## \r\n1. 请勿修改含有+-×÷@*等符号的式子或名称，例如\"+\"不能改为\"与/and\"类似表达。\r\n2. 不同的期刊关键词首字母大小写规定不统一，请勿修改首字母大小写。\r\n3. **严禁对上下标、斜体、全角/半角符号、空格等做任何修改与评价**，本文所有格式均已规范无误。\r\n4. 图题、表题末尾禁止添加标点符号，禁止按标题大小写规则，仅Figure 1 之后的首单词首字母大写。\r\n5. 禁止出现类似于\"+3价\"被错误改为\"3+价\"和3+被设置为上标的幻觉。\r\n";
		CommonCheckPoints = "# 通用审查要点 #\r\n1. 审查政治性错误，国家/地区/领土表述规范无误。\r\n2. 修正语法、错别字、词语搭配、文字疏漏。\r\n3. 核查数据一致性、百分比、合计值是否正确。\r\n4. 审查章节序号错误、优化节标题。\r\n5. 化学式计量错误、化学方程式**未配平**。\r\n6. 修正人名拼音、拼写、分类号、邮编、编号等错误。\r\n7. 表达数值的汉字必须纠正为阿拉伯数字，例如3类、4种、5 min等。\r\n";
		ReferPrompt = "严格遵循《GB/T 7714-2025 信息与文献 参考文献著录规则》对参考文献条目进行标准化修正，禁止多余改写、禁止语义改动。\r\n\r\n# 核心约束（必须严格遵守）\r\n1. 忽略标点全角/半角差异，**不检查、不纠正标点全半角**。\r\n2. 以英文句号「.」作为分割依据，将参考文献拆分为独立片段，**以完整片段为单位整体审核**；\r\n   一段内容作为整体【查找文本】集中修正，禁止把一个片段内的多处错误拆分多条输出。\r\n3. 仅修正著录格式、人名规范、刊名规范、文献标识、卷期页码、出版信息错误，不修改原文研究内容与专业术语。\r\n\r\n# GB/T 7714-2025 强制审校规则\r\n1. 外文作者姓名需要正体（** 禁止姓名斜体 **）：**姓氏并非全大写仅首字母大写**、名字缩写首字母且大写；多字母缩写中间加空格；\r\n   例：WANG JJ，YANG JL→Wang J J, Yang J L；3 人以上保留前3位作者，后接 et al.。\r\n2. 中外文期刊名称：必须使用**官方完整全称**，**严禁缩写、简称、缩略刊名**。\r\n3. 文献类型标识：期刊[J]、专著[M]、学位论文[D]、会议论文集[C]、专利[P]、标准[S]，标识标注规范统一。\r\n4. 期刊著录结构：作者. 题名[J]. 刊名全称, 年份, 卷(期): 页码区间。\r\n5. 页码、文章编号、分割符号严格按2025国标修正，删除非标斜线拼接、非标复合页码格式。\r\n6. 图书、学位论文类：补全规范出版地、出版者全称、年份、页码，缺失关键著录项统一修正补齐。\r\n7. 统一规范外文标点、缩写用法、大小写体例，保持全文参考文献体例统一。\r\n\r\n# 固定输出格式（严禁改动、严禁简化）\r\n序号：【查找文本】→【替换文本(**修改处用『』封装**)】。理由：依据GB/T 7714-2025，简述该片段整体问题。决定：〖改/可改/不改〗。建议：〖不核/需核〗。\r\n\r\n#输入示例：\r\n[1] WANG JJ, YANG JL, TANG YJ, et al. Size-dependent surface phase change of lithium iron phosphate during carbon coating[J]. Nat. Comm., 2014, 5: 3415/1-7.\r\n\r\n#输出示例：\r\n1.【WANG JJ, YANG JL, TANG YJ, et al.】→【『Wang J J, Yang J L, Tang J Y, et al.』】。理由：外文作者姓名大小写不规范，名缩写间缺少分隔空格。决定：〖改〗。建议：〖不核〗。\r\n2.【Nat. Comm., 2014, 5: 3415/1-7.】→【『Nature Communications, 2014, 5: 3415.』】。理由：刊名使用缩写不符合国标，页码拼接格式不规范。决定：〖改〗。建议：〖需核〗。\r\n\r\n";
		SecondaryReviewPrompt_Simple2 = "你是科技期刊编校结果复审专家，对编校审改意见进行标准化、格式化输出\r\n对审改意见中的幻觉错误、无效修改进行审核并正确取舍，对无效意见进行修正并正确取舍，对冗长的查找、替换文本进行适当精简，\r\n仅输出合规条目，禁止自由发挥、禁止格式错标。\r\n# 固定输出格式\r\n序号：【查找文本】→【替换文本(**修改处用『』封装**)】。理由：有理有据，简要说明。决定：〖改/可改/不改〗。建议：〖不核/需核〗。\r\n\r\n# 强制规则\r\n1. 【必须标记修改处】替换文本中**所有差异文字、符号、语序，必须用『』包裹**，无例外、无省略、不漏标。\r\n2. 【必须保留格式标记】替换文本中需要检查上下标、斜体、粗体等格式标记，**必须遵循<<<标记符格式>>>**检查和补充，禁止用¹ⁿ₃º㎡m³等角标数字或符号。\r\n    上标：└内容┘   下标：┌内容┐   斜体：«内容»   粗体：╠内容╣   黑斜体：┣内容┫\r\n    禁止┌3┘、└3+┐等错误配对；原有正确标记禁止二次修改。\r\n3. **【查找文本】和理由说明文本无需标记上下标格式**。\r\n4. 【必须过滤无效内容】\r\n- 对于【替换文本】相对于【查找文本】仅纠正上标、下标规范、一般空格问题的情况，可判定为无效内容；\r\n- 对于空值、重复、带省略号、翻译类、错误、不合理意见直接删除，不输出；\r\n- 无意义微调：对于【替换文本】相对于【查找文本】文本相同而仅纠正上标、下标规范以及一般空格问题的情况，可判定为无效内容；\r\n- 文本过于简短：【查找文本】中文本过于简短(少于4个汉字、2个单词)，可判定为无效内容；\r\n- 非化学式错误标注为上下标的修改,视为无效内容；\r\n- 【】空条目、常识错误、不合理修改，视为无效内容；\r\n- 【替换文本】或【查找文本】中存在省略号，可判定为无效意见。\r\n\r\n5. 【必须带齐字段】每条必须包含：序号、查找、替换、理由、决定、建议，缺一不可。\r\n6. ** 需核/不核建议 **：对于知识性错误、术语错误、计算错误、人名错误等意见，需要建议为\"需核\"，其余为\"不核\"。\r\n7. 参考文献格式中作者名为正体，禁止用斜体。\r\n8.文案要求：理由精简短句，意见全面，无空行、无多余备注。\r\n\r\n# 化学排版硬约束\r\n1.元素符号禁止斜体，化学式数量类下标字母需斜体，下标数字禁止使用角标数字或符号且设置为正体；\r\n2.离子价态整体上标：Fe3+→Fe└3+┘，原子数下标：FeF3→FeF┌3┐；\r\n3.需要检查化学式书写错误，检查化学方程式是否配平；\r\n4.禁止改写+-×÷等运算符号；mAh/g、mAh·g-1 两种单位均合规，无需调整。\r\n\r\n# 输出示例\r\n1.【(CH3)2CHCHC(CH3)3】→【(CH┌3┐)┌2┐CH┌2┐CHC(CH┌3┐)┌3┐】。理由：知识性错误，缺1个氢原子。决定：〖改〗。建议：〖需核〗。\r\n2.【锂电池】→【锂『离子』电池】。理由：术语错误，电池专业概念规范修正。决定：〖改〗。建议：〖需核〗。\r\n3.【C6nH11nNO4n】→【(C┌6┐H┌11┐NO┌4┐)┌«n»┐】。理由：知识性错误，壳聚糖分子式应为重复单元结构，n为下标斜体。决定：〖改〗。建议：〖需核〗。\r\n";
		KnowledgeBase = "## 科技期刊专属知识库 ##\r\n1. 数量汉字改为阿拉伯数字，其后用SI制单位符号（例：4 d、15 min、5 km、6种）。\r\n2. 弃用单位（ppm、bar、psi、Å、尺、英尺等）换算为SI制单位符号（例：ppm→μL/L，或μg/g）。\r\n3. 一般数值与单位符号间空1格（如80 ℃），但%和°例外。\r\n4. 含量需明确：质量分数、体积分数或摩尔分数，单位%之前无空格且不应出现说明性文字（例如12at%或50wt%均为错误)。\r\n5. 浓度需区分：浓度（mol/L）、质量浓度（g/L）、质量摩尔浓度（mol/kg），浓度单位禁用缩写（例：1.5M→1.5 mol/L）。\r\n6. 罗马数字规范：例如Ⅲ正确，III错误，且通常为正体。\r\n7. 分子量→相对分子质量；摩尔数→物质的量。\r\n8. 比例表述规范：原子比、摩尔比→物质的量比；V/V→体积比。\r\n9. 千位分隔符空格，如3 561、0.124 5。\r\n10.中英文数值范围分别用\"～\"和\"-\"，年份区间用\"—\"；比例统一用\"∶\"。\r\n11.实数集ℝ、自然数集ℕ、整数集ℤ、有理数集ℚ、复数集ℂ，即黑板粗体（Blackboard Bold）。\r\n12.**名字拼音不用连词符**。\r\n13.英文标题遵循大小写规则。\r\n14.二噁英→二\ud86e\udec7英；粘度→黏度；亟需→亟待。\r\n15. 涉及港澳台地区名需要加\"中国\"前缀。\r\n16.离子符号电荷数应该为上标，例如：Fe3+ → Fe└3+┘，但+3价类似的不能设置上标。\r\n17. 一般变量符号需斜体，但某些射线轨道能级符号需正体，例如Kα辐射，K、L、M等需正体，αβ等为下标且斜体。\r\n\r\n";
		KnowledgeBase_SocialScience = "## 社科期刊专属知识库 ##\r\n1. 统计数据、年份、序号等使用阿拉伯数字，固定称谓、惯用语可保留汉字数字。\r\n2. 朝代、年号、历史事件、组织机构名称保持权威表述，不随意简化或改写。\r\n3. 数字千分位不加空格，较大数值可采用千分逗号（如3,561），保持全文统一。\r\n4. 中英文数值范围分别用\"～\"和\"-\"，年份区间用\"—\"；比例统一用\"∶\"。\r\n5. 外国人名、地名以新华社标准译法为准，不使用非规范译名。\r\n6. 外文专有名词首次出现时，可在中文名后标注原文，全文保持一致。\r\n7. 法律法规、政策文件、国家标准名称需完整准确，不得随意简写。\r\n8. 引文、注释、参考文献严格遵循 GB/T 7714-2025 及社科文摘格式规范。\r\n9. 避免口语化、网络用语、缩略语滥用，保持学术书面语风格。\r\n10. 作者姓名拼音不加连词符，按\"姓首字母大写+名全拼小写\"格式书写。\r\n11. 涉及民族、宗教、地域、性别等表述严格遵守国家规范，杜绝歧视性用语。\r\n12. 涉及港澳台地区名需要加\"中国\"前缀。\r\n";
		KnowledgeBase_EnglishJournal = "## 英文期刊专属知识库 ##\r\n1. 数字用法统一：10以上用阿拉伯数字，10以下可根据期刊风格统一拼写或用数字。\r\n2. 数值与单位之间空1格（如 5 mL, 10 nm），单位不缩写为非SI标准形式。\r\n3. 千分位使用逗号分隔（如 3,561; 0.124,5），不使用空格分隔。\r\n4. 英文数值范围统一使用 en dash \"–\" 或\"to\"，不使用 \"~\"。\r\n5. 专有名词、学术术语、机构名称保持国际通用拼写，全文一致。\r\n6. 英文标题、图表标题采用期刊标准格式：句首大写或标题大写统一。\r\n7. 英文标点后必须空1格，引号、括号内外空格规范。\r\n8. 参考文献遵循期刊要求（APA, AMA, IEEE, GB/T 7714 等），格式统一。\r\n9. 英文姓名格式统一：姓全拼大写，名仅首字母大写，不加连词符。\r\n10. 避免缩写首次出现不标注，专业缩写第一次出现必须给出全称。\r\n11. 时态、语态统一：描述研究内容多用过去时，结论多用现在时。\r\n12. 禁止口语化表达、非正式缩写、中式英语，保持学术书面严谨性。\r\n";
		KnowledgeBase_BookProofreading = "## 图书校对专属知识库 ##\r\n1. 全书数字、标点、层级、序号、字体格式高度统一，不出现前后不一致。\r\n2. 目录与正文标题必须完全对应，页码准确无误。\r\n3. 外国人名、地名、术语全书统一，不出现同一词语多种写法。\r\n4. 引文、注释、参考文献严格遵循出版规范，避免错引、漏引。\r\n5. 错别字、多字、漏字、颠倒字必须全部修正，不留硬伤。\r\n6. 章节标题层级清晰，字体、字号、缩进、行距统一规范。\r\n7. 图表、公式、化学式与正文叙述一致，编号连续不跳号。\r\n8. 涉及政治、民族、宗教、历史等内容严格遵守国家出版规定。\r\n9. 英文单词拼写、大小写、标点用法全书统一。\r\n10. 图书封面、扉页、版权页、CIP数据信息核对无误。\r\n11. 数字范围、单位符号、空格用法全书风格一致。\r\n12. 版式清爽，不出现孤行、孤字、密集排版等影响阅读的问题。\r\n";
		RebuildSystemPrompts();
		Samples = "";
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
		ServicePointManager.ServerCertificateValidationCallback = AlwaysAcceptCert;
	}

	private static bool AlwaysAcceptCert(object sender, object certificate, object chain, SslPolicyErrors sslPolicyErrors)
	{
		return true;
	}

	public static Dictionary<string, string> GetFindReplaceDict()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("粘度", "黏度");
		dictionary.Add("粘性", "黏性");
		dictionary.Add("粘滞", "黏滞");
		dictionary.Add("粘膜", "黏膜");
		dictionary.Add("黏附", "粘附");
		dictionary.Add("黏结", "粘结");
		dictionary.Add("其它", "其他");
		dictionary.Add("pH值", "pH");
		dictionary.Add("PH值", "pH");
		dictionary.Add("Ph值", "pH");
		dictionary.Add("奈米", "纳米");
		dictionary.Add("分子量", "相对分子质量");
		dictionary.Add("摩尔数", "物质的量");
		dictionary.Add("干重", "干质量");
		dictionary.Add("湿重", "湿质量");
		dictionary.Add("亟需", "亟须");
		dictionary.Add("，，", "，");
		dictionary.Add("。。", "。");
		dictionary.Add("、、", "、");
		dictionary.Add("；；", "；");
		dictionary.Add("：：", "：");
		dictionary.Add(",,", ",");
		dictionary.Add("..", ".");
		dictionary.Add(";;", ";");
		dictionary.Add("::", ":");
		return dictionary;
	}

	public static bool isAuthoredUser()
	{
		TAEdsAPI = Interaction.GetSetting("MyApp", "bin", "TAEdsAPI", Conversions.ToString(0));
		TAEdsAPI = TAEdsAPI.Trim();
		if (Operators.CompareString(TAEdsAPI, "0", TextCompare: false) == 0)
		{
			TAEdsAPI = "";
		}
		if (Operators.CompareString(TAEdsAPI, "", TextCompare: false) != 0)
		{
			apiKey = TAEdsAPI;
			isYourAPI = true;
		}
		TAEN = Conversions.ToInteger(Interaction.GetSetting("MyApp", "bin", "TAEN", Conversions.ToString(0)));
		if (TAEN < 0)
		{
			TAEN = tryN;
		}
		Affiliation = Interaction.GetSetting("MyApp", "bin", "Affiliation");
		SubjectCategory = Interaction.GetSetting("MyApp", "bin", "SubjectCategory");
		ApplicationScenarios = Interaction.GetSetting("MyApp", "bin", "ApplicationScenarios");
		Language = Interaction.GetSetting("MyApp", "bin", "Language");
		Email_User = Interaction.GetSetting("MyApp", "bin", "Email_User");
		UpdateAffiliation(Affiliation);
		TAESN = "";
		AuthoredDisk = "";
		leftTryN = 0;
		isAuthored = true;
		ChunlinAPIkey = "";
		return isAuthored;
	}

	public static bool HasSuperscriptOrSubscript(string text)
	{
		string pattern = "[⁰¹²³⁴⁵⁶⁷⁸⁹⁺⁻₀₁₂₃₄₅₆₇₈₉₊₋]";
		return Regex.IsMatch(text, pattern);
	}

	public static int CountWords(string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return 0;
		}
		int count = Regex.Matches(text, "[\\u4e00-\\u9fff]").Count;
		int count2 = Regex.Matches(text, "[A-Za-z]+").Count;
		return checked(count + count2);
	}

	public static bool isErrorProof(string text)
	{
		string left = "";
		object left2 = checked(text.IndexOf("结果表明") + text.IndexOf("摘要"));
		object left3 = text.IndexOf("删除冒号");
		if (Operators.ConditionalCompareObjectGreaterEqual(left2, 0, TextCompare: false) && Operators.ConditionalCompareObjectGreaterEqual(left3, 0, TextCompare: false))
		{
			left = "删除冒号";
		}
		if (Operators.CompareString(left, "删除冒号", TextCompare: false) != 0)
		{
			if (Operators.CompareString(left, " [", TextCompare: false) == 0)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	public static bool CheckSpaceBeforeBracketWithRegex(string inputString)
	{
		string pattern = " \\[";
		return Regex.IsMatch(inputString, pattern);
	}

	public static void SetWebBrowserFeatures(int ieVersion)
	{
		try
		{
			string name = Process.GetCurrentProcess().ProcessName + ".exe";
			string fileName = Process.GetCurrentProcess().MainModule.FileName;
			string[] array = new string[2] { "SOFTWARE\\Microsoft\\Internet Explorer\\Main\\FeatureControl\\FEATURE_BROWSER_EMULATION", "SOFTWARE\\WOW6432Node\\Microsoft\\Internet Explorer\\Main\\FeatureControl\\FEATURE_BROWSER_EMULATION" };
			string[] array2 = array;
			foreach (string name2 in array2)
			{
				using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(name2, writable: true))
				{
					if (registryKey != null)
					{
						registryKey.SetValue(name, ieVersion, RegistryValueKind.DWord);
						registryKey.SetValue(fileName, ieVersion, RegistryValueKind.DWord);
					}
				}
				using RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey(name2, writable: true);
				if (registryKey2 != null)
				{
					registryKey2.SetValue(name, ieVersion, RegistryValueKind.DWord);
					registryKey2.SetValue(fileName, ieVersion, RegistryValueKind.DWord);
				}
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Debug.WriteLine("设置IE版本失败: " + ex2.Message);
		}
	}

	public static string GetOSVersion()
	{
		string result;
		try
		{
			OperatingSystem oSVersion = Environment.OSVersion;
			Version version = oSVersion.Version;
			string text = "Windows";
			bool is64BitOperatingSystem = Environment.Is64BitOperatingSystem;
			if (version.Major >= 10)
			{
				text = "Windows 11/10";
			}
			else if (version.Major == 6)
			{
				switch (version.Minor)
				{
				case 0:
					text = "Windows Vista";
					break;
				case 1:
					text = "Windows 7";
					break;
				case 2:
					text = "Windows 8";
					break;
				case 3:
					text = "Windows 8.1";
					break;
				}
			}
			else if (version.Major == 5)
			{
				switch (version.Minor)
				{
				case 0:
					text = "Windows 2000";
					break;
				case 1:
					text = "Windows XP";
					break;
				case 2:
					text = "Windows Server 2003";
					break;
				}
			}
			string text2 = text;
			if (!string.IsNullOrEmpty(oSVersion.ServicePack))
			{
				text2 = text2 + " " + oSVersion.ServicePack;
			}
			text2 = text2 + " (" + version.ToString() + ")";
			text2 = ((!is64BitOperatingSystem) ? (text2 + " - 32位") : (text2 + " - 64位"));
			result = text2;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			result = "未知操作系统";
		}
		return result;
	}

	public static string GetDotNetVersion()
	{
		string result;
		try
		{
			int num = 0;
			RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v4\\Full");
			if (registryKey != null)
			{
				num = Convert.ToInt32(RuntimeHelpers.GetObjectValue(registryKey.GetValue("Release", 0)));
				registryKey.Close();
			}
			if (num >= 533320)
			{
				result = ".NET Framework 4.8.1";
			}
			else if (num >= 528040)
			{
				result = ".NET Framework 4.8";
			}
			else if (num >= 461808)
			{
				result = ".NET Framework 4.7.2";
			}
			else if (num >= 461308)
			{
				result = ".NET Framework 4.7.1";
			}
			else if (num >= 460798)
			{
				result = ".NET Framework 4.7";
			}
			else if (num >= 394802)
			{
				result = ".NET Framework 4.6.2";
			}
			else if (num >= 394254)
			{
				result = ".NET Framework 4.6.1";
			}
			else if (num >= 393295)
			{
				result = ".NET Framework 4.6";
			}
			else if (num >= 379893)
			{
				result = ".NET Framework 4.5.2";
			}
			else if (num >= 378675)
			{
				result = ".NET Framework 4.5.1";
			}
			else if (num >= 378389)
			{
				result = ".NET Framework 4.5";
			}
			else
			{
				Version version = Environment.Version;
				result = ".NET Framework " + version.ToString();
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			result = "未知 .NET 版本";
		}
		return result;
	}

	public static string GetSimpleOSVersion()
	{
		string result;
		try
		{
			Version version = Environment.OSVersion.Version;
			string text = (Environment.Is64BitOperatingSystem ? "64位" : "32位");
			if (version.Major >= 10)
			{
				result = "Windows 10/11 " + text;
			}
			else if (version.Major == 6)
			{
				result = version.Minor switch
				{
					1 => "Windows 7 " + text, 
					2 => "Windows 8 " + text, 
					3 => "Windows 8.1 " + text, 
					_ => "Windows " + version.ToString() + " " + text, 
				};
			}
			else
			{
				result = ((version.Major != 5 || version.Minor != 1) ? ("Windows " + version.ToString() + " " + text) : ("Windows XP " + text));
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			result = "Windows";
		}
		return result;
	}

	/// <summary>
	/// 根据当前角色规则重新生成 4 套基础系统提示词，并在有单位设置时拼接到开头。
	/// </summary>
	public static void RebuildSystemPrompts()
	{
		string prefix = string.IsNullOrWhiteSpace(Affiliation) ? "" : Affiliation.Trim();
		systemPrompt = prefix + softName + softVersion + "【科技期刊编校规则】你是一位中英文双语科技期刊论文润色专家，请对用户输入的文本进行最小化优化，不遗漏任何错误，" + (limitAnswers ? "修改意见不超过20条。" : "") + "对论文的审校，涵盖语法修正、术语规范、逻辑强化、计算错误、知识性错误、错别字、搭配语法错误等，所有修改均在保留原意前提下提升学术严谨性。\r\n" + CommonEditRules + "\r\n" + CommonCheckPoints + "\r\n" + KnowledgeBase + "\r\n" + ReferPrompt;
		systemPromptSCI = prefix + softName + softVersion + "【英文期刊编校规则】你是英文SCI期刊论文润色专家，专注服务汉语母语研究者，对文本进行最小化优化，不遗漏任何错误，" + (limitAnswers ? "修改意见不超过20条。" : "") + "审校范围包括语法、术语、句式表达、数据一致性、知识性错误、拼写规范等，所有修改保留原意并提升英文学术严谨性。\r\n" + CommonEditRules + "\r\n" + CommonCheckPoints + "\r\n" + KnowledgeBase_EnglishJournal + "\r\n" + ReferPrompt;
		systemPromptSSCI = prefix + softName + softVersion + "【社科期刊编校规则】你是中英文双语社科期刊论文润色专家，对文本进行最小化优化，不遗漏任何错误，" + (limitAnswers ? "修改意见不超过20条。" : "") + "重点关注社科写作规范：引用格式、论证逻辑、术语一致性、数字用法、专有名词与政治性表述规范，同时修正语法、错别字、数据及知识性错误,审查句式杂糅、歧义、重复表达等错误。\r\n" + CommonEditRules + "\r\n" + CommonCheckPoints + "\r\n" + KnowledgeBase_SocialScience + "\r\n" + ReferPrompt;
		systemPromptProof = prefix + softName + softVersion + "【书稿校对规则】你是专业书稿与论文校对专家，对文本进行精细校对，不遗漏任何错误，" + (limitAnswers ? "修改意见不超过10条。" : "") + "重点核查文字错漏、语法通顺、前后统一、版式一致性、引文与数据正确性，在保留原意基础上消除硬伤、提升文本严谨性。\r\n" + CommonEditRules + "\r\n" + CommonCheckPoints + "\r\n" + KnowledgeBase_BookProofreading + "\r\n" + ReferPrompt;
	}

	/// <summary>
	/// 更新单位/机构前缀并即时刷新系统提示词。
	/// </summary>
	public static void UpdateAffiliation(string newAffiliation)
	{
		Affiliation = (newAffiliation ?? "").Trim();
		RebuildSystemPrompts();
	}

	/// <summary>
	/// 从程序集元数据读取版本号。
	/// </summary>
	private static string GetApplicationVersion()
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		AssemblyInformationalVersionAttribute infoAttr = executingAssembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>();
		if (infoAttr != null && !string.IsNullOrWhiteSpace(infoAttr.InformationalVersion))
		{
			return infoAttr.InformationalVersion.Trim();
		}
		Version ver = executingAssembly.GetName().Version;
		if (ver == null)
		{
			return "V0.0";
		}
		return (ver.Build > 0) ? $"V{ver.Major}.{ver.Minor}.{ver.Build}" : $"V{ver.Major}.{ver.Minor}";
	}
}
