using System;
using System.Runtime.CompilerServices;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace ChunlinAIEditV170;

public partial class ChunlinAIEditor
{
	private IContainer components;
	internal virtual RichTextBox rtbSentence1
	{
		[CompilerGenerated]
		get
		{
			return _rtbSentence1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = rtbSentence1_TextChanged;
			RichTextBox richTextBox = _rtbSentence1;
			if (richTextBox != null)
			{
				richTextBox.TextChanged -= value2;
			}
			_rtbSentence1 = value;
			richTextBox = _rtbSentence1;
			if (richTextBox != null)
			{
				richTextBox.TextChanged += value2;
			}
		}
	}

	internal virtual RichTextBox rtbReplace1
	{
		[CompilerGenerated]
		get
		{
			return _rtbReplace1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			KeyEventHandler value2 = rtbReplace1_KeyDown;
			EventHandler value3 = rtbReplace1_MouseHover;
			RichTextBox richTextBox = _rtbReplace1;
			if (richTextBox != null)
			{
				richTextBox.KeyDown -= value2;
				richTextBox.MouseHover -= value3;
			}
			_rtbReplace1 = value;
			richTextBox = _rtbReplace1;
			if (richTextBox != null)
			{
				richTextBox.KeyDown += value2;
				richTextBox.MouseHover += value3;
			}
		}
	}

	internal virtual RichTextBox rtbNote1
	{
		[CompilerGenerated]
		get
		{
			return _rtbNote1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = rtbNote1_DoubleClick;
			EventHandler value3 = rtbNote1_Click;
			RichTextBox richTextBox = _rtbNote1;
			if (richTextBox != null)
			{
				richTextBox.DoubleClick -= value2;
				richTextBox.Click -= value3;
			}
			_rtbNote1 = value;
			richTextBox = _rtbNote1;
			if (richTextBox != null)
			{
				richTextBox.DoubleClick += value2;
				richTextBox.Click += value3;
			}
		}
	}

	protected virtual Button btnProof
	{
		[CompilerGenerated]
		get
		{
			return _btnProof;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnProof_MouseHover;
			EventHandler value3 = btnProof_Click;
			Button button = _btnProof;
			if (button != null)
			{
				button.MouseHover -= value2;
				button.Click -= value3;
			}
			_btnProof = value;
			button = _btnProof;
			if (button != null)
			{
				button.MouseHover += value2;
				button.Click += value3;
			}
		}
	}

	internal virtual PictureBox PicLogo
	{
		[CompilerGenerated]
		get
		{
			return _PicLogo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = PicLogo_MouseDown;
			MouseEventHandler value3 = PicLogo_MouseMove;
			MouseEventHandler value4 = PicLogo_MouseUp;
			EventHandler value5 = PicLogo_MouseHover;
			EventHandler value6 = PicLogo_Click;
			PictureBox pictureBox = _PicLogo;
			if (pictureBox != null)
			{
				pictureBox.MouseDown -= value2;
				pictureBox.MouseMove -= value3;
				pictureBox.MouseUp -= value4;
				pictureBox.MouseHover -= value5;
				pictureBox.Click -= value6;
			}
			_PicLogo = value;
			pictureBox = _PicLogo;
			if (pictureBox != null)
			{
				pictureBox.MouseDown += value2;
				pictureBox.MouseMove += value3;
				pictureBox.MouseUp += value4;
				pictureBox.MouseHover += value5;
				pictureBox.Click += value6;
			}
		}
	}

	internal virtual RichTextBox rtbAImsgs
	{
		[CompilerGenerated]
		get
		{
			return _rtbAImsgs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtbAImsgs = value;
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
			MouseEventHandler value2 = Panel1_MouseDown;
			Panel panel = _Panel1;
			if (panel != null)
			{
				panel.MouseDown -= value2;
			}
			_Panel1 = value;
			panel = _Panel1;
			if (panel != null)
			{
				panel.MouseDown += value2;
			}
		}
	}

	protected virtual Button btnReviseFromCursor
	{
		[CompilerGenerated]
		get
		{
			return _btnReviseFromCursor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReviseFromCursor_Click;
			EventHandler value3 = btnReviseFromCursor_MouseHover;
			Button button = _btnReviseFromCursor;
			if (button != null)
			{
				button.Click -= value2;
				button.MouseHover -= value3;
			}
			_btnReviseFromCursor = value;
			button = _btnReviseFromCursor;
			if (button != null)
			{
				button.Click += value2;
				button.MouseHover += value3;
			}
		}
	}

	protected virtual Button btnDeepSeek1
	{
		[CompilerGenerated]
		get
		{
			return _btnDeepSeek1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnDeepSeek1_MouseHover;
			MouseEventHandler value3 = btnDeepSeek1_MouseMove;
			EventHandler value4 = btnDeepSeek1_Click;
			Button button = _btnDeepSeek1;
			if (button != null)
			{
				button.MouseHover -= value2;
				button.MouseMove -= value3;
				button.Click -= value4;
			}
			_btnDeepSeek1 = value;
			button = _btnDeepSeek1;
			if (button != null)
			{
				button.MouseHover += value2;
				button.MouseMove += value3;
				button.Click += value4;
			}
		}
	}

