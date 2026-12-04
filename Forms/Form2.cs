#define DEBUG
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using ChunlinAIEditV170.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ChunlinAIEditV170;

[DesignerGenerated]
public partial class Form2 : Form
{

	private string EmailContent1;


	private int Price;

	private int MonthN;

	private const int HWND_TOPMOST = -1;

	private const int SWP_NOMOVE = 2;

	private const int SWP_NOSIZE = 1;

	private const int SWP_NOACTIVATE = 16;


	public Form2()
	{
		Load += Form2_Load;
		EmailContent1 = "";
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);

	private void Form2_Load(object sender, EventArgs e)
	{
		Timer1.Enabled = false;
		if (!SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 19))
		{
			MessageBox.Show("无法设置窗口为置顶。");
		}
		Text += GlobalVariables.softID;
		GroupBox2.Text = GlobalVariables.softID;
		initForm();
		GlobalVariables.TAEdsAPI = Interaction.GetSetting("MyApp", "bin", "TAEdsAPI", Conversions.ToString(0));
		txtDeepSeekAPI.Text = GlobalVariables.TAEdsAPI;
		GlobalVariables.TAESN = Interaction.GetSetting("MyApp", "bin", "TAESN", Conversions.ToString(0));
		txtSN.Text = GlobalVariables.TAESN;
		txtEmail.Text = GlobalVariables.Email_User;
		txtAffiliation.Text = GlobalVariables.Affiliation;
		switch (GlobalVariables.SubjectCategory)
		{
		case "自然科学":
			chkSCI.Checked = true;
			break;
		case "自科":
			chkSCI.Checked = true;
			break;
		case "社会科学":
			chkSSCI.Checked = true;
			break;
		case "社科":
			chkSSCI.Checked = true;
			break;
		case "文理混合":
			chkMix.Checked = true;
			break;
		case "工程技术":
			chkEngneer.Checked = true;
			break;
		case "工程":
			chkEngneer.Checked = true;
			break;
		case "农业科学":
			chkAgriculture.Checked = true;
			break;
		case "农业":
			chkAgriculture.Checked = true;
			break;
		case "医药卫生":
			chkMedi.Checked = true;
			break;
		case "医学健康":
			chkMedi.Checked = true;
			break;
		default:
			chkSCI.Checked = true;
			break;
		}
		switch (GlobalVariables.Language)
		{
		case "中文":
			chkCN.Checked = true;
			break;
		case "英文":
			chkEN.Checked = true;
			break;
		case "中英文":
			chkCNEN.Checked = true;
			break;
		default:
			chkCN.Checked = true;
			break;
		}
		switch (GlobalVariables.ApplicationScenarios)
		{
		case "期刊编校":
			chkJournalEditor.Checked = true;
			break;
		case "图书编校":
			chkBookEditor.Checked = true;
			break;
		case "科研写作":
			chkWritor.Checked = true;
			break;
		default:
			chkJournalEditor.Checked = true;
			break;
		}
		txtEmail.Visible = false;
		Label6.Visible = false;
		txtAffiliation.Visible = false;
		Label14.Visible = false;
		btnRegister.Visible = false;
		Price = GlobalVariables.softPrice;
		if (GlobalVariables.isYourAPI)
		{
			lblSN.Text = "已配置私有 DeepSeek API 密钥。";
		}
		else
		{
			lblSN.Text = "公用 API 剩余次数： " + Conversions.ToString(Math.Max(0, checked(GlobalVariables.apiN - GlobalVariables.TAEN)));
		}
		try
		{
			string timestampLast4Digits = CommonFunctions.GetTimestampLast4Digits();
			Console.WriteLine("时间戳后4位数字：" + timestampLast4Digits);
			lblTimeCode.Text = timestampLast4Digits;
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Console.WriteLine("获取时间戳后4位数字时出错：" + ex2.Message);
		}
		RbtnMonthly.Text = "1月";
		RbtnYearly.Text = "1年";
		ref string emailContent = ref EmailContent1;
		emailContent = emailContent + "发邮件：" + GlobalVariables.Email_dev + "\r\n";
		ref string emailContent2 = ref EmailContent1;
		ref string emailContent3 = ref EmailContent1;
		emailContent3 = emailContent3 + GlobalVariables.thisDisk + "|<Price>|<Month>|0|A\r\n";
		rtbEmailContent.Text = EmailContent1;
		txtDeepSeekAPI.UseSystemPasswordChar = true;
		txtSN.UseSystemPasswordChar = true;
		txtTanAPIkey.Text = GlobalVariables.ChunlinAPIkey;
		txtTanAPIkey.UseSystemPasswordChar = true;
		switch (GlobalVariables.ApplicationScenarios)
		{
		case "期刊编校":
			chkJournalEditor.Checked = true;
			break;
		case "图书编校":
			chkBookEditor.Checked = true;
			break;
		case "学术润色":
			chkWritor.Checked = true;
			break;
		}
		updateContent();
		txtSceneText.Text = Conversions.ToString(UpdateSceneText());

