using System;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ChunlinAIEditV170;

public partial class Form2
{
	private IContainer components;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Timer1")]
	private Timer _Timer1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RbtnYearly")]
	private RadioButton _RbtnYearly;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("RbtnMonthly")]
	private RadioButton _RbtnMonthly;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblTimeCode")]
	private Label _lblTimeCode;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCopy")]
	private Button _btnCopy;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbEmailContent")]
	private RichTextBox _rtbEmailContent;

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
	[AccessedThroughProperty("lblAuthored")]
	private Label _lblAuthored;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSN")]
	private Button _btnSN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CBoxSN")]
	private CheckBox _CBoxSN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtSN")]
	private TextBox _txtSN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblSN")]
	private Label _lblSN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GBox1")]
	private GroupBox _GBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnDeepSeek")]
	private Button _btnDeepSeek;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CBoxDeepSeekAPI")]
	private CheckBox _CBoxDeepSeekAPI;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtDeepSeekAPI")]
	private TextBox _txtDeepSeekAPI;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblClose")]
	private Label _lblClose;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GBox2")]
	private GroupBox _GBox2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblAuthoringInfo")]
	private Label _lblAuthoringInfo;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnTanAI")]
	private Button _btnTanAI;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CBoxTanAIapi")]
	private CheckBox _CBoxTanAIapi;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtTanAPIkey")]
	private TextBox _txtTanAPIkey;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSamples")]
	private Button _btnSamples;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbSamples")]
	private RichTextBox _rtbSamples;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel5")]
	private Panel _Panel5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox4")]
	private GroupBox _GroupBox4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label10")]
	private Label _Label10;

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
	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkCN")]
	private CheckBox _chkCN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkEN")]
	private CheckBox _chkEN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkSCI")]
	private CheckBox _chkSCI;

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
	[AccessedThroughProperty("chkMedi")]
	private CheckBox _chkMedi;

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
	[AccessedThroughProperty("chkWritor")]
	private CheckBox _chkWritor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkBookEditor")]
	private CheckBox _chkBookEditor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkCNEN")]
	private CheckBox _chkCNEN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnRegister")]
	private Button _btnRegister;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtSceneText")]
	private TextBox _txtSceneText;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("StatusStrip1")]
	private StatusStrip _StatusStrip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolStripStatusLabel1")]
	private ToolStripStatusLabel _ToolStripStatusLabel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblStatus")]
	private ToolStripStatusLabel _lblStatus;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TextBox5")]
	private TextBox _TextBox5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cbClearSN")]
	private CheckBox _cbClearSN;
	internal virtual Timer Timer1
	{
		[CompilerGenerated]
		get
		{
			return _Timer1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Timer1 = value;
		}
	}

	internal virtual RadioButton RbtnYearly
	{
		[CompilerGenerated]
		get
		{
			return _RbtnYearly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = RbtnYearly_CheckedChanged;
			RadioButton radioButton = _RbtnYearly;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_RbtnYearly = value;
			radioButton = _RbtnYearly;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual RadioButton RbtnMonthly
	{
		[CompilerGenerated]
		get
		{
			return _RbtnMonthly;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = RbtnMonthly_CheckedChanged;
			RadioButton radioButton = _RbtnMonthly;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value2;
			}
			_RbtnMonthly = value;
			radioButton = _RbtnMonthly;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value2;
			}
		}
	}

	internal virtual Label lblTimeCode
	{
		[CompilerGenerated]
		get
		{
			return _lblTimeCode;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblTimeCode = value;
		}
	}

	internal virtual Label Label5
	{
		[CompilerGenerated]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual Button btnCopy
	{
		[CompilerGenerated]
		get
		{
			return _btnCopy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnCopy_Click;
			Button button = _btnCopy;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnCopy = value;
			button = _btnCopy;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual RichTextBox rtbEmailContent
	{
		[CompilerGenerated]
		get
		{
			return _rtbEmailContent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = rtbEmailContent_Click;
			MouseEventHandler value3 = rtbEmailContent_MouseMove;
			RichTextBox richTextBox = _rtbEmailContent;
			if (richTextBox != null)
			{
				richTextBox.Click -= value2;
				richTextBox.MouseMove -= value3;
			}
			_rtbEmailContent = value;
			richTextBox = _rtbEmailContent;
			if (richTextBox != null)
			{
				richTextBox.Click += value2;
				richTextBox.MouseMove += value3;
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
			EventHandler value2 = lblAuthored_Click;
			Label label = _lblAuthored;
			if (label != null)
			{
				label.Click -= value2;
			}
			_lblAuthored = value;
			label = _lblAuthored;
			if (label != null)
			{
				label.Click += value2;
			}
		}
	}

	internal virtual Button btnSN
	{
		[CompilerGenerated]
		get
		{
			return _btnSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSN_Click;
			Button button = _btnSN;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSN = value;
			button = _btnSN;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual CheckBox CBoxSN
	{
		[CompilerGenerated]
		get
		{
			return _CBoxSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CBoxSN_CheckedChanged;
			CheckBox checkBox = _CBoxSN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_CBoxSN = value;
			checkBox = _CBoxSN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtSN
	{
		[CompilerGenerated]
		get
		{
			return _txtSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtSN = value;
		}
	}

	internal virtual Label lblSN
	{
		[CompilerGenerated]
		get
		{
			return _lblSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblSN = value;
		}
	}

	internal virtual ToolTip ToolTip1
	{
		[CompilerGenerated]
		get
		{
			return _ToolTip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolTip1 = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual Panel Panel1
	{
		[CompilerGenerated]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual GroupBox GBox1
	{
		[CompilerGenerated]
		get
		{
			return _GBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GBox1 = value;
		}
	}

	internal virtual Label Label3
	{
		[CompilerGenerated]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Button btnDeepSeek
	{
		[CompilerGenerated]
		get
		{
			return _btnDeepSeek;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDeepSeek_Click;
			Button button = _btnDeepSeek;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnDeepSeek = value;
			button = _btnDeepSeek;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual CheckBox CBoxDeepSeekAPI
	{
		[CompilerGenerated]
		get
		{
			return _CBoxDeepSeekAPI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CBoxDeepSeekAPI_CheckedChanged;
			CheckBox checkBox = _CBoxDeepSeekAPI;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_CBoxDeepSeekAPI = value;
			checkBox = _CBoxDeepSeekAPI;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtDeepSeekAPI
	{
		[CompilerGenerated]
		get
		{
			return _txtDeepSeekAPI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtDeepSeekAPI = value;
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

	internal virtual Label lblClose
	{
		[CompilerGenerated]
		get
		{
			return _lblClose;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblClose_Click;
			EventHandler value3 = lblClose_MouseHover;
			EventHandler value4 = lblClose_MouseLeave;
			Label label = _lblClose;
			if (label != null)
			{
				label.Click -= value2;
				label.MouseHover -= value3;
				label.MouseLeave -= value4;
			}
			_lblClose = value;
			label = _lblClose;
			if (label != null)
			{
				label.Click += value2;
				label.MouseHover += value3;
				label.MouseLeave += value4;
			}
		}
	}

	internal virtual Panel Panel3
	{
		[CompilerGenerated]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel3 = value;
		}
	}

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

	internal virtual GroupBox GBox2
	{
		[CompilerGenerated]
		get
		{
			return _GBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = GBox2_Enter;
			EventHandler value3 = GBox2_MouseHover;
			GroupBox groupBox = _GBox2;
			if (groupBox != null)
			{
				groupBox.Enter -= value2;
				groupBox.MouseHover -= value3;
			}
			_GBox2 = value;
			groupBox = _GBox2;
			if (groupBox != null)
			{
				groupBox.Enter += value2;
				groupBox.MouseHover += value3;
			}
		}
	}

	internal virtual Label lblAuthoringInfo
	{
		[CompilerGenerated]
		get
		{
			return _lblAuthoringInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblAuthoringInfo = value;
		}
	}

	internal virtual Button btnTanAI
	{
		[CompilerGenerated]
		get
		{
			return _btnTanAI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnTanAI_Click;
			Button button = _btnTanAI;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnTanAI = value;
			button = _btnTanAI;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual CheckBox CBoxTanAIapi
	{
		[CompilerGenerated]
		get
		{
			return _CBoxTanAIapi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = CBoxTanAIapi_CheckedChanged;
			CheckBox checkBox = _CBoxTanAIapi;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_CBoxTanAIapi = value;
			checkBox = _CBoxTanAIapi;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual TextBox txtTanAPIkey
	{
		[CompilerGenerated]
		get
		{
			return _txtTanAPIkey;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_txtTanAPIkey = value;
		}
	}

	internal virtual Label Label2
	{
		[CompilerGenerated]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Panel Panel4
	{
		[CompilerGenerated]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel4 = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual Label Label7
	{
		[CompilerGenerated]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual Button btnSamples
	{
		[CompilerGenerated]
		get
		{
			return _btnSamples;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = Button1_Click;
			Button button = _btnSamples;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSamples = value;
			button = _btnSamples;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual RichTextBox rtbSamples
	{
		[CompilerGenerated]
		get
		{
			return _rtbSamples;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtbSamples = value;
		}
	}

	internal virtual Panel Panel5
	{
		[CompilerGenerated]
		get
		{
			return _Panel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Panel5 = value;
		}
	}

	internal virtual GroupBox GroupBox4
	{
		[CompilerGenerated]
		get
		{
			return _GroupBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_GroupBox4 = value;
		}
	}

	internal virtual Label Label8
	{
		[CompilerGenerated]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual Button Button1
	{
		[CompilerGenerated]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Button1 = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[CompilerGenerated]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_CheckBox1 = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[CompilerGenerated]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual Label Label9
	{
		[CompilerGenerated]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual Label Label12
	{
		[CompilerGenerated]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual Label Label11
	{
		[CompilerGenerated]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual TextBox TextBox3
	{
		[CompilerGenerated]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBox3 = value;
		}
	}

	internal virtual TextBox TextBox2
	{
		[CompilerGenerated]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBox2 = value;
		}
	}

	internal virtual Label Label10
	{
		[CompilerGenerated]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label10 = value;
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

	internal virtual Label Label17
	{
		[CompilerGenerated]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Button btnRegister
	{
		[CompilerGenerated]
		get
		{
			return _btnRegister;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnRegister_Click;
			Button button = _btnRegister;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnRegister = value;
			button = _btnRegister;
			if (button != null)
			{
				button.Click += value2;
			}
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

	internal virtual StatusStrip StatusStrip1
	{
		[CompilerGenerated]
		get
		{
			return _StatusStrip1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_StatusStrip1 = value;
		}
	}

	internal virtual ToolStripStatusLabel ToolStripStatusLabel1
	{
		[CompilerGenerated]
		get
		{
			return _ToolStripStatusLabel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_ToolStripStatusLabel1 = value;
		}
	}

	internal virtual ToolStripStatusLabel lblStatus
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

	internal virtual Label Label4
	{
		[CompilerGenerated]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Label Label18
	{
		[CompilerGenerated]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual TextBox TextBox4
	{
		[CompilerGenerated]
		get
		{
			return _TextBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBox4 = value;
		}
	}

	internal virtual TextBox TextBox5
	{
		[CompilerGenerated]
		get
		{
			return _TextBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_TextBox5 = value;
		}
	}

	internal virtual Label Label19
	{
		[CompilerGenerated]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual CheckBox cbClearSN
	{
		[CompilerGenerated]
		get
		{
			return _cbClearSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = cbClearSN_CheckedChanged;
			CheckBox checkBox = _cbClearSN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_cbClearSN = value;
			checkBox = _cbClearSN;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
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
		this.components = new System.ComponentModel.Container();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.RbtnYearly = new System.Windows.Forms.RadioButton();
		this.RbtnMonthly = new System.Windows.Forms.RadioButton();
		this.lblTimeCode = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.btnCopy = new System.Windows.Forms.Button();
		this.rtbEmailContent = new System.Windows.Forms.RichTextBox();
		this.txtEmail = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.lblAuthored = new System.Windows.Forms.Label();
		this.btnSN = new System.Windows.Forms.Button();
		this.CBoxSN = new System.Windows.Forms.CheckBox();
		this.txtSN = new System.Windows.Forms.TextBox();
		this.lblSN = new System.Windows.Forms.Label();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.GBox1 = new System.Windows.Forms.GroupBox();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.TextBox4 = new System.Windows.Forms.TextBox();
		this.TextBox5 = new System.Windows.Forms.TextBox();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.TextBox2 = new System.Windows.Forms.TextBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnDeepSeek = new System.Windows.Forms.Button();
		this.CBoxDeepSeekAPI = new System.Windows.Forms.CheckBox();
		this.txtDeepSeekAPI = new System.Windows.Forms.TextBox();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblClose = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.btnRegister = new System.Windows.Forms.Button();
		this.Label17 = new System.Windows.Forms.Label();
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
		this.txtSceneText = new System.Windows.Forms.TextBox();
		this.GBox2 = new System.Windows.Forms.GroupBox();
		this.lblAuthoringInfo = new System.Windows.Forms.Label();
		this.btnTanAI = new System.Windows.Forms.Button();
		this.CBoxTanAIapi = new System.Windows.Forms.CheckBox();
		this.txtTanAPIkey = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.Panel4 = new System.Windows.Forms.Panel();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this.btnSamples = new System.Windows.Forms.Button();
		this.rtbSamples = new System.Windows.Forms.RichTextBox();
		this.Label7 = new System.Windows.Forms.Label();
		this.Panel5 = new System.Windows.Forms.Panel();
		this.GroupBox4 = new System.Windows.Forms.GroupBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.Button1 = new System.Windows.Forms.Button();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this.TextBox1 = new System.Windows.Forms.TextBox();
		this.Label9 = new System.Windows.Forms.Label();
		this.StatusStrip1 = new System.Windows.Forms.StatusStrip();
		this.ToolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
		this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
		this.cbClearSN = new System.Windows.Forms.CheckBox();
		this._GroupBox2.SuspendLayout();
		this._Panel1.SuspendLayout();
		this._GBox1.SuspendLayout();
		this._Panel3.SuspendLayout();
		this._GroupBox1.SuspendLayout();
		this._GBox2.SuspendLayout();
		this._Panel4.SuspendLayout();
		this._GroupBox3.SuspendLayout();
		this._Panel5.SuspendLayout();
		this._GroupBox4.SuspendLayout();
		this._StatusStrip1.SuspendLayout();
		base.SuspendLayout();
		this._RbtnYearly.AutoSize = true;
		this._RbtnYearly.Checked = true;
		this._RbtnYearly.Location = new System.Drawing.Point(158, 228);
		this._RbtnYearly.Margin = new System.Windows.Forms.Padding(2);
		this._RbtnYearly.Name = "RbtnYearly";
		this._RbtnYearly.Size = new System.Drawing.Size(107, 16);
		this._RbtnYearly.TabIndex = 14;
		this._RbtnYearly.TabStop = true;
		this._RbtnYearly.Text = "500元/年台电脑";
		this._RbtnYearly.UseVisualStyleBackColor = true;
		this._RbtnYearly.Visible = false;
		this._RbtnMonthly.AutoSize = true;
		this._RbtnMonthly.Location = new System.Drawing.Point(71, 226);
		this._RbtnMonthly.Margin = new System.Windows.Forms.Padding(2);
		this._RbtnMonthly.Name = "RbtnMonthly";
		this._RbtnMonthly.Size = new System.Drawing.Size(83, 16);
		this._RbtnMonthly.TabIndex = 13;
		this._RbtnMonthly.Text = "50元/月/台";
		this._RbtnMonthly.UseVisualStyleBackColor = true;
		this._RbtnMonthly.Visible = false;
		this._lblTimeCode.AutoSize = true;
		this._lblTimeCode.Font = new System.Drawing.Font("Arial", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._lblTimeCode.ForeColor = System.Drawing.Color.Blue;
		this._lblTimeCode.Location = new System.Drawing.Point(334, -3);
		this._lblTimeCode.Name = "lblTimeCode";
		this._lblTimeCode.Size = new System.Drawing.Size(54, 22);
		this._lblTimeCode.TabIndex = 10;
		this._lblTimeCode.Text = "1234";
		this._lblTimeCode.Visible = false;
		this._Label5.AutoSize = true;
		this._Label5.Location = new System.Drawing.Point(287, 3);
		this._Label5.Name = "Label5";
		this._Label5.Size = new System.Drawing.Size(53, 12);
		this._Label5.TabIndex = 9;
		this._Label5.Text = "邀请码：";
		this._Label5.Visible = false;
		this._btnCopy.Enabled = false;
		this._btnCopy.Location = new System.Drawing.Point(333, 225);
		this._btnCopy.Name = "btnCopy";
		this._btnCopy.Size = new System.Drawing.Size(56, 23);
		this._btnCopy.TabIndex = 8;
		this._btnCopy.Text = "复制";
		this._btnCopy.UseVisualStyleBackColor = true;
		this._btnCopy.Visible = false;
		this._rtbEmailContent.Location = new System.Drawing.Point(6, 202);
		this._rtbEmailContent.Name = "rtbEmailContent";
		this._rtbEmailContent.Size = new System.Drawing.Size(53, 23);
		this._rtbEmailContent.TabIndex = 7;
		this._rtbEmailContent.Text = "";
		this._rtbEmailContent.Visible = false;
		this._txtEmail.Location = new System.Drawing.Point(82, 62);
		this._txtEmail.Name = "txtEmail";
		this._txtEmail.Size = new System.Drawing.Size(307, 21);
		this._txtEmail.TabIndex = 4;
		this._Label6.AutoSize = true;
		this._Label6.Location = new System.Drawing.Point(19, 66);
		this._Label6.Name = "Label6";
		this._Label6.Size = new System.Drawing.Size(65, 12);
		this._Label6.TabIndex = 2;
		this._Label6.Text = "您的邮箱：";
		this._lblAuthored.Location = new System.Drawing.Point(1, 19);
		this._lblAuthored.Name = "lblAuthored";
		this._lblAuthored.Size = new System.Drawing.Size(389, 44);
		this._lblAuthored.TabIndex = 1;
		this._lblAuthored.Text = "本程序需要激活序列号后使用，序列号自申请之日起1年或1月内有效。请填写邮箱，点击【申请】后，请联系软件服务助手微信。";
		this._btnSN.Enabled = false;
		this._btnSN.Location = new System.Drawing.Point(313, 15);
		this._btnSN.Name = "btnSN";
		this._btnSN.Size = new System.Drawing.Size(56, 23);
		this._btnSN.TabIndex = 5;
		this._btnSN.Text = "激活";
		this._btnSN.UseVisualStyleBackColor = true;
		this._CBoxSN.AutoSize = true;
		this._CBoxSN.Location = new System.Drawing.Point(261, 20);
		this._CBoxSN.Name = "CBoxSN";
		this._CBoxSN.Size = new System.Drawing.Size(48, 16);
		this._CBoxSN.TabIndex = 4;
		this._CBoxSN.Text = "修改";
		this._CBoxSN.UseVisualStyleBackColor = true;
		this._txtSN.Enabled = false;
		this._txtSN.Location = new System.Drawing.Point(6, 39);
		this._txtSN.Name = "txtSN";
		this._txtSN.Size = new System.Drawing.Size(371, 21);
		this._txtSN.TabIndex = 3;
		this._lblSN.AutoSize = true;
		this._lblSN.Location = new System.Drawing.Point(32, 22);
		this._lblSN.Name = "lblSN";
		this._lblSN.Size = new System.Drawing.Size(53, 12);
		this._lblSN.TabIndex = 1;
		this._lblSN.Text = "无序列号";
		this._GroupBox2.Controls.Add(this._btnSN);
		this._GroupBox2.Controls.Add(this._CBoxSN);
		this._GroupBox2.Controls.Add(this._txtSN);
		this._GroupBox2.Controls.Add(this._lblSN);
		this._GroupBox2.Location = new System.Drawing.Point(7, 188);
		this._GroupBox2.Name = "GroupBox2";
		this._GroupBox2.Size = new System.Drawing.Size(384, 67);
		this._GroupBox2.TabIndex = 3;
		this._GroupBox2.TabStop = false;
		this._GroupBox2.Text = "春林智编SN序列号（兼容旧方式）";
		this._Panel1.BackColor = System.Drawing.Color.White;
		this._Panel1.Controls.Add(this._GBox1);
		this._Panel1.Location = new System.Drawing.Point(6, 8);
		this._Panel1.Name = "Panel1";
		this._Panel1.Size = new System.Drawing.Size(395, 273);
		this._Panel1.TabIndex = 26;
		this._GBox1.BackColor = System.Drawing.Color.Transparent;
		this._GBox1.Controls.Add(this._Label4);
		this._GBox1.Controls.Add(this._Label18);
		this._GBox1.Controls.Add(this._TextBox4);
		this._GBox1.Controls.Add(this._TextBox5);
		this._GBox1.Controls.Add(this._Label19);
		this._GBox1.Controls.Add(this._Label12);
		this._GBox1.Controls.Add(this._Label11);
		this._GBox1.Controls.Add(this._TextBox3);
		this._GBox1.Controls.Add(this._TextBox2);
		this._GBox1.Controls.Add(this._Label10);
		this._GBox1.Controls.Add(this._Label3);
		this._GBox1.Controls.Add(this._btnDeepSeek);
		this._GBox1.Controls.Add(this._CBoxDeepSeekAPI);
		this._GBox1.Controls.Add(this._txtDeepSeekAPI);
		this._GBox1.Controls.Add(this._Label1);
		this._GBox1.Location = new System.Drawing.Point(8, 8);
		this._GBox1.Margin = new System.Windows.Forms.Padding(5);
		this._GBox1.Name = "GBox1";
		this._GBox1.Padding = new System.Windows.Forms.Padding(4);
		this._GBox1.Size = new System.Drawing.Size(384, 260);
		this._GBox1.TabIndex = 23;
		this._GBox1.TabStop = false;
		this._GBox1.Text = "接入AI大模型";
		this._Label4.AutoSize = true;
		this._Label4.Location = new System.Drawing.Point(12, 238);
		this._Label4.Name = "Label4";
		this._Label4.Size = new System.Drawing.Size(47, 12);
		this._Label4.TabIndex = 13;
		this._Label4.Text = "API-Key";
		this._Label18.AutoSize = true;
		this._Label18.Location = new System.Drawing.Point(12, 215);
		this._Label18.Name = "Label18";
		this._Label18.Size = new System.Drawing.Size(47, 12);
		this._Label18.TabIndex = 12;
		this._Label18.Text = "API-URL";
		this._TextBox4.Enabled = false;
		this._TextBox4.ForeColor = System.Drawing.Color.WhiteSmoke;
		this._TextBox4.Location = new System.Drawing.Point(65, 233);
		this._TextBox4.Name = "TextBox4";
		this._TextBox4.Size = new System.Drawing.Size(311, 21);
		this._TextBox4.TabIndex = 11;
		this._TextBox5.Enabled = false;
		this._TextBox5.ForeColor = System.Drawing.Color.WhiteSmoke;
		this._TextBox5.Location = new System.Drawing.Point(65, 211);
		this._TextBox5.Name = "TextBox5";
		this._TextBox5.Size = new System.Drawing.Size(311, 21);
		this._TextBox5.TabIndex = 10;
		this._Label19.AutoSize = true;
		this._Label19.Location = new System.Drawing.Point(12, 195);
		this._Label19.Name = "Label19";
		this._Label19.Size = new System.Drawing.Size(167, 12);
		this._Label19.TabIndex = 9;
		this._Label19.Text = "其他AI大模型API设置(未启用)";
		this._Label12.AutoSize = true;
		this._Label12.Location = new System.Drawing.Point(13, 164);
		this._Label12.Name = "Label12";
		this._Label12.Size = new System.Drawing.Size(47, 12);
		this._Label12.TabIndex = 8;
		this._Label12.Text = "API-Key";
		this._Label11.AutoSize = true;
		this._Label11.Location = new System.Drawing.Point(13, 143);
		this._Label11.Name = "Label11";
		this._Label11.Size = new System.Drawing.Size(47, 12);
		this._Label11.TabIndex = 7;
		this._Label11.Text = "API-URL";
		this._TextBox3.Enabled = false;
		this._TextBox3.ForeColor = System.Drawing.Color.WhiteSmoke;
		this._TextBox3.Location = new System.Drawing.Point(66, 160);
		this._TextBox3.Name = "TextBox3";
		this._TextBox3.Size = new System.Drawing.Size(311, 21);
		this._TextBox3.TabIndex = 6;
		this._TextBox2.Enabled = false;
		this._TextBox2.ForeColor = System.Drawing.Color.WhiteSmoke;
		this._TextBox2.Location = new System.Drawing.Point(66, 138);
		this._TextBox2.Name = "TextBox2";
		this._TextBox2.Size = new System.Drawing.Size(311, 21);
		this._TextBox2.TabIndex = 5;
		this._Label10.AutoSize = true;
		this._Label10.Location = new System.Drawing.Point(13, 122);
		this._Label10.Name = "Label10";
		this._Label10.Size = new System.Drawing.Size(155, 12);
		this._Label10.TabIndex = 4;
		this._Label10.Text = "本地部署的API设置(未启用)";
		this._Label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this._Label3.Location = new System.Drawing.Point(7, 63);
		this._Label3.Name = "Label3";
		this._Label3.Size = new System.Drawing.Size(370, 50);
		this._Label3.TabIndex = 3;
		this._Label3.Text = "注：目前本程序采用开发者在 DeepSeek临时申请的API密钥。若API密钥过期，请在 DeepSeek官网https://www.deepseek.com首页申请API密钥，点击右上角\"API开放平台\"创建 API Key并复制，填入此处，点击更新。";
		this._btnDeepSeek.Enabled = false;
		this._btnDeepSeek.Location = new System.Drawing.Point(321, 10);
		this._btnDeepSeek.Name = "btnDeepSeek";
		this._btnDeepSeek.Size = new System.Drawing.Size(56, 23);
		this._btnDeepSeek.TabIndex = 2;
		this._btnDeepSeek.Text = "更新";
		this._btnDeepSeek.UseVisualStyleBackColor = true;
		this._CBoxDeepSeekAPI.AutoSize = true;
		this._CBoxDeepSeekAPI.Location = new System.Drawing.Point(270, 15);
		this._CBoxDeepSeekAPI.Name = "CBoxDeepSeekAPI";
		this._CBoxDeepSeekAPI.Size = new System.Drawing.Size(48, 16);
		this._CBoxDeepSeekAPI.TabIndex = 2;
		this._CBoxDeepSeekAPI.Text = "修改";
		this._CBoxDeepSeekAPI.UseVisualStyleBackColor = true;
		this._txtDeepSeekAPI.Enabled = false;
		this._txtDeepSeekAPI.ForeColor = System.Drawing.Color.WhiteSmoke;
		this._txtDeepSeekAPI.Location = new System.Drawing.Point(7, 39);
		this._txtDeepSeekAPI.Name = "txtDeepSeekAPI";
		this._txtDeepSeekAPI.Size = new System.Drawing.Size(370, 21);
		this._txtDeepSeekAPI.TabIndex = 1;
		this._Label1.AutoSize = true;
		this._Label1.Location = new System.Drawing.Point(13, 25);
		this._Label1.Name = "Label1";
		this._Label1.Size = new System.Drawing.Size(107, 12);
		this._Label1.TabIndex = 0;
		this._Label1.Text = "DeepSeek的API设置";
		this._lblClose.AutoSize = true;
		this._lblClose.Font = new System.Drawing.Font("Calibri", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._lblClose.Location = new System.Drawing.Point(579, -14);
		this._lblClose.Name = "lblClose";
		this._lblClose.Size = new System.Drawing.Size(16, 19);
		this._lblClose.TabIndex = 25;
		this._lblClose.Text = "x";
		this._Panel3.BackColor = System.Drawing.Color.White;
		this._Panel3.Controls.Add(this._GroupBox1);
		this._Panel3.Location = new System.Drawing.Point(406, 8);
		this._Panel3.Name = "Panel3";
		this._Panel3.Size = new System.Drawing.Size(405, 486);
		this._Panel3.TabIndex = 28;
		this._GroupBox1.Controls.Add(this._btnRegister);
		this._GroupBox1.Controls.Add(this._Label17);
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
		this._GroupBox1.Controls.Add(this._RbtnYearly);
		this._GroupBox1.Controls.Add(this._RbtnMonthly);
		this._GroupBox1.Controls.Add(this._lblTimeCode);
		this._GroupBox1.Controls.Add(this._Label5);
		this._GroupBox1.Controls.Add(this._btnCopy);
		this._GroupBox1.Controls.Add(this._txtEmail);
		this._GroupBox1.Controls.Add(this._Label6);
		this._GroupBox1.Controls.Add(this._lblAuthored);
		this._GroupBox1.Controls.Add(this._txtSceneText);
		this._GroupBox1.Controls.Add(this._rtbEmailContent);
		this._GroupBox1.Location = new System.Drawing.Point(8, 8);
		this._GroupBox1.Name = "GroupBox1";
		this._GroupBox1.Size = new System.Drawing.Size(394, 252);
		this._GroupBox1.TabIndex = 2;
		this._GroupBox1.TabStop = false;
		this._GroupBox1.Text = "序列号申请";
		this._btnRegister.Location = new System.Drawing.Point(338, 223);
		this._btnRegister.Name = "btnRegister";
		this._btnRegister.Size = new System.Drawing.Size(52, 23);
		this._btnRegister.TabIndex = 53;
		this._btnRegister.Text = "申请";
		this._btnRegister.UseVisualStyleBackColor = true;
		this._Label17.AutoSize = true;
		this._Label17.Location = new System.Drawing.Point(6, 228);
		this._Label17.Name = "Label17";
		this._Label17.Size = new System.Drawing.Size(65, 12);
		this._Label17.TabIndex = 52;
		this._Label17.Text = "申请会员：";
		this._Label17.Visible = false;
		this._chkCNEN.AutoSize = true;
		this._chkCNEN.Location = new System.Drawing.Point(292, 111);
		this._chkCNEN.Name = "chkCNEN";
		this._chkCNEN.Size = new System.Drawing.Size(60, 16);
		this._chkCNEN.TabIndex = 51;
		this._chkCNEN.Text = "中英文";
		this._chkCNEN.UseVisualStyleBackColor = true;
		this._chkWritor.AutoSize = true;
		this._chkWritor.Location = new System.Drawing.Point(292, 180);
		this._chkWritor.Name = "chkWritor";
		this._chkWritor.Size = new System.Drawing.Size(72, 16);
		this._chkWritor.TabIndex = 50;
		this._chkWritor.Text = "科研写作";
		this._chkWritor.UseVisualStyleBackColor = true;
		this._chkBookEditor.AutoSize = true;
		this._chkBookEditor.Location = new System.Drawing.Point(187, 181);
		this._chkBookEditor.Name = "chkBookEditor";
		this._chkBookEditor.Size = new System.Drawing.Size(72, 16);
		this._chkBookEditor.TabIndex = 49;
		this._chkBookEditor.Text = "图书编校";
		this._chkBookEditor.UseVisualStyleBackColor = true;
		this._chkJournalEditor.AutoSize = true;
		this._chkJournalEditor.Location = new System.Drawing.Point(82, 181);
		this._chkJournalEditor.Name = "chkJournalEditor";
		this._chkJournalEditor.Size = new System.Drawing.Size(72, 16);
		this._chkJournalEditor.TabIndex = 48;
		this._chkJournalEditor.Text = "期刊编校";
		this._chkJournalEditor.UseVisualStyleBackColor = true;
		this._chkEngneer.AutoSize = true;
		this._chkEngneer.Location = new System.Drawing.Point(82, 151);
		this._chkEngneer.Name = "chkEngneer";
		this._chkEngneer.Size = new System.Drawing.Size(48, 16);
		this._chkEngneer.TabIndex = 47;
		this._chkEngneer.Text = "工程";
		this._chkEngneer.UseVisualStyleBackColor = true;
		this._chkMedi.AutoSize = true;
		this._chkMedi.Location = new System.Drawing.Point(292, 151);
		this._chkMedi.Name = "chkMedi";
		this._chkMedi.Size = new System.Drawing.Size(48, 16);
		this._chkMedi.TabIndex = 46;
		this._chkMedi.Text = "医药";
		this._chkMedi.UseVisualStyleBackColor = true;
		this._chkMix.AutoSize = true;
		this._chkMix.Location = new System.Drawing.Point(292, 135);
		this._chkMix.Name = "chkMix";
		this._chkMix.Size = new System.Drawing.Size(48, 16);
		this._chkMix.TabIndex = 45;
		this._chkMix.Text = "文理";
		this._chkMix.UseVisualStyleBackColor = true;
		this._chkAgriculture.AutoSize = true;
		this._chkAgriculture.Location = new System.Drawing.Point(187, 151);
		this._chkAgriculture.Name = "chkAgriculture";
		this._chkAgriculture.Size = new System.Drawing.Size(48, 16);
		this._chkAgriculture.TabIndex = 44;
		this._chkAgriculture.Text = "农业";
		this._chkAgriculture.UseVisualStyleBackColor = true;
		this._chkSSCI.AutoSize = true;
		this._chkSSCI.Location = new System.Drawing.Point(187, 135);
		this._chkSSCI.Name = "chkSSCI";
		this._chkSSCI.Size = new System.Drawing.Size(48, 16);
		this._chkSSCI.TabIndex = 43;
		this._chkSSCI.Text = "社科";
		this._chkSSCI.UseVisualStyleBackColor = true;
		this._chkSCI.AutoSize = true;
		this._chkSCI.Location = new System.Drawing.Point(82, 135);
		this._chkSCI.Name = "chkSCI";
		this._chkSCI.Size = new System.Drawing.Size(48, 16);
		this._chkSCI.TabIndex = 42;
		this._chkSCI.Text = "自科";
		this._chkSCI.UseVisualStyleBackColor = true;
		this._chkEN.AutoSize = true;
		this._chkEN.Location = new System.Drawing.Point(187, 111);
		this._chkEN.Name = "chkEN";
		this._chkEN.Size = new System.Drawing.Size(48, 16);
		this._chkEN.TabIndex = 41;
		this._chkEN.Text = "英文";
		this._chkEN.UseVisualStyleBackColor = true;
		this._chkCN.AutoSize = true;
		this._chkCN.Location = new System.Drawing.Point(82, 111);
		this._chkCN.Name = "chkCN";
		this._chkCN.Size = new System.Drawing.Size(48, 16);
		this._chkCN.TabIndex = 40;
		this._chkCN.Text = "中文";
		this._chkCN.UseVisualStyleBackColor = true;
		this._Label16.AutoSize = true;
		this._Label16.Location = new System.Drawing.Point(21, 115);
		this._Label16.Name = "Label16";
		this._Label16.Size = new System.Drawing.Size(65, 12);
		this._Label16.TabIndex = 37;
		this._Label16.Text = "语言文种：";
		this._Label15.AutoSize = true;
		this._Label15.Location = new System.Drawing.Point(21, 184);
		this._Label15.Name = "Label15";
		this._Label15.Size = new System.Drawing.Size(65, 12);
		this._Label15.TabIndex = 27;
		this._Label15.Text = "应用场景：";
		this._Label13.AutoSize = true;
		this._Label13.Location = new System.Drawing.Point(20, 137);
		this._Label13.Name = "Label13";
		this._Label13.Size = new System.Drawing.Size(65, 12);
		this._Label13.TabIndex = 21;
		this._Label13.Text = "学科分类：";
		this._txtAffiliation.Location = new System.Drawing.Point(82, 88);
		this._txtAffiliation.Name = "txtAffiliation";
		this._txtAffiliation.Size = new System.Drawing.Size(307, 21);
		this._txtAffiliation.TabIndex = 20;
		this._Label14.AutoSize = true;
		this._Label14.Location = new System.Drawing.Point(20, 92);
		this._Label14.Name = "Label14";
		this._Label14.Size = new System.Drawing.Size(65, 12);
		this._Label14.TabIndex = 19;
		this._Label14.Text = "单位名称：";
		this._txtSceneText.Location = new System.Drawing.Point(82, 199);
		this._txtSceneText.Name = "txtSceneText";
		this._txtSceneText.Size = new System.Drawing.Size(305, 21);
		this._txtSceneText.TabIndex = 54;
		this._GBox2.BackColor = System.Drawing.Color.Transparent;
		this._GBox2.Controls.Add(this._cbClearSN);
		this._GBox2.Controls.Add(this._lblAuthoringInfo);
		this._GBox2.Controls.Add(this._btnTanAI);
		this._GBox2.Controls.Add(this._CBoxTanAIapi);
		this._GBox2.Controls.Add(this._txtTanAPIkey);
		this._GBox2.Controls.Add(this._Label2);
		this._GBox2.Location = new System.Drawing.Point(8, 4);
		this._GBox2.Margin = new System.Windows.Forms.Padding(5);
		this._GBox2.Name = "GBox2";
		this._GBox2.Padding = new System.Windows.Forms.Padding(4);
		this._GBox2.Size = new System.Drawing.Size(382, 200);
		this._GBox2.TabIndex = 3;
		this._GBox2.TabStop = false;
		this._GBox2.Text = "春林智编SN序列号（新方式）";
		this._lblAuthoringInfo.AutoSize = true;
		this._lblAuthoringInfo.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this._lblAuthoringInfo.Location = new System.Drawing.Point(12, 65);
		this._lblAuthoringInfo.Name = "lblAuthoringInfo";
		this._lblAuthoringInfo.Size = new System.Drawing.Size(65, 12);
		this._lblAuthoringInfo.TabIndex = 4;
		this._lblAuthoringInfo.Text = "授权信息：";
		this._btnTanAI.Enabled = false;
		this._btnTanAI.Location = new System.Drawing.Point(308, 17);
		this._btnTanAI.Name = "btnTanAI";
		this._btnTanAI.Size = new System.Drawing.Size(56, 23);
		this._btnTanAI.TabIndex = 2;
		this._btnTanAI.Text = "更新";
		this._btnTanAI.UseVisualStyleBackColor = true;
		this._CBoxTanAIapi.AutoSize = true;
		this._CBoxTanAIapi.Location = new System.Drawing.Point(260, 19);
		this._CBoxTanAIapi.Name = "CBoxTanAIapi";
		this._CBoxTanAIapi.Size = new System.Drawing.Size(48, 16);
		this._CBoxTanAIapi.TabIndex = 2;
		this._CBoxTanAIapi.Text = "修改";
		this._CBoxTanAIapi.UseVisualStyleBackColor = true;
		this._txtTanAPIkey.Enabled = false;
		this._txtTanAPIkey.Location = new System.Drawing.Point(7, 41);
		this._txtTanAPIkey.Name = "txtTanAPIkey";
		this._txtTanAPIkey.Size = new System.Drawing.Size(357, 21);
		this._txtTanAPIkey.TabIndex = 1;
		this._Label2.AutoSize = true;
		this._Label2.Location = new System.Drawing.Point(7, 23);
		this._Label2.Name = "Label2";
		this._Label2.Size = new System.Drawing.Size(101, 12);
		this._Label2.TabIndex = 0;
		this._Label2.Text = "您的春林智编SN号";
		this._Panel4.BackColor = System.Drawing.Color.White;
		this._Panel4.Controls.Add(this._GBox2);
		this._Panel4.Location = new System.Drawing.Point(6, 287);
		this._Panel4.Name = "Panel4";
		this._Panel4.Size = new System.Drawing.Size(395, 207);
		this._Panel4.TabIndex = 29;
		this._GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this._GroupBox3.Controls.Add(this._GroupBox2);
		this._GroupBox3.Controls.Add(this._btnSamples);
		this._GroupBox3.Controls.Add(this._rtbSamples);
		this._GroupBox3.Controls.Add(this._Label7);
		this._GroupBox3.Location = new System.Drawing.Point(883, 253);
		this._GroupBox3.Margin = new System.Windows.Forms.Padding(5);
		this._GroupBox3.Name = "GroupBox3";
		this._GroupBox3.Padding = new System.Windows.Forms.Padding(4);
		this._GroupBox3.Size = new System.Drawing.Size(384, 279);
		this._GroupBox3.TabIndex = 3;
		this._GroupBox3.TabStop = false;
		this._GroupBox3.Text = "补充案例（未启用）";
		this._btnSamples.Location = new System.Drawing.Point(321, 13);
		this._btnSamples.Name = "btnSamples";
		this._btnSamples.Size = new System.Drawing.Size(56, 23);
		this._btnSamples.TabIndex = 2;
		this._btnSamples.Text = "更新";
		this._btnSamples.UseVisualStyleBackColor = true;
		this._rtbSamples.Location = new System.Drawing.Point(7, 42);
		this._rtbSamples.Name = "rtbSamples";
		this._rtbSamples.Size = new System.Drawing.Size(370, 139);
		this._rtbSamples.TabIndex = 8;
		this._rtbSamples.Text = "1：【导致】→【引起】。理由：句中出现多个\"导致\"。\n";
		this._Label7.AutoSize = true;
		this._Label7.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this._Label7.Location = new System.Drawing.Point(7, 18);
		this._Label7.Name = "Label7";
		this._Label7.Size = new System.Drawing.Size(317, 12);
		this._Label7.TabIndex = 4;
		this._Label7.Text = "回车一行一个案例，案例宜少不宜多，过多AI能力会降低。";
		this._Panel5.BackColor = System.Drawing.Color.White;
		this._Panel5.Controls.Add(this._GroupBox4);
		this._Panel5.Location = new System.Drawing.Point(883, 137);
		this._Panel5.Name = "Panel5";
		this._Panel5.Size = new System.Drawing.Size(329, 108);
		this._Panel5.TabIndex = 30;
		this._GroupBox4.BackColor = System.Drawing.Color.Transparent;
		this._GroupBox4.Controls.Add(this._Label8);
		this._GroupBox4.Controls.Add(this._Button1);
		this._GroupBox4.Controls.Add(this._CheckBox1);
		this._GroupBox4.Controls.Add(this._TextBox1);
		this._GroupBox4.Controls.Add(this._Label9);
		this._GroupBox4.Location = new System.Drawing.Point(5, 8);
		this._GroupBox4.Margin = new System.Windows.Forms.Padding(5);
		this._GroupBox4.Name = "GroupBox4";
		this._GroupBox4.Padding = new System.Windows.Forms.Padding(4);
		this._GroupBox4.Size = new System.Drawing.Size(315, 82);
		this._GroupBox4.TabIndex = 3;
		this._GroupBox4.TabStop = false;
		this._GroupBox4.Text = "个性化设置";
		this._Label8.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
		this._Label8.Location = new System.Drawing.Point(12, 65);
		this._Label8.Name = "Label8";
		this._Label8.Size = new System.Drawing.Size(296, 16);
		this._Label8.TabIndex = 4;
		this._Label8.Text = "注：接入开发者服务器API，用于软件升级通知。";
		this._Button1.Enabled = false;
		this._Button1.Location = new System.Drawing.Point(254, 17);
		this._Button1.Name = "Button1";
		this._Button1.Size = new System.Drawing.Size(56, 23);
		this._Button1.TabIndex = 2;
		this._Button1.Text = "更新";
		this._Button1.UseVisualStyleBackColor = true;
		this._CheckBox1.AutoSize = true;
		this._CheckBox1.Location = new System.Drawing.Point(201, 22);
		this._CheckBox1.Name = "CheckBox1";
		this._CheckBox1.Size = new System.Drawing.Size(48, 16);
		this._CheckBox1.TabIndex = 2;
		this._CheckBox1.Text = "修改";
		this._CheckBox1.UseVisualStyleBackColor = true;
		this._TextBox1.Enabled = false;
		this._TextBox1.Location = new System.Drawing.Point(7, 41);
		this._TextBox1.Name = "TextBox1";
		this._TextBox1.Size = new System.Drawing.Size(302, 21);
		this._TextBox1.TabIndex = 1;
		this._Label9.AutoSize = true;
		this._Label9.Location = new System.Drawing.Point(7, 18);
		this._Label9.Name = "Label9";
		this._Label9.Size = new System.Drawing.Size(53, 12);
		this._Label9.TabIndex = 0;
		this._Label9.Text = "AI框字体";
		this._StatusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._ToolStripStatusLabel1, this._lblStatus });
		this._StatusStrip1.Location = new System.Drawing.Point(0, 498);
		this._StatusStrip1.Name = "StatusStrip1";
		this._StatusStrip1.Size = new System.Drawing.Size(813, 22);
		this._StatusStrip1.TabIndex = 31;
		this._StatusStrip1.Text = "StatusStrip1";
		this._ToolStripStatusLabel1.Name = "ToolStripStatusLabel1";
		this._ToolStripStatusLabel1.Size = new System.Drawing.Size(44, 17);
		this._ToolStripStatusLabel1.Text = "状态：";
		this._lblStatus.Name = "lblStatus";
		this._lblStatus.Size = new System.Drawing.Size(17, 17);
		this._lblStatus.Text = "...";
		this._cbClearSN.AutoSize = true;
		this._cbClearSN.Location = new System.Drawing.Point(158, 19);
		this._cbClearSN.Name = "cbClearSN";
		this._cbClearSN.Size = new System.Drawing.Size(96, 16);
		this._cbClearSN.TabIndex = 5;
		this._cbClearSN.Text = "清除旧序列号";
		this._cbClearSN.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 12f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		base.ClientSize = new System.Drawing.Size(813, 520);
		base.Controls.Add(this._GroupBox3);
		base.Controls.Add(this._StatusStrip1);
		base.Controls.Add(this._Panel5);
		base.Controls.Add(this._Panel4);
		base.Controls.Add(this._Panel1);
		base.Controls.Add(this._lblClose);
		base.Controls.Add(this._Panel3);
		base.Name = "Form2";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "设置";
		this._GroupBox2.ResumeLayout(false);
		this._GroupBox2.PerformLayout();
		this._Panel1.ResumeLayout(false);
		this._GBox1.ResumeLayout(false);
		this._GBox1.PerformLayout();
		this._Panel3.ResumeLayout(false);
		this._GroupBox1.ResumeLayout(false);
		this._GroupBox1.PerformLayout();
		this._GBox2.ResumeLayout(false);
		this._GBox2.PerformLayout();
		this._Panel4.ResumeLayout(false);
		this._GroupBox3.ResumeLayout(false);
		this._GroupBox3.PerformLayout();
		this._Panel5.ResumeLayout(false);
		this._GroupBox4.ResumeLayout(false);
		this._GroupBox4.PerformLayout();
		this._StatusStrip1.ResumeLayout(false);
		this._StatusStrip1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