	protected virtual Button btnPasteToDoc
	{
		[CompilerGenerated]
		get
		{
			return _btnPasteToDoc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPasteToWps_MouseHover;
			MouseEventHandler value3 = btnPasteToWps_MouseMove;
			EventHandler value4 = btnPasteToDoc_Click;
			Button button = _btnPasteToDoc;
			if (button != null)
			{
				button.MouseHover -= value2;
				button.MouseMove -= value3;
				button.Click -= value4;
			}
			_btnPasteToDoc = value;
			button = _btnPasteToDoc;
			if (button != null)
			{
				button.MouseHover += value2;
				button.MouseMove += value3;
				button.Click += value4;
			}
		}
	}

	protected virtual Button btnSkip
	{
		[CompilerGenerated]
		get
		{
			return _btnSkip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSkip_Click;
			EventHandler value3 = btnSkip_MouseHover;
			MouseEventHandler value4 = btnSkip_MouseMove;
			Button button = _btnSkip;
			if (button != null)
			{
				button.Click -= value2;
				button.MouseHover -= value3;
				button.MouseMove -= value4;
			}
			_btnSkip = value;
			button = _btnSkip;
			if (button != null)
			{
				button.Click += value2;
				button.MouseHover += value3;
				button.MouseMove += value4;
			}
		}
	}