		// 隐藏序列号与申请相关板块，精简为 AI 接口 + 单位设置单列界面
		Panel3.Visible = false;
		Panel4.Visible = false;
		GroupBox2.Visible = false;
		GroupBox3.Visible = false;
		Panel5.Visible = false;
		ClientSize = new Size(408, 442);
		initForm();
		SetupAffiliationSection();
	}

	/// <summary>
	/// 在设置窗口下方创建“单位/机构设置”区域，并说明其对系统提示词的作用。
	/// </summary>
	private void SetupAffiliationSection()
	{
		GroupBox gboxAffiliation = new GroupBox
		{
			Text = "单位 / 机构设置（拼接到系统提示词开头）",
			Location = new Point(14, 286),
			Size = new Size(384, 142)
		};

		Label lblDesc = new Label
		{
			Text = "说明：填写所属单位、期刊社或领域（如“《XXX学报》编辑部，”），将自动拼接到所有 AI 编校系统提示词的最前面，用于引导模型贴合您的出版口径。留空则仅使用默认编校规则。",
			Location = new Point(10, 22),
			Size = new Size(364, 52),
			ForeColor = Color.DimGray
		};

		TextBox txtUnitInput = new TextBox
		{
			Text = GlobalVariables.Affiliation ?? "",
			Location = new Point(10, 82),
			Size = new Size(288, 23)
		};

		Button btnSaveUnit = new Button
		{
			Text = "保存单位",
			Location = new Point(304, 80),
			Size = new Size(70, 26),
			Cursor = Cursors.Hand
		};
		btnSaveUnit.Click += (_, _) =>
		{
			string unitText = txtUnitInput.Text.Trim();
			Interaction.SaveSetting("MyApp", "bin", "Affiliation", unitText);
			GlobalVariables.UpdateAffiliation(unitText);
			Interaction.MsgBox(string.IsNullOrEmpty(unitText) ? "已清空单位前缀，恢复默认系统提示词。" : "单位设置已保存并立即生效。");
		};

		gboxAffiliation.Controls.Add(lblDesc);
		gboxAffiliation.Controls.Add(txtUnitInput);
		gboxAffiliation.Controls.Add(btnSaveUnit);
		Controls.Add(gboxAffiliation);
		gboxAffiliation.BringToFront();
	}

	private void UpdateSceneTextAndDisplay()
	{
		txtSceneText.Text = Conversions.ToString(UpdateSceneText());
	}

	private void ApplyRoundedCorners(Form form, int radius)
	{
		checked
		{
			using GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(0, 0, radius, radius, 180f, 90f);
			graphicsPath.AddArc(form.Width - radius - 1, 0, radius, radius, 270f, 90f);
			graphicsPath.AddArc(form.Width - radius - 1, form.Height - radius - 1, radius, radius, 0f, 90f);
			graphicsPath.AddArc(0, form.Height - radius - 1, radius, radius, 90f, 90f);
			graphicsPath.CloseFigure();
			form.Region = new Region(graphicsPath);
		}
	}

	private void initForm()
	{
		Left = checked(MyProject.Forms.ChunlinAIEditor.Left - Width + 2);
		BringToFront();
	}

	private void lblClose_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void lblClose_MouseHover(object sender, EventArgs e)
	{
		lblClose.ForeColor = Color.Red;
		lblClose.BorderStyle = BorderStyle.FixedSingle;
		lblClose.Cursor = Cursors.Hand;
	}

	private void lblClose_MouseLeave(object sender, EventArgs e)
	{
		lblClose.ForeColor = Color.Black;
		lblClose.BorderStyle = BorderStyle.None;
	}

	private void CBoxDeepSeekAPI_CheckedChanged(object sender, EventArgs e)
	{
		txtDeepSeekAPI.Enabled = !txtDeepSeekAPI.Enabled;
		btnDeepSeek.Enabled = !btnDeepSeek.Enabled;
		if (CBoxDeepSeekAPI.Checked)
		{
			txtDeepSeekAPI.UseSystemPasswordChar = false;
			txtDeepSeekAPI.ForeColor = Color.Gray;
		}
		else
		{
			txtDeepSeekAPI.UseSystemPasswordChar = true;
			txtDeepSeekAPI.ForeColor = Color.White;
		}
	}

	private void CBoxTanAIapi_CheckedChanged(object sender, EventArgs e)
	{
		if (CBoxTanAIapi.Checked)
		{
			txtTanAPIkey.UseSystemPasswordChar = false;
			txtTanAPIkey.Enabled = true;
			btnTanAI.Enabled = true;
		}
		else
		{
			txtTanAPIkey.UseSystemPasswordChar = true;
			txtTanAPIkey.Enabled = false;
			btnTanAI.Enabled = false;
		}
	}

	private void btnDeepSeek_Click(object sender, EventArgs e)
	{
		string newKey = txtDeepSeekAPI.Text.Trim();
		Interaction.SaveSetting("MyApp", "bin", "TAEdsAPI", newKey);
		GlobalVariables.TAEdsAPI = newKey;
		if (!string.IsNullOrEmpty(newKey) && newKey != "0")
		{
			GlobalVariables.apiKey = newKey;
			GlobalVariables.isYourAPI = true;
		}
		else
		{
			GlobalVariables.isYourAPI = false;
		}
		Interaction.MsgBox("API已更新，可立即使用（或重启程序生效）。");
	}

	private void SetToolTip(string tipStr, Control control)
	{
		ToolTip1.SetToolTip(control, tipStr);
	}

	private void GBox2_Enter(object sender, EventArgs e)
	{
	}

	private void GBox2_MouseHover(object sender, EventArgs e)
	{
		SetToolTip("暂无开通此功能", GBox2);
	}

	private void lblAuthored_Click(object sender, EventArgs e)
	{
	}

	private void CBoxSN_CheckedChanged(object sender, EventArgs e)
	{
		txtSN.Enabled = !txtSN.Enabled;
		btnSN.Enabled = !btnSN.Enabled;
		if (CBoxSN.Checked)
		{
			txtSN.UseSystemPasswordChar = false;
		}
		else
		{
			txtSN.UseSystemPasswordChar = true;
		}
	}

	private void btnSN_Click(object sender, EventArgs e)
	{
		Interaction.MsgBox("当前版本已免除序列号授权验证，无需输入序列号。");
	}

	private void btnCopy_Click(object sender, EventArgs e)
	{
		Interaction.SaveSetting("MyApp", "bin", "Email_User", txtEmail.Text.Trim());
		Interaction.SaveSetting("MyApp", "bin", "Affiliation", txtAffiliation.Text.Trim());
		Interaction.SaveSetting("MyApp", "bin", "SubjectCategory", GlobalVariables.SubjectCategory);
		updateContent();
		if (string.IsNullOrEmpty(rtbEmailContent.Text))
		{
			MessageBox.Show("没有内容可以复制。");
			return;
		}
		Clipboard.SetText(rtbEmailContent.Text);
		MessageBox.Show("内容已复制到剪贴板。请前往自己的邮箱，新建发送邮件。Ctrl+V粘贴内容到邮件正文，复制正文中的【邮件主题】后的信息（不可修改，否则生成的序列号无效），粘贴到邮件主题中，复制【发邮件：】后的邮箱(谭编邮箱)到收件人地址中，点击发送邮件，可立即收到自动回复邮件，邮件中包含具体的支付信息。");
	}

	private object UpdateSceneText()
	{
		return GlobalVariables.Language + "、" + GlobalVariables.SubjectCategory + "、" + GlobalVariables.ApplicationScenarios;
	}

	private bool IsValidEmail(string email)
	{
		bool result;
		try
		{
			MailAddress mailAddress = new MailAddress(email);
			result = Operators.CompareString(mailAddress.Address, email, TextCompare: false) == 0;
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	private void txtEmail_TextChanged(object sender, EventArgs e)
	{
		if (CommonFunctions.IsValidEmail(txtEmail.Text.Trim()))
		{
			txtEmail.ForeColor = Color.Green;
			btnCopy.Enabled = true;
		}
		else
		{
			txtEmail.ForeColor = Color.Red;
		}
		if (Operators.CompareString(txtEmail.Text, "", TextCompare: false) != 0)
		{
			Interaction.SaveSetting("MyApp", "bin", "Email_User", txtEmail.Text.Trim());
			GlobalVariables.Email_User = txtEmail.Text.Trim();
		}
		updateContent();
	}

	private void RbtnMonthly_CheckedChanged(object sender, EventArgs e)
	{
		Price = GlobalVariables.softMonthPrice;
		MonthN = 1;
		updateContent();
	}

	private void RbtnYearly_CheckedChanged(object sender, EventArgs e)
	{
		Price = GlobalVariables.softPrice;
		MonthN = 12;
		updateContent();
	}

	private void updateContent()
	{
		DateTime dateTime = DateTime.Now;
		switch (MonthN)
		{
		case 1:
			dateTime = DateTime.Now.AddMonths(1);
			break;
		case 2:
			dateTime = DateTime.Now.AddMonths(2);
			break;
		case 3:
			dateTime = DateTime.Now.AddMonths(3);
			break;
		case 4:
			dateTime = DateTime.Now.AddMonths(4);
			break;
		case 5:
			dateTime = DateTime.Now.AddMonths(5);
			break;
		case 6:
			dateTime = DateTime.Now.AddMonths(6);
			break;
		case 7:
			dateTime = DateTime.Now.AddMonths(7);
			break;
		case 8:
			dateTime = DateTime.Now.AddMonths(8);
			break;
		case 9:
			dateTime = DateTime.Now.AddMonths(9);
			break;
		case 10:
			dateTime = DateTime.Now.AddMonths(10);
			break;
		case 11:
			dateTime = DateTime.Now.AddMonths(11);
			break;
		case 12:
			dateTime = DateTime.Now.AddMonths(12);
			break;
		}
		string newValue = dateTime.ToString("yyyy-MM-dd");
		rtbEmailContent.Text = EmailContent1.Replace("<Price>", Conversions.ToString(Price)).Replace("<Email_User>", txtEmail.Text).Replace("<Price>", Conversions.ToString(Price))
			.Replace("<Month>", newValue)
			.Replace("<Direction>", Conversions.ToString(direction()))
			.Replace("<Affiliation>", GlobalVariables.Affiliation);
	}

	private void rtbEmailContent_Click(object sender, EventArgs e)
	{
		updateContent();
	}

	private void rtbEmailContent_MouseMove(object sender, MouseEventArgs e)
	{
		updateContent();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		MySettingsProperty.Settings["Samples"] = rtbSamples.Text;
		MySettingsProperty.Settings.Save();
	}

	private object direction()
	{
		return GlobalVariables.Language + "、" + GlobalVariables.SubjectCategory + "、" + GlobalVariables.ApplicationScenarios;
	}

	private void txtAffiliation_TextChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(txtAffiliation.Text, "", TextCompare: false) != 0)
		{
			Interaction.SaveSetting("MyApp", "bin", "Affiliation", txtAffiliation.Text.Trim());
			GlobalVariables.Affiliation = txtAffiliation.Text.Trim();
		}
		updateContent();
	}

	private void chkMedi_CheckedChanged(object sender, EventArgs e)
	{
		if (chkMedi.Checked)
		{
			chkSCI.Checked = false;
			chkSSCI.Checked = false;
			chkMix.Checked = false;
			chkEngneer.Checked = false;
			chkAgriculture.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "SubjectCategory", "医药");
			GlobalVariables.SubjectCategory = "医药";
			updateContent();
		}
	}

	private void chkCN_CheckedChanged(object sender, EventArgs e)
	{
		if (chkCN.Checked)
		{
			chkEN.Checked = false;
			chkCNEN.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "Language", "中文");
			GlobalVariables.Language = "中文";
			updateContent();
		}
	}

	private void chkJournalEditor_CheckedChanged(object sender, EventArgs e)
	{
		if (chkJournalEditor.Checked)
		{
			chkBookEditor.Checked = false;
			chkWritor.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "ApplicationScenarios", chkJournalEditor.Text.Trim());
			GlobalVariables.ApplicationScenarios = chkJournalEditor.Text.Trim();
			updateContent();
		}
	}

	private void chkBookEditor_CheckedChanged(object sender, EventArgs e)
	{
		if (chkBookEditor.Checked)
		{
			chkJournalEditor.Checked = false;
			chkWritor.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "ApplicationScenarios", chkBookEditor.Text.Trim());
			GlobalVariables.ApplicationScenarios = chkBookEditor.Text.Trim();
			updateContent();
		}
	}

	private void chkWritor_CheckedChanged(object sender, EventArgs e)
	{
		if (chkWritor.Checked)
		{
			chkJournalEditor.Checked = false;
			chkBookEditor.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "ApplicationScenarios", chkWritor.Text.Trim());
			GlobalVariables.ApplicationScenarios = chkWritor.Text.Trim();
			updateContent();
		}
	}

	private void chkEN_CheckedChanged(object sender, EventArgs e)
	{
		if (chkEN.Checked)
		{
			chkCN.Checked = false;
			chkCNEN.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "Language", "英文");
			GlobalVariables.Language = "英文";
			updateContent();
		}
	}

	private void chkCNEN_CheckedChanged(object sender, EventArgs e)
	{
		if (chkCNEN.Checked)
		{
			chkCN.Checked = false;
			chkEN.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "Language", "中英文");
			GlobalVariables.Language = "中英文";
			updateContent();
		}
	}

	private void chkSCI_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSCI.Checked)
		{
			chkSSCI.Checked = false;
			chkMix.Checked = false;
			chkEngneer.Checked = false;
			chkAgriculture.Checked = false;
			chkMedi.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "SubjectCategory", "自科");
			GlobalVariables.SubjectCategory = "自科";
			updateContent();
		}
	}

	private void chkSSCI_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSSCI.Checked)
		{
			chkSCI.Checked = false;
			chkMix.Checked = false;
			chkEngneer.Checked = false;
			chkAgriculture.Checked = false;
			chkMedi.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "SubjectCategory", "社科");
			GlobalVariables.SubjectCategory = "社科";
			updateContent();
		}
	}

	private void chkMix_CheckedChanged_1(object sender, EventArgs e)
	{
		if (chkMix.Checked)
		{
			chkSCI.Checked = false;
			chkSSCI.Checked = false;
			chkEngneer.Checked = false;
			chkAgriculture.Checked = false;
			chkMedi.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "SubjectCategory", "文理");
			GlobalVariables.SubjectCategory = "文理";
			updateContent();
		}
	}

	private void chkEngneer_CheckedChanged(object sender, EventArgs e)
	{
		if (chkEngneer.Checked)
		{
			chkSCI.Checked = false;
			chkSSCI.Checked = false;
			chkMix.Checked = false;
			chkAgriculture.Checked = false;
			chkMedi.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "SubjectCategory", "工程");
			GlobalVariables.SubjectCategory = "工程";
			updateContent();
		}
	}

	private void chkAgriculture_CheckedChanged(object sender, EventArgs e)
	{
		if (chkAgriculture.Checked)
		{
			chkSCI.Checked = false;
			chkSSCI.Checked = false;
			chkMix.Checked = false;
			chkEngneer.Checked = false;
			chkMedi.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "SubjectCategory", "农业");
			GlobalVariables.SubjectCategory = "农业";
			updateContent();
		}
	}

	private void btnTanAI_Click(object sender, EventArgs e)
	{
		Interaction.MsgBox("当前版本已免除序列号授权验证，无需验证 API Key。");
	}

	private void btnRegister_Click(object sender, EventArgs e)
	{
		Interaction.SaveSetting("MyApp", "bin", "Email_User", txtEmail.Text.Trim());
		Interaction.SaveSetting("MyApp", "bin", "Affiliation", txtAffiliation.Text.Trim());
		GlobalVariables.Email_User = txtEmail.Text.Trim();
		GlobalVariables.Affiliation = txtAffiliation.Text.Trim();
		lblStatus.Text = "设置已保存";
		DialogResult = DialogResult.OK;
		Close();
	}

	private void cbClearSN_CheckedChanged(object sender, EventArgs e)
	{
		if (cbClearSN.Checked)
		{
			txtTanAPIkey.Text = "";
			btnTanAI.Enabled = true;
		}
	}
}
