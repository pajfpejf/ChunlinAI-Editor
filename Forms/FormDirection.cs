using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ChunlinAIEditV170.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace ChunlinAIEditV170;

[DesignerGenerated]
public partial class FormDirection : Form
{

	private const int HWND_TOPMOST = -1;

	private const int SWP_NOMOVE = 2;

	private const int SWP_NOSIZE = 1;

	private const int SWP_NOACTIVATE = 16;


	public FormDirection()
	{
		Load += FormDirection_Load;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);

	private void txtAffiliation_TextChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(txtAffiliation.Text, "", TextCompare: false) != 0)
		{
			Interaction.SaveSetting("MyApp", "bin", "Affiliation", txtAffiliation.Text.Trim());
			GlobalVariables.Affiliation = txtAffiliation.Text.Trim();
		}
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
			updatetxtSceneText();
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
			updatetxtSceneText();
		}
	}

	private void updatetxtSceneText()
	{
		txtSceneText.Text = GlobalVariables.Language + "、" + GlobalVariables.SubjectCategory + "、" + GlobalVariables.ApplicationScenarios;
	}

	private void chkJournalEditor_CheckedChanged(object sender, EventArgs e)
	{
		if (chkJournalEditor.Checked)
		{
			chkBookEditor.Checked = false;
			chkWritor.Checked = false;
			Interaction.SaveSetting("MyApp", "bin", "ApplicationScenarios", chkJournalEditor.Text.Trim());
			GlobalVariables.ApplicationScenarios = chkJournalEditor.Text.Trim();
			updatetxtSceneText();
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
			updatetxtSceneText();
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
			updatetxtSceneText();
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
			updatetxtSceneText();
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
			updatetxtSceneText();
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
			updatetxtSceneText();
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
			updatetxtSceneText();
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
			updatetxtSceneText();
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
			updatetxtSceneText();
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
			updatetxtSceneText();
		}
	}

	private void FormDirection_Load(object sender, EventArgs e)
	{
		Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
		int num = checked(MyProject.Forms.ChunlinAIEditor.Left - Width);
		int num2 = checked(workingArea.Bottom - Height) / 2;
		Location = new Point(num, num2);
		if (!SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 19))
		{
			MessageBox.Show("无法设置窗口为置顶。");
		}
		txtEmail.Visible = false;
		Label6.Visible = false;
		txtAffiliation.Visible = false;
		Label14.Visible = false;
		btnApply.Visible = false;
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
			Interaction.SaveSetting("MyApp", "bin", "SubjectCategory", "自科");
			GlobalVariables.Language = "自科";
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
			Interaction.SaveSetting("MyApp", "bin", "Language", "中文");
			GlobalVariables.Language = "中文";
			break;
		}
		switch (GlobalVariables.ApplicationScenarios)
		{
		case "期刊":
			chkJournalEditor.Checked = true;
			return;
		case "图书":
			chkBookEditor.Checked = true;
			return;
		case "写作":
			chkWritor.Checked = true;
			return;
		}
		chkJournalEditor.Checked = true;
		Interaction.SaveSetting("MyApp", "bin", "ApplicationScenarios", chkJournalEditor.Text.Trim());
		GlobalVariables.ApplicationScenarios = chkJournalEditor.Text.Trim();
	}

	private void txtEmail_TextChanged(object sender, EventArgs e)
	{
		if (CommonFunctions.IsValidEmail(txtEmail.Text.Trim()))
		{
			txtEmail.ForeColor = Color.Green;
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
	}

	private void btnApply_Click(object sender, EventArgs e)
	{
		string text = txtEmail.Text.Trim();
		string text2 = txtAffiliation.Text.Trim();
		string text3 = txtSceneText.Text.Trim();
		string thisDisk = GlobalVariables.thisDisk;
		if (string.IsNullOrEmpty(text))
		{
			MessageBox.Show("请输入邮箱地址！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			txtEmail.Focus();
			return;
		}
		if (!CommonFunctions.IsValidEmail(text))
		{
			MessageBox.Show("请输入有效的邮箱地址！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			txtEmail.Focus();
			return;
		}
		if (string.IsNullOrEmpty(text2))
		{
			MessageBox.Show("请输入单位名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			txtAffiliation.Focus();
			return;
		}
		if (string.IsNullOrEmpty(text3))
		{
			MessageBox.Show("请选择应用场景！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		Interaction.SaveSetting("MyApp", "bin", "Email_User", text);
		Interaction.SaveSetting("MyApp", "bin", "Affiliation", text2);
		GlobalVariables.Email_User = text;
		GlobalVariables.Affiliation = text2;
		DialogResult = DialogResult.OK;
		Close();
	}
}
