using System;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ChunlinAIEditV170;

public partial class FormDirection
{
	private IContainer components = null;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkCNEN")]
	private CheckBox _chkCNEN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkWritor")]
	private CheckBox _chkWritor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkBookEditor")]
	private CheckBox _chkBookEditor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkJournalEditor")]
	private CheckBox _chkJournalEditor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkEngneer")]
	private CheckBox _chkEngneer;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkMedi")]
	private CheckBox _chkMedi;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkMix")]
	private CheckBox _chkMix;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAgriculture")]
	private CheckBox _chkAgriculture;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkSSCI")]
	private CheckBox _chkSSCI;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkSCI")]
	private CheckBox _chkSCI;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkEN")]
	private CheckBox _chkEN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkCN")]
	private CheckBox _chkCN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtAffiliation")]
	private TextBox _txtAffiliation;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblAuthored")]
	private Label _lblAuthored;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnApply")]
	private Button _btnApply;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtEmail")]
	private TextBox _txtEmail;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtSceneText")]
	private TextBox _txtSceneText;
	internal virtual GroupBox GroupBox1
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual CheckBox chkCNEN
	{
		[CompilerGenerated]
		get
		{
			return _chkCNEN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkCNEN_CheckedChanged;
			CheckBox checkBox = _chkCNEN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkCNEN = value;
			checkBox = _chkCNEN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkWritor
	{
		[CompilerGenerated]
		get
		{
			return _chkWritor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkWritor_CheckedChanged;
			CheckBox checkBox = _chkWritor;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkWritor = value;
			checkBox = _chkWritor;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkBookEditor
	{
		[CompilerGenerated]
		get
		{
			return _chkBookEditor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkBookEditor_CheckedChanged;
			CheckBox checkBox = _chkBookEditor;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkBookEditor = value;
			checkBox = _chkBookEditor;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkJournalEditor
	{
		[CompilerGenerated]
		get
		{
			return _chkJournalEditor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkJournalEditor_CheckedChanged;
			CheckBox checkBox = _chkJournalEditor;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkJournalEditor = value;
			checkBox = _chkJournalEditor;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkEngneer
	{
		[CompilerGenerated]
		get
		{
			return _chkEngneer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkEngneer_CheckedChanged;
			CheckBox checkBox = _chkEngneer;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkEngneer = value;
			checkBox = _chkEngneer;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkMedi
	{
		[CompilerGenerated]
		get
		{
			return _chkMedi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkMedi_CheckedChanged;
			CheckBox checkBox = _chkMedi;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkMedi = value;
			checkBox = _chkMedi;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkMix
	{
		[CompilerGenerated]
		get
		{
			return _chkMix;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkMix_CheckedChanged_1;
			CheckBox checkBox = _chkMix;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkMix = value;
			checkBox = _chkMix;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkAgriculture
	{
		[CompilerGenerated]
		get
		{
			return _chkAgriculture;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkAgriculture_CheckedChanged;
			CheckBox checkBox = _chkAgriculture;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkAgriculture = value;
			checkBox = _chkAgriculture;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSSCI
	{
		[CompilerGenerated]
		get
		{
			return _chkSSCI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkSSCI_CheckedChanged;
			CheckBox checkBox = _chkSSCI;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkSSCI = value;
			checkBox = _chkSSCI;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkSCI
	{
		[CompilerGenerated]
		get
		{
			return _chkSCI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkSCI_CheckedChanged;
			CheckBox checkBox = _chkSCI;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkSCI = value;
			checkBox = _chkSCI;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkEN
	{
		[CompilerGenerated]
		get
		{
			return _chkEN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkEN_CheckedChanged;
			CheckBox checkBox = _chkEN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkEN = value;
			checkBox = _chkEN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual CheckBox chkCN
	{
		[CompilerGenerated]
		get
		{
			return _chkCN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkCN_CheckedChanged;
			CheckBox checkBox = _chkCN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkCN = value;
			checkBox = _chkCN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label Label16
	{
		[CompilerGenerated]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label Label15
	{
		[CompilerGenerated]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label13
	{
		[CompilerGenerated]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual TextBox txtAffiliation
	{
		[CompilerGenerated]
		get
		{
			return _txtAffiliation;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtAffiliation_TextChanged;
			TextBox textBox = _txtAffiliation;
			if (textBox != null)
			{
				textBox.TextChanged -= value2;
			}
			_txtAffiliation = value;
			textBox = _txtAffiliation;
			if (textBox != null)
			{
				textBox.TextChanged += value2;
			}
		}
	}

	internal virtual Label Label14
	{
		[CompilerGenerated]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Label lblAuthored
	{
		[CompilerGenerated]
		get
		{
			return _lblAuthored;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAuthored = value;
		}
	}

	internal virtual Button btnApply
	{
		[CompilerGenerated]
		get
		{
			return _btnApply;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnApply_Click;
			Button button = _btnApply;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnApply = value;
			button = _btnApply;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual TextBox txtEmail
	{
		[CompilerGenerated]
		get
		{
			return _txtEmail;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = txtEmail_TextChanged;
			TextBox textBox = _txtEmail;
			if (textBox != null)
			{
				textBox.TextChanged -= value2;
			}
			_txtEmail = value;
			textBox = _txtEmail;
			if (textBox != null)
			{
				textBox.TextChanged += value2;
			}
		}
	}

	internal virtual Label Label6
	{
		[CompilerGenerated]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual Label Label1
	{
		[CompilerGenerated]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Label lblStatus
	{
		[CompilerGenerated]
		get
		{
			return _lblStatus;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblStatus = value;
		}
	}

	internal virtual TextBox txtSceneText
	{
		[CompilerGenerated]
		get
		{
			return _txtSceneText;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSceneText = value;
		}
	}

	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.txtSceneText = new System.Windows.Forms.TextBox();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.btnApply = new System.Windows.Forms.Button();
		this.chkCNEN = new System.Windows.Forms.CheckBox();
		this.chkWritor = new System.Windows.Forms.CheckBox();
		this.chkBookEditor = new System.Windows.Forms.CheckBox();
		this.chkJournalEditor = new System.Windows.Forms.CheckBox();
		this.chkEngneer = new System.Windows.Forms.CheckBox();
		this.chkMedi = new System.Windows.Forms.CheckBox();
		this.chkMix = new System.Windows.Forms.CheckBox();
		this.chkAgriculture = new System.Windows.Forms.CheckBox();
		this.chkSSCI = new System.Windows.Forms.CheckBox();
		this.chkSCI = new System.Windows.Forms.CheckBox();
		this.chkEN = new System.Windows.Forms.CheckBox();
		this.chkCN = new System.Windows.Forms.CheckBox();
		this.Label16 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.txtAffiliation = new System.Windows.Forms.TextBox();
		this.Label14 = new System.Windows.Forms.Label();
		this.lblAuthored = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this._GroupBox1.SuspendLayout();
		base.SuspendLayout();
		this._GroupBox1.Controls.Add(this._txtSceneText);
		this._GroupBox1.Controls.Add(this._txtEmail);
		this._GroupBox1.Controls.Add(this._Label6);
		this._GroupBox1.Controls.Add(this._btnApply);
		this._GroupBox1.Controls.Add(this._chkCNEN);
		this._GroupBox1.Controls.Add(this._chkWritor);
		this._GroupBox1.Controls.Add(this._chkBookEditor);
		this._GroupBox1.Controls.Add(this._chkJournalEditor);
		this._GroupBox1.Controls.Add(this._chkEngneer);
		this._GroupBox1.Controls.Add(this._chkMedi);
		this._GroupBox1.Controls.Add(this._chkMix);
		this._GroupBox1.Controls.Add(this._chkAgriculture);
		this._GroupBox1.Controls.Add(this._chkSSCI);
		this._GroupBox1.Controls.Add(this._chkSCI);
		this._GroupBox1.Controls.Add(this._chkEN);
		this._GroupBox1.Controls.Add(this._chkCN);
		this._GroupBox1.Controls.Add(this._Label16);
		this._GroupBox1.Controls.Add(this._Label15);
		this._GroupBox1.Controls.Add(this._Label13);
		this._GroupBox1.Controls.Add(this._txtAffiliation);
		this._GroupBox1.Controls.Add(this._Label14);
		this._GroupBox1.Controls.Add(this._lblAuthored);
		this._GroupBox1.Location = new System.Drawing.Point(3, 3);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(349, 241);
		this._GroupBox1.TabIndex = 3;
		this._GroupBox1.TabStop = false;
		this._GroupBox1.Text = "应用场景·提示词优化";
		this._txtSceneText.Location = new System.Drawing.Point(72, 208);
		this._txtSceneText.Name = "txtSceneText";
		this._txtSceneText.Size = new System.Drawing.Size(193, 21);
		this._txtSceneText.TabIndex = 55;
		this._txtEmail.Location = new System.Drawing.Point(72, 55);
		this._txtEmail.Name = "txtEmail";
		this._txtEmail.Size = new System.Drawing.Size(270, 21);
		this._txtEmail.TabIndex = 54;
		this._Label6.AutoSize = true;
		this._Label6.Location = new System.Drawing.Point(9, 59);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(65, 12);
		this._Label6.TabIndex = 53;
		this._Label6.Text = "您的邮箱：";
		this._btnApply.Location = new System.Drawing.Point(271, 207);
		this._btnApply.Name = "btnApply";
		this._btnApply.Size = new System.Drawing.Size(72, 23);
		this._btnApply.TabIndex = 52;
		this._btnApply.Text = "申请试用";
		this._btnApply.UseVisualStyleBackColor = true;
		this._chkCNEN.AutoSize = true;
		this._chkCNEN.Location = new System.Drawing.Point(266, 113);
		this._chkCNEN.Name = "chkCNEN";
		this._chkCNEN.Size = new System.Drawing.Size(60, 16);
		this._chkCNEN.TabIndex = 51;
		this._chkCNEN.Text = "中英文";
		this._chkCNEN.UseVisualStyleBackColor = true;
		this._chkWritor.AutoSize = true;
		this._chkWritor.Location = new System.Drawing.Point(266, 185);
		this._chkWritor.Name = "chkWritor";
		this._chkWritor.Size = new System.Drawing.Size(72, 16);
		this._chkWritor.TabIndex = 50;
		this._chkWritor.Text = "科研写作";
		this._chkWritor.UseVisualStyleBackColor = true;
		this._chkBookEditor.AutoSize = true;
		this._chkBookEditor.Location = new System.Drawing.Point(169, 186);
		this._chkBookEditor.Name = "chkBookEditor";
		this._chkBookEditor.Size = new System.Drawing.Size(72, 16);
		this._chkBookEditor.TabIndex = 49;
		this._chkBookEditor.Text = "图书编校";
		this._chkBookEditor.UseVisualStyleBackColor = true;
		this._chkJournalEditor.AutoSize = true;
		this._chkJournalEditor.Location = new System.Drawing.Point(72, 186);
		this._chkJournalEditor.Name = "chkJournalEditor";
		this._chkJournalEditor.Size = new System.Drawing.Size(72, 16);
		this._chkJournalEditor.TabIndex = 48;
		this._chkJournalEditor.Text = "期刊编校";
		this._chkJournalEditor.UseVisualStyleBackColor = true;
		this._chkEngneer.AutoSize = true;
		this._chkEngneer.Location = new System.Drawing.Point(72, 160);
		this._chkEngneer.Name = "chkEngneer";
		this._chkEngneer.Size = new System.Drawing.Size(48, 16);
		this._chkEngneer.TabIndex = 47;
		this._chkEngneer.Text = "工程";
		this._chkEngneer.UseVisualStyleBackColor = true;
		this._chkMedi.AutoSize = true;
		this._chkMedi.Location = new System.Drawing.Point(266, 160);
		this._chkMedi.Name = "chkMedi";
		this._chkMedi.Size = new System.Drawing.Size(48, 16);
		this._chkMedi.TabIndex = 46;
		this._chkMedi.Text = "医药";
		this._chkMedi.UseVisualStyleBackColor = true;
		this._chkMix.AutoSize = true;
		this._chkMix.Location = new System.Drawing.Point(266, 140);
		this._chkMix.Name = "chkMix";
		this._chkMix.Size = new System.Drawing.Size(48, 16);
		this._chkMix.TabIndex = 45;
		this._chkMix.Text = "文理";
		this._chkMix.UseVisualStyleBackColor = true;
		this._chkAgriculture.AutoSize = true;
		this._chkAgriculture.Location = new System.Drawing.Point(169, 160);
		this._chkAgriculture.Name = "chkAgriculture";
		this._chkAgriculture.Size = new System.Drawing.Size(48, 16);
		this._chkAgriculture.TabIndex = 44;
		this._chkAgriculture.Text = "农业";
		this._chkAgriculture.UseVisualStyleBackColor = true;
		this._chkSSCI.AutoSize = true;
		this._chkSSCI.Location = new System.Drawing.Point(169, 138);
		this._chkSSCI.Name = "chkSSCI";
		this._chkSSCI.Size = new System.Drawing.Size(48, 16);
		this._chkSSCI.TabIndex = 43;
		this._chkSSCI.Text = "社科";
		this._chkSSCI.UseVisualStyleBackColor = true;
		this._chkSCI.AutoSize = true;
		this._chkSCI.Location = new System.Drawing.Point(72, 138);
		this._chkSCI.Name = "chkSCI";
		this._chkSCI.Size = new System.Drawing.Size(48, 16);
		this._chkSCI.TabIndex = 42;
		this._chkSCI.Text = "自科";
		this._chkSCI.UseVisualStyleBackColor = true;
		this._chkEN.AutoSize = true;
		this._chkEN.Location = new System.Drawing.Point(169, 113);
		this._chkEN.Name = "chkEN";
		this._chkEN.Size = new System.Drawing.Size(48, 16);
		this._chkEN.TabIndex = 41;
		this._chkEN.Text = "英文";
		this._chkEN.UseVisualStyleBackColor = true;
		this._chkCN.AutoSize = true;
		this._chkCN.Location = new System.Drawing.Point(72, 113);
		this._chkCN.Name = "chkCN";
		this._chkCN.Size = new System.Drawing.Size(48, 16);
		this._chkCN.TabIndex = 40;
		this._chkCN.Text = "中文";
		this._chkCN.UseVisualStyleBackColor = true;
		this._Label16.AutoSize = true;
		this._Label16.Location = new System.Drawing.Point(11, 117);
		this._Label16.Name = "Label16";
		this._Label16.Size = new System.Drawing.Size(65, 12);
		this._Label16.TabIndex = 37;
		this._Label16.Text = "语言文种：";
		this._Label15.AutoSize = true;
		this._Label15.Location = new System.Drawing.Point(11, 189);
		this._Label15.Name = "Label15";
		this._Label15.Size = new System.Drawing.Size(65, 12);
		this._Label15.TabIndex = 27;
		this._Label15.Text = "应用场景：";
		this._Label13.AutoSize = true;
		this._Label13.Location = new System.Drawing.Point(10, 140);
		this._Label13.Name = "Label13";
		this._Label13.Size = new System.Drawing.Size(65, 12);
		this._Label13.TabIndex = 21;
		this._Label13.Text = "学科分类：";
		this._txtAffiliation.Location = new System.Drawing.Point(72, 82);
		this._txtAffiliation.Name = "txtAffiliation";
		this._txtAffiliation.Size = new System.Drawing.Size(270, 21);
		this._txtAffiliation.TabIndex = 20;
		this._Label14.AutoSize = true;
		this._Label14.Location = new System.Drawing.Point(10, 86);
		this._Label14.Name = "Label14";
		this._Label14.Size = new System.Drawing.Size(65, 12);
		this._Label14.TabIndex = 19;
		this._Label14.Text = "单位名称：";
		this._lblAuthored.Location = new System.Drawing.Point(22, 19);
		this._lblAuthored.Name = "lblAuthored";
		this._lblAuthored.Size = new System.Drawing.Size(320, 30);
		this._lblAuthored.TabIndex = 1;
		this._lblAuthored.Text = "请根据您的应用场景，选择合适的参数。该窗口仅程序升级且必要时出现，设置成功，后续一般不会出现。";
		this._Label1.AutoSize = true;
		this._Label1.Location = new System.Drawing.Point(0, 0);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(41, 12);
		this._Label1.TabIndex = 4;
		this._Label1.Text = "Label1";
		this._lblStatus.AutoSize = true;
		this._lblStatus.Location = new System.Drawing.Point(1, 247);
		this._lblStatus.Name = "lblStatus";
		this._lblStatus.Size = new System.Drawing.Size(41, 12);
		this._lblStatus.TabIndex = 5;
		this._lblStatus.Text = "状态：";
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(354, 264);
		base.Controls.Add(this._lblStatus);
		base.Controls.Add(this._Label1);
		base.Controls.Add(this._GroupBox1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.Name = "FormDirection";
		base.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
		this.Text = "角色定位";
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