	internal virtual WebBrowser WebTime
	{
		[CompilerGenerated]
		get
		{
			return _WebTime;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			WebBrowserDocumentCompletedEventHandler value2 = WebTime_DocumentCompleted;
			WebBrowser webBrowser = _WebTime;
			if (webBrowser != null)
			{
				webBrowser.DocumentCompleted -= value2;
			}
			_WebTime = value;
			webBrowser = _WebTime;
			if (webBrowser != null)
			{
				webBrowser.DocumentCompleted += value2;
			}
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

	internal virtual Label lblmin
	{
		[CompilerGenerated]
		get
		{
			return _lblmin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblmin_Click;
			EventHandler value3 = lblmin_MouseHover;
			EventHandler value4 = lblmin_MouseLeave;
			Label label = _lblmin;
			if (label != null)
			{
				label.Click -= value2;
				label.MouseHover -= value3;
				label.MouseLeave -= value4;
			}
			_lblmin = value;
			label = _lblmin;
			if (label != null)
			{
				label.Click += value2;
				label.MouseHover += value3;
				label.MouseLeave += value4;
			}
		}
	}

	internal virtual Label lblTitleCN
	{
		[CompilerGenerated]
		get
		{
			return _lblTitleCN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = lblTitleCN_MouseDown;
			EventHandler value3 = lblTitleCN_MouseHover;
			MouseEventHandler value4 = lblTitleCN_MouseMove;
			MouseEventHandler value5 = lblTitleCN_MouseUp;
			Label label = _lblTitleCN;
			if (label != null)
			{
				label.MouseDown -= value2;
				label.MouseHover -= value3;
				label.MouseMove -= value4;
				label.MouseUp -= value5;
			}
			_lblTitleCN = value;
			label = _lblTitleCN;
			if (label != null)
			{
				label.MouseDown += value2;
				label.MouseHover += value3;
				label.MouseMove += value4;
				label.MouseUp += value5;
			}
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
			MouseEventHandler value2 = Label1_MouseDown;
			MouseEventHandler value3 = Label1_MouseMove;
			MouseEventHandler value4 = Label1_MouseUp;
			Label label = _Label1;
			if (label != null)
			{
				label.MouseDown -= value2;
				label.MouseMove -= value3;
				label.MouseUp -= value4;
			}
			_Label1 = value;
			label = _Label1;
			if (label != null)
			{
				label.MouseDown += value2;
				label.MouseMove += value3;
				label.MouseUp += value4;
			}
		}
	}

	internal virtual Label lblTitleEN
	{
		[CompilerGenerated]
		get
		{
			return _lblTitleEN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = lblTitleEN_MouseDown;
			EventHandler value3 = lblTitleEN_MouseHover;
			MouseEventHandler value4 = lblTitleEN_MouseMove;
			MouseEventHandler value5 = lblTitleEN_MouseUp;
			Label label = _lblTitleEN;
			if (label != null)
			{
				label.MouseDown -= value2;
				label.MouseHover -= value3;
				label.MouseMove -= value4;
				label.MouseUp -= value5;
			}
			_lblTitleEN = value;
			label = _lblTitleEN;
			if (label != null)
			{
				label.MouseDown += value2;
				label.MouseHover += value3;
				label.MouseMove += value4;
				label.MouseUp += value5;
			}
		}
	}

	internal virtual Label lblSetting
	{
		[CompilerGenerated]
		get
		{
			return _lblSetting;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblSetting_Click;
			EventHandler value3 = lblSetting_MouseHover;
			EventHandler value4 = lblSetting_MouseLeave;
			Label label = _lblSetting;
			if (label != null)
			{
				label.Click -= value2;
				label.MouseHover -= value3;
				label.MouseLeave -= value4;
			}
			_lblSetting = value;
			label = _lblSetting;
			if (label != null)
			{
				label.Click += value2;
				label.MouseHover += value3;
				label.MouseLeave += value4;
			}
		}
	}

	internal virtual Label lblAbout
	{
		[CompilerGenerated]
		get
		{
			return _lblAbout;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblAbout_Click;
			EventHandler value3 = lblAbout_MouseHover;
			EventHandler value4 = lblAbout_MouseLeave;
			Label label = _lblAbout;
			if (label != null)
			{
				label.Click -= value2;
				label.MouseHover -= value3;
				label.MouseLeave -= value4;
			}
			_lblAbout = value;
			label = _lblAbout;
			if (label != null)
			{
				label.Click += value2;
				label.MouseHover += value3;
				label.MouseLeave += value4;
			}
		}
	}

	internal virtual Label lblRoleToggle
	{
		[CompilerGenerated]
		get
		{
			return _lblRoleToggle;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblRoleToggle_Click;
			EventHandler value3 = lblRoleToggle_MouseHover;
			EventHandler value4 = lblRoleToggle_MouseLeave;
			Label label = _lblRoleToggle;
			if (label != null)
			{
				label.Click -= value2;
				label.MouseHover -= value3;
				label.MouseLeave -= value4;
			}
			_lblRoleToggle = value;
			label = _lblRoleToggle;
			if (label != null)
			{
				label.Click += value2;
				label.MouseHover += value3;
				label.MouseLeave += value4;
			}
		}
	}

	internal virtual CheckBox ckbMinToMax
	{
		[CompilerGenerated]
		get
		{
			return _ckbMinToMax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ckbMinToMax_Click;
			CheckBox checkBox = _ckbMinToMax;
			if (checkBox != null)
			{
				checkBox.Click -= value2;
			}
			_ckbMinToMax = value;
			checkBox = _ckbMinToMax;
			if (checkBox != null)
			{
				checkBox.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer Timer1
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
			EventHandler value2 = Timer1_Tick;
			System.Windows.Forms.Timer timer = _Timer1;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_Timer1 = value;
			timer = _Timer1;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual Label lblFontSize
	{
		[CompilerGenerated]
		get
		{
			return _lblFontSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblFontSize_Click;
			EventHandler value3 = lblFontSize_MouseHover;
			Label label = _lblFontSize;
			if (label != null)
			{
				label.Click -= value2;
				label.MouseHover -= value3;
			}
			_lblFontSize = value;
			label = _lblFontSize;
			if (label != null)
			{
				label.Click += value2;
				label.MouseHover += value3;
			}
		}
	}

	internal virtual CheckBox CBoxNote
	{
		[CompilerGenerated]
		get
		{
			return _CBoxNote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_CBoxNote = value;
		}
	}

	internal virtual RichTextBox rtb1
	{
		[CompilerGenerated]
		get
		{
			return _rtb1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtb1 = value;
		}
	}

	internal virtual RichTextBox rtb2
	{
		[CompilerGenerated]
		get
		{
			return _rtb2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtb2 = value;
		}
	}

	internal virtual RichTextBox rtb3
	{
		[CompilerGenerated]
		get
		{
			return _rtb3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtb3 = value;
		}
	}

	internal virtual RichTextBox rtb4
	{
		[CompilerGenerated]
		get
		{
			return _rtb4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtb4 = value;
		}
	}

	internal virtual RichTextBox rtb5
	{
		[CompilerGenerated]
		get
		{
			return _rtb5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtb5 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[CompilerGenerated]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = Panel2_MouseDown;
			MouseEventHandler value3 = Panel2_MouseMove;
			EventHandler value4 = Panel2_MouseHover;
			MouseEventHandler value5 = Panel2_MouseUp;
			Panel panel = _Panel2;
			if (panel != null)
			{
				panel.MouseDown -= value2;
				panel.MouseMove -= value3;
				panel.MouseHover -= value4;
				panel.MouseUp -= value5;
			}
			_Panel2 = value;
			panel = _Panel2;
			if (panel != null)
			{
				panel.MouseDown += value2;
				panel.MouseMove += value3;
				panel.MouseHover += value4;
				panel.MouseUp += value5;
			}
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

	internal virtual WebBrowser web1
	{
		[CompilerGenerated]
		get
		{
			return _web1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			WebBrowserDocumentCompletedEventHandler value2 = web1_DocumentCompleted;
			WebBrowser webBrowser = _web1;
			if (webBrowser != null)
			{
				webBrowser.DocumentCompleted -= value2;
			}
			_web1 = value;
			webBrowser = _web1;
			if (webBrowser != null)
			{
				webBrowser.DocumentCompleted += value2;
			}
		}
	}

	protected virtual Button btnSaveWebPage
	{
		[CompilerGenerated]
		get
		{
			return _btnSaveWebPage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSaveWebPage_Click;
			Button button = _btnSaveWebPage;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSaveWebPage = value;
			button = _btnSaveWebPage;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Label lblProgress
	{
		[CompilerGenerated]
		get
		{
			return _lblProgress;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_lblProgress = value;
		}
	}

	internal virtual System.Windows.Forms.Timer TimerMonitor
	{
		[CompilerGenerated]
		get
		{
			return _TimerMonitor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = TimerMonitor_Tick;
			System.Windows.Forms.Timer timer = _TimerMonitor;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_TimerMonitor = value;
			timer = _TimerMonitor;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	internal virtual CheckBox chkManualInput
	{
		[CompilerGenerated]
		get
		{
			return _chkManualInput;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkManualInput_CheckedChanged;
			CheckBox checkBox = _chkManualInput;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkManualInput = value;
			checkBox = _chkManualInput;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	protected virtual Button btnPrevParagraph
	{
		[CompilerGenerated]
		get
		{
			return _btnPrevParagraph;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnPrevParagraph = value;
		}
	}

	protected virtual Button btnStart
	{
		[CompilerGenerated]
		get
		{
			return _btnStart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnStart_Click;
			Button button = _btnStart;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnStart = value;
			button = _btnStart;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnSend
	{
		[CompilerGenerated]
		get
		{
			return _btnSend;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnSend_Click;
			Button button = _btnSend;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnSend = value;
			button = _btnSend;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual RichTextBox rtbEditTemplate
	{
		[CompilerGenerated]
		get
		{
			return _rtbEditTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtbEditTemplate = value;
		}
	}

	internal virtual RichTextBox rtbReportTemplate
	{
		[CompilerGenerated]
		get
		{
			return _rtbReportTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtbReportTemplate = value;
		}
	}

	internal virtual RichTextBox rtbIndexTemplate
	{
		[CompilerGenerated]
		get
		{
			return _rtbIndexTemplate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_rtbIndexTemplate = value;
		}
	}

	protected virtual Button btnReplaceAll
	{
		[CompilerGenerated]
		get
		{
			return _btnReplaceAll;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnReplaceAll_Click;
			Button button = _btnReplaceAll;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnReplaceAll = value;
			button = _btnReplaceAll;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual CheckBox cboxAuto
	{
		[CompilerGenerated]
		get
		{
			return _cboxAuto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_cboxAuto = value;
		}
	}

	internal virtual CheckBox chkNote
	{
		[CompilerGenerated]
		get
		{
			return _chkNote;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkNote_CheckedChanged;
			CheckBox checkBox = _chkNote;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkNote = value;
			checkBox = _chkNote;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
		}
	}

	internal virtual Button btnNext
	{
		[CompilerGenerated]
		get
		{
			return _btnNext;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnNext_Click;
			Button button = _btnNext;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnNext = value;
			button = _btnNext;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button btnPrev
	{
		[CompilerGenerated]
		get
		{
			return _btnPrev;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnPrev_Click;
			Button button = _btnPrev;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnPrev = value;
			button = _btnPrev;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual CheckBox chkNotToReplace
	{
		[CompilerGenerated]
		get
		{
			return _chkNotToReplace;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = chkNotToReplace_CheckedChanged;
			CheckBox checkBox = _chkNotToReplace;
			if (checkBox != null)
			{
				checkBox.CheckedChanged -= value2;
			}
			_chkNotToReplace = value;
			checkBox = _chkNotToReplace;
			if (checkBox != null)
			{
				checkBox.CheckedChanged += value2;
			}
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

	internal virtual Label lblZoom
	{
		[CompilerGenerated]
		get
		{
			return _lblZoom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblZoom_Click;
			Label label = _lblZoom;
			if (label != null)
			{
				label.Click -= value2;
			}
			_lblZoom = value;
			label = _lblZoom;
			if (label != null)
			{
				label.Click += value2;
			}
		}
	}

	internal virtual Label lblUpdateNotify
	{
		[CompilerGenerated]
		get
		{
			return _lblUpdateNotify;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = lblUpdateNotify_Click;
			Label label = _lblUpdateNotify;
			if (label != null)
			{
				label.Click -= value2;
			}
			_lblUpdateNotify = value;
			label = _lblUpdateNotify;
			if (label != null)
			{
				label.Click += value2;
			}
		}
	}

	internal virtual System.Windows.Forms.Timer TimerNotifyFlash
	{
		[CompilerGenerated]
		get
		{
			return _TimerNotifyFlash;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = TimerNotifyFlash_Tick;
			System.Windows.Forms.Timer timer = _TimerNotifyFlash;
			if (timer != null)
			{
				timer.Tick -= value2;
			}
			_TimerNotifyFlash = value;
			timer = _TimerNotifyFlash;
			if (timer != null)
			{
				timer.Tick += value2;
			}
		}
	}

	protected virtual Button btnClear
	{
		[CompilerGenerated]
		get
		{
			return _btnClear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = btnClear_Click;
			Button button = _btnClear;
			if (button != null)
			{
				button.Click -= value2;
			}
			_btnClear = value;
			button = _btnClear;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	protected virtual Button btnReplace
	{
		[CompilerGenerated]
		get
		{
			return _btnReplace;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_btnReplace = value;
		}
	}

	protected virtual MenuStrip menuStrip
	{
		[CompilerGenerated]
		get
		{
			return _menuStrip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			MouseEventHandler value2 = menuStrip_MouseMove;
			MouseEventHandler value3 = menuStrip_MouseDown;
			MouseEventHandler value4 = menuStrip_MouseUp;
			MenuStrip menuStrip = _menuStrip;
			if (menuStrip != null)
			{
				menuStrip.MouseMove -= value2;
				menuStrip.MouseDown -= value3;
				menuStrip.MouseUp -= value4;
			}
			_menuStrip = value;
			menuStrip = _menuStrip;
			if (menuStrip != null)
			{
				menuStrip.MouseMove += value2;
				menuStrip.MouseDown += value3;
				menuStrip.MouseUp += value4;
			}
		}
	}

	protected virtual ToolStripMenuItem fileMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _fileMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_fileMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem openWpsMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _openWpsMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_openWpsMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem settingsMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _settingsMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_settingsMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem apiSettingsMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _apiSettingsMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_apiSettingsMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem promptSettingsMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _promptSettingsMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_promptSettingsMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem loginSettingsMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _loginSettingsMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_loginSettingsMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem myMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _myMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_myMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem helpMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _helpMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_helpMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem aboutMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _aboutMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_aboutMenuItem = value;
		}
	}

	protected virtual ToolStripMenuItem feedbackMenuItem
	{
		[CompilerGenerated]
		get
		{
			return _feedbackMenuItem;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			_feedbackMenuItem = value;
		}
	}

	[DebuggerNonUserCode]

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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChunlinAIEditV170.ChunlinAIEditor));
		this.rtbSentence1 = new System.Windows.Forms.RichTextBox();
		this.rtbReplace1 = new System.Windows.Forms.RichTextBox();
		this.rtbNote1 = new System.Windows.Forms.RichTextBox();
		this.rtbAImsgs = new System.Windows.Forms.RichTextBox();
		this.Panel1 = new System.Windows.Forms.Panel();
		this.CBoxNote = new System.Windows.Forms.CheckBox();
		this.ckbMinToMax = new System.Windows.Forms.CheckBox();
		this.btnReviseFromCursor = new System.Windows.Forms.Button();
		this.btnDeepSeek1 = new System.Windows.Forms.Button();
		this.btnProof = new System.Windows.Forms.Button();
		this.btnPasteToDoc = new System.Windows.Forms.Button();
		this.btnSkip = new System.Windows.Forms.Button();
		this.WebTime = new System.Windows.Forms.WebBrowser();
		this.lblClose = new System.Windows.Forms.Label();
		this.ToolTip1 = new System.Windows.Forms.ToolTip(this.components);
		this.btnSaveWebPage = new System.Windows.Forms.Button();
		this.lblmin = new System.Windows.Forms.Label();
		this.lblTitleCN = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.lblTitleEN = new System.Windows.Forms.Label();
		this.lblSetting = new System.Windows.Forms.Label();
		this.lblAbout = new System.Windows.Forms.Label();
		this.lblRoleToggle = new System.Windows.Forms.Label();
		this.Timer1 = new System.Windows.Forms.Timer(this.components);
		this.lblFontSize = new System.Windows.Forms.Label();
		this.rtb1 = new System.Windows.Forms.RichTextBox();
		this.rtb2 = new System.Windows.Forms.RichTextBox();
		this.rtb3 = new System.Windows.Forms.RichTextBox();
		this.rtb4 = new System.Windows.Forms.RichTextBox();
		this.rtb5 = new System.Windows.Forms.RichTextBox();
		this.Panel2 = new System.Windows.Forms.Panel();
		this.btnClear = new System.Windows.Forms.Button();
		this.lblUpdateNotify = new System.Windows.Forms.Label();
		this.lblZoom = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.btnReplaceAll = new System.Windows.Forms.Button();
		this.cboxAuto = new System.Windows.Forms.CheckBox();
		this.chkNote = new System.Windows.Forms.CheckBox();
		this.btnNext = new System.Windows.Forms.Button();
		this.btnPrev = new System.Windows.Forms.Button();
		this.chkNotToReplace = new System.Windows.Forms.CheckBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.lblProgress = new System.Windows.Forms.Label();
		this.web1 = new System.Windows.Forms.WebBrowser();
		this.PicLogo = new System.Windows.Forms.PictureBox();
		this.btnStart = new System.Windows.Forms.Button();
		this.chkManualInput = new System.Windows.Forms.CheckBox();
		this.btnSend = new System.Windows.Forms.Button();
		this.TimerMonitor = new System.Windows.Forms.Timer(this.components);
		this.btnPrevParagraph = new System.Windows.Forms.Button();
		this.rtbEditTemplate = new System.Windows.Forms.RichTextBox();
		this.rtbReportTemplate = new System.Windows.Forms.RichTextBox();
		this.rtbIndexTemplate = new System.Windows.Forms.RichTextBox();
		this.TimerNotifyFlash = new System.Windows.Forms.Timer(this.components);
		this._Panel1.SuspendLayout();
		this._Panel2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._PicLogo).BeginInit();
		base.SuspendLayout();
		resources.ApplyResources(this._rtbSentence1, "rtbSentence1");
		this._rtbSentence1.Name = "rtbSentence1";
		resources.ApplyResources(this._rtbReplace1, "rtbReplace1");
		this._rtbReplace1.Name = "rtbReplace1";
		this._rtbNote1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		resources.ApplyResources(this._rtbNote1, "rtbNote1");
		this._rtbNote1.Name = "rtbNote1";
		this._rtbAImsgs.BackColor = System.Drawing.Color.White;
		resources.ApplyResources(this._rtbAImsgs, "rtbAImsgs");
		this._rtbAImsgs.Name = "rtbAImsgs";
		this._Panel1.BackColor = System.Drawing.Color.Transparent;
		this._Panel1.Controls.Add(this._CBoxNote);
		this._Panel1.Controls.Add(this._ckbMinToMax);
		this._Panel1.Controls.Add(this._btnReviseFromCursor);
		this._Panel1.Controls.Add(this._btnDeepSeek1);
		this._Panel1.Controls.Add(this._btnProof);
		this._Panel1.Controls.Add(this._btnPasteToDoc);
		this._Panel1.Controls.Add(this._btnSkip);
		resources.ApplyResources(this._Panel1, "Panel1");
		this._Panel1.Name = "Panel1";
		resources.ApplyResources(this._CBoxNote, "CBoxNote");
		this._CBoxNote.Checked = true;
		this._CBoxNote.CheckState = System.Windows.Forms.CheckState.Checked;
		this._CBoxNote.Name = "CBoxNote";
		this._CBoxNote.UseVisualStyleBackColor = true;
		resources.ApplyResources(this._ckbMinToMax, "ckbMinToMax");
		this._ckbMinToMax.FlatAppearance.BorderSize = 0;
		this._ckbMinToMax.Name = "ckbMinToMax";
		this._ckbMinToMax.UseVisualStyleBackColor = true;
		this._btnReviseFromCursor.BackColor = System.Drawing.Color.White;
		this._btnReviseFromCursor.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnReviseFromCursor.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		resources.ApplyResources(this._btnReviseFromCursor, "btnReviseFromCursor");
		this._btnReviseFromCursor.ForeColor = System.Drawing.Color.Black;
		this._btnReviseFromCursor.Name = "btnReviseFromCursor";
		this._btnReviseFromCursor.UseVisualStyleBackColor = false;
		this._btnDeepSeek1.BackColor = System.Drawing.Color.White;
		this._btnDeepSeek1.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnDeepSeek1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		resources.ApplyResources(this._btnDeepSeek1, "btnDeepSeek1");
		this._btnDeepSeek1.ForeColor = System.Drawing.Color.Black;
		this._btnDeepSeek1.Name = "btnDeepSeek1";
		this._btnDeepSeek1.UseVisualStyleBackColor = false;
		this._btnProof.BackColor = System.Drawing.Color.White;
		this._btnProof.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnProof.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		resources.ApplyResources(this._btnProof, "btnProof");
		this._btnProof.ForeColor = System.Drawing.Color.Black;
		this._btnProof.Name = "btnProof";
		this._btnProof.UseVisualStyleBackColor = false;
		this._btnPasteToDoc.BackColor = System.Drawing.Color.White;
		resources.ApplyResources(this._btnPasteToDoc, "btnPasteToDoc");
		this._btnPasteToDoc.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnPasteToDoc.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		this._btnPasteToDoc.ForeColor = System.Drawing.Color.Black;
		this._btnPasteToDoc.Name = "btnPasteToDoc";
		this._btnPasteToDoc.UseVisualStyleBackColor = false;
		this._btnSkip.BackColor = System.Drawing.Color.White;
		this._btnSkip.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnSkip.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		resources.ApplyResources(this._btnSkip, "btnSkip");
		this._btnSkip.ForeColor = System.Drawing.Color.Black;
		this._btnSkip.Name = "btnSkip";
		this._btnSkip.UseVisualStyleBackColor = false;
		resources.ApplyResources(this._WebTime, "WebTime");
		this._WebTime.Name = "WebTime";
		this._WebTime.ScriptErrorsSuppressed = true;
		resources.ApplyResources(this._lblClose, "lblClose");
		this._lblClose.Name = "lblClose";
		this._btnSaveWebPage.BackColor = System.Drawing.Color.White;
		resources.ApplyResources(this._btnSaveWebPage, "btnSaveWebPage");
		this._btnSaveWebPage.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnSaveWebPage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		this._btnSaveWebPage.ForeColor = System.Drawing.Color.Black;
		this._btnSaveWebPage.Image = ChunlinAIEditV170.My.Resources.Resources.JT31;
		this._btnSaveWebPage.Name = "btnSaveWebPage";
		this._ToolTip1.SetToolTip(this._btnSaveWebPage, resources.GetString("btnSaveWebPage.ToolTip"));
		this._btnSaveWebPage.UseVisualStyleBackColor = false;
		resources.ApplyResources(this._lblmin, "lblmin");
		this._lblmin.Name = "lblmin";
		resources.ApplyResources(this._lblTitleCN, "lblTitleCN");
		this._lblTitleCN.BackColor = System.Drawing.Color.Transparent;
		this._lblTitleCN.ForeColor = System.Drawing.Color.DarkGreen;
		this._lblTitleCN.Name = "lblTitleCN";
		this._Label1.BackColor = System.Drawing.Color.LightSteelBlue;
		this._Label1.ForeColor = System.Drawing.SystemColors.ControlLight;
		resources.ApplyResources(this._Label1, "Label1");
		this._Label1.Name = "Label1";
		resources.ApplyResources(this._lblTitleEN, "lblTitleEN");
		this._lblTitleEN.BackColor = System.Drawing.Color.Transparent;
		this._lblTitleEN.ForeColor = System.Drawing.Color.DarkGreen;
		this._lblTitleEN.Name = "lblTitleEN";
		resources.ApplyResources(this._lblSetting, "lblSetting");
		this._lblSetting.Name = "lblSetting";
		resources.ApplyResources(this._lblAbout, "lblAbout");
		this._lblAbout.Name = "lblAbout";
		resources.ApplyResources(this._lblRoleToggle, "lblRoleToggle");
		this._lblRoleToggle.BackColor = System.Drawing.Color.Transparent;
		this._lblRoleToggle.Name = "lblRoleToggle";
		this._Timer1.Interval = 2000;
		resources.ApplyResources(this._lblFontSize, "lblFontSize");
		this._lblFontSize.BackColor = System.Drawing.Color.Transparent;
		this._lblFontSize.Name = "lblFontSize";
		this._rtb1.BackColor = System.Drawing.Color.White;
		resources.ApplyResources(this._rtb1, "rtb1");
		this._rtb1.Name = "rtb1";
		this._rtb2.BackColor = System.Drawing.Color.White;
		resources.ApplyResources(this._rtb2, "rtb2");
		this._rtb2.Name = "rtb2";
		this._rtb3.BackColor = System.Drawing.Color.White;
		resources.ApplyResources(this._rtb3, "rtb3");
		this._rtb3.Name = "rtb3";
		this._rtb4.BackColor = System.Drawing.Color.White;
		resources.ApplyResources(this._rtb4, "rtb4");
		this._rtb4.Name = "rtb4";
		this._rtb5.BackColor = System.Drawing.Color.White;
		resources.ApplyResources(this._rtb5, "rtb5");
		this._rtb5.Name = "rtb5";
		this._Panel2.BackColor = System.Drawing.Color.PowderBlue;
		this._Panel2.Controls.Add(this._btnClear);
		this._Panel2.Controls.Add(this._lblUpdateNotify);
		this._Panel2.Controls.Add(this._lblZoom);
		this._Panel2.Controls.Add(this._Label4);
		this._Panel2.Controls.Add(this._Label3);
		this._Panel2.Controls.Add(this._btnReplaceAll);
		this._Panel2.Controls.Add(this._cboxAuto);
		this._Panel2.Controls.Add(this._chkNote);
		this._Panel2.Controls.Add(this._btnNext);
		this._Panel2.Controls.Add(this._btnPrev);
		this._Panel2.Controls.Add(this._chkNotToReplace);
		this._Panel2.Controls.Add(this._Label2);
		this._Panel2.Controls.Add(this._rtbNote1);
		this._Panel2.Controls.Add(this._lblStatus);
		this._Panel2.Controls.Add(this._lblProgress);
		this._Panel2.Controls.Add(this._btnSaveWebPage);
		this._Panel2.Controls.Add(this._web1);
		this._Panel2.Controls.Add(this._lblClose);
		this._Panel2.Controls.Add(this._lblmin);
		this._Panel2.Controls.Add(this._lblSetting);
		this._Panel2.Controls.Add(this._lblRoleToggle);
		this._Panel2.Controls.Add(this._lblTitleEN);
		this._Panel2.Controls.Add(this._lblAbout);
		this._Panel2.Controls.Add(this._lblTitleCN);
		this._Panel2.Controls.Add(this._PicLogo);
		this._Panel2.Controls.Add(this._btnStart);
		this._Panel2.Controls.Add(this._chkManualInput);
		this._Panel2.Controls.Add(this._btnSend);
		this._Panel2.Cursor = System.Windows.Forms.Cursors.SizeAll;
		resources.ApplyResources(this._Panel2, "Panel2");
		this._Panel2.Name = "Panel2";
		this._btnClear.BackColor = System.Drawing.Color.BlanchedAlmond;
		this._btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btnClear.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnClear.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		resources.ApplyResources(this._btnClear, "btnClear");
		this._btnClear.ForeColor = System.Drawing.Color.Black;
		this._btnClear.Name = "btnClear";
		this._btnClear.UseVisualStyleBackColor = false;
		resources.ApplyResources(this._lblUpdateNotify, "lblUpdateNotify");
		this._lblUpdateNotify.BackColor = System.Drawing.Color.Transparent;
		this._lblUpdateNotify.Cursor = System.Windows.Forms.Cursors.Hand;
		this._lblUpdateNotify.ForeColor = System.Drawing.Color.Red;
		this._lblUpdateNotify.Name = "lblUpdateNotify";
		resources.ApplyResources(this._lblZoom, "lblZoom");
		this._lblZoom.BackColor = System.Drawing.Color.Transparent;
		this._lblZoom.Cursor = System.Windows.Forms.Cursors.Hand;
		this._lblZoom.Name = "lblZoom";
		resources.ApplyResources(this._Label4, "Label4");
		this._Label4.BackColor = System.Drawing.Color.Transparent;
		this._Label4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Label4.ForeColor = System.Drawing.Color.White;
		this._Label4.Name = "Label4";
		resources.ApplyResources(this._Label3, "Label3");
		this._Label3.BackColor = System.Drawing.Color.Transparent;
		this._Label3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Label3.ForeColor = System.Drawing.Color.White;
		this._Label3.Name = "Label3";
		this._btnReplaceAll.BackColor = System.Drawing.Color.Gold;
		this._btnReplaceAll.Cursor = System.Windows.Forms.Cursors.Hand;
		resources.ApplyResources(this._btnReplaceAll, "btnReplaceAll");
		this._btnReplaceAll.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnReplaceAll.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		this._btnReplaceAll.ForeColor = System.Drawing.Color.Black;
		this._btnReplaceAll.Name = "btnReplaceAll";
		this._btnReplaceAll.UseVisualStyleBackColor = false;
		resources.ApplyResources(this._cboxAuto, "cboxAuto");
		this._cboxAuto.Cursor = System.Windows.Forms.Cursors.Hand;
		this._cboxAuto.Name = "cboxAuto";
		this._cboxAuto.UseVisualStyleBackColor = true;
		resources.ApplyResources(this._chkNote, "chkNote");
		this._chkNote.Checked = true;
		this._chkNote.CheckState = System.Windows.Forms.CheckState.Checked;
		this._chkNote.Cursor = System.Windows.Forms.Cursors.Hand;
		this._chkNote.Name = "chkNote";
		this._chkNote.UseVisualStyleBackColor = true;
		this._btnNext.Cursor = System.Windows.Forms.Cursors.Hand;
		resources.ApplyResources(this._btnNext, "btnNext");
		this._btnNext.Name = "btnNext";
		this._btnNext.UseVisualStyleBackColor = true;
		this._btnPrev.Cursor = System.Windows.Forms.Cursors.Hand;
		resources.ApplyResources(this._btnPrev, "btnPrev");
		this._btnPrev.Name = "btnPrev";
		this._btnPrev.UseVisualStyleBackColor = true;
		resources.ApplyResources(this._chkNotToReplace, "chkNotToReplace");
		this._chkNotToReplace.BackColor = System.Drawing.Color.Transparent;
		this._chkNotToReplace.Cursor = System.Windows.Forms.Cursors.Hand;
		this._chkNotToReplace.Name = "chkNotToReplace";
		this._chkNotToReplace.UseVisualStyleBackColor = false;
		resources.ApplyResources(this._Label2, "Label2");
		this._Label2.BackColor = System.Drawing.Color.Transparent;
		this._Label2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._Label2.Name = "Label2";
		this._lblStatus.BackColor = System.Drawing.Color.White;
		this._lblStatus.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		resources.ApplyResources(this._lblStatus, "lblStatus");
		this._lblStatus.Name = "lblStatus";
		this._lblProgress.BackColor = System.Drawing.Color.Azure;
		resources.ApplyResources(this._lblProgress, "lblProgress");
		this._lblProgress.ForeColor = System.Drawing.SystemColors.MenuHighlight;
		this._lblProgress.Name = "lblProgress";
		resources.ApplyResources(this._web1, "web1");
		this._web1.Name = "web1";
		this._PicLogo.Image = ChunlinAIEditV170.My.Resources.Resources.logo;
		resources.ApplyResources(this._PicLogo, "PicLogo");
		this._PicLogo.Name = "PicLogo";
		this._PicLogo.TabStop = false;
		this._btnStart.BackColor = System.Drawing.Color.PaleGreen;
		this._btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btnStart.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnStart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		resources.ApplyResources(this._btnStart, "btnStart");
		this._btnStart.ForeColor = System.Drawing.Color.Black;
		this._btnStart.Name = "btnStart";
		this._btnStart.UseVisualStyleBackColor = false;
		resources.ApplyResources(this._chkManualInput, "chkManualInput");
		this._chkManualInput.Name = "chkManualInput";
		this._chkManualInput.UseVisualStyleBackColor = true;
		this._btnSend.BackColor = System.Drawing.Color.DeepSkyBlue;
		this._btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btnSend.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnSend.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		resources.ApplyResources(this._btnSend, "btnSend");
		this._btnSend.ForeColor = System.Drawing.Color.Black;
		this._btnSend.Name = "btnSend";
		this._btnSend.UseVisualStyleBackColor = false;
		this._TimerMonitor.Enabled = true;
		this._TimerMonitor.Interval = 3000;
		this._btnPrevParagraph.BackColor = System.Drawing.Color.White;
		this._btnPrevParagraph.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btnPrevParagraph.FlatAppearance.BorderColor = System.Drawing.Color.CornflowerBlue;
		this._btnPrevParagraph.FlatAppearance.MouseDownBackColor = System.Drawing.Color.LightBlue;
		resources.ApplyResources(this._btnPrevParagraph, "btnPrevParagraph");
		this._btnPrevParagraph.ForeColor = System.Drawing.Color.Black;
		this._btnPrevParagraph.Name = "btnPrevParagraph";
		this._btnPrevParagraph.UseVisualStyleBackColor = false;
		resources.ApplyResources(this._rtbEditTemplate, "rtbEditTemplate");
		this._rtbEditTemplate.Name = "rtbEditTemplate";
		resources.ApplyResources(this._rtbReportTemplate, "rtbReportTemplate");
		this._rtbReportTemplate.Name = "rtbReportTemplate";
		resources.ApplyResources(this._rtbIndexTemplate, "rtbIndexTemplate");
		this._rtbIndexTemplate.Name = "rtbIndexTemplate";
		this._TimerNotifyFlash.Interval = 500;
		resources.ApplyResources(this, "$this");
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.CornflowerBlue;
		base.Controls.Add(this._rtbIndexTemplate);
		base.Controls.Add(this._rtbReportTemplate);
		base.Controls.Add(this._rtbEditTemplate);
		base.Controls.Add(this._btnPrevParagraph);
		base.Controls.Add(this._rtb5);
		base.Controls.Add(this._Panel2);
		base.Controls.Add(this._rtb4);
		base.Controls.Add(this._rtbAImsgs);
		base.Controls.Add(this._rtb3);
		base.Controls.Add(this._lblFontSize);
		base.Controls.Add(this._rtb2);
		base.Controls.Add(this._Panel1);
		base.Controls.Add(this._rtb1);
		base.Controls.Add(this._rtbSentence1);
		base.Controls.Add(this._rtbReplace1);
		base.Controls.Add(this._WebTime);
		base.Controls.Add(this._Label1);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Name = "ChunlinAIEditor";
		base.TransparencyKey = System.Drawing.Color.CornflowerBlue;
		this._Panel1.ResumeLayout(false);
		this._Panel1.PerformLayout();
		this._Panel2.ResumeLayout(false);
		this._Panel2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._PicLogo).EndInit();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
