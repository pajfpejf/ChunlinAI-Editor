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

[DesignerGenerated]
public partial class ChunlinAIEditor : Form
{
	public class EditRecord
	{
		public string Original { get; set; }

		public string Modified { get; set; }

		public string Reason { get; set; }

		public string Decision { get; set; }

		public string Suggestion { get; set; }
	}

	private class DocumentSegment
	{
		public string Content;

		public string AIFeedback;
	}

	private struct ThemeColor
	{
		public Color FormBack;

		public Color PanelBack;

		public Color ForeColor;
	}


	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbSentence1")]
	private RichTextBox _rtbSentence1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbReplace1")]
	private RichTextBox _rtbReplace1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbNote1")]
	private RichTextBox _rtbNote1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnProof")]
	private Button _btnProof;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("PicLogo")]
	private PictureBox _PicLogo;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbAImsgs")]
	private RichTextBox _rtbAImsgs;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReviseFromCursor")]
	private Button _btnReviseFromCursor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnDeepSeek1")]
	private Button _btnDeepSeek1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnPasteToDoc")]
	private Button _btnPasteToDoc;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSkip")]
	private Button _btnSkip;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("WebTime")]
	private WebBrowser _WebTime;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblClose")]
	private Label _lblClose;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ToolTip1")]
	private ToolTip _ToolTip1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblmin")]
	private Label _lblmin;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblTitleCN")]
	private Label _lblTitleCN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblTitleEN")]
	private Label _lblTitleEN;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblSetting")]
	private Label _lblSetting;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblAbout")]
	private Label _lblAbout;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblRoleToggle")]
	private Label _lblRoleToggle;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ckbMinToMax")]
	private CheckBox _ckbMinToMax;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Timer1")]
	private System.Windows.Forms.Timer _Timer1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblFontSize")]
	private Label _lblFontSize;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("CBoxNote")]
	private CheckBox _CBoxNote;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtb1")]
	private RichTextBox _rtb1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtb2")]
	private RichTextBox _rtb2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtb3")]
	private RichTextBox _rtb3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtb4")]
	private RichTextBox _rtb4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtb5")]
	private RichTextBox _rtb5;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblStatus")]
	private Label _lblStatus;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("web1")]
	private WebBrowser _web1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSaveWebPage")]
	private Button _btnSaveWebPage;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblProgress")]
	private Label _lblProgress;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TimerMonitor")]
	private System.Windows.Forms.Timer _TimerMonitor;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkManualInput")]
	private CheckBox _chkManualInput;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnPrevParagraph")]
	private Button _btnPrevParagraph;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnStart")]
	private Button _btnStart;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnSend")]
	private Button _btnSend;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbEditTemplate")]
	private RichTextBox _rtbEditTemplate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbReportTemplate")]
	private RichTextBox _rtbReportTemplate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("rtbIndexTemplate")]
	private RichTextBox _rtbIndexTemplate;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReplaceAll")]
	private Button _btnReplaceAll;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboxAuto")]
	private CheckBox _cboxAuto;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkNote")]
	private CheckBox _chkNote;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnNext")]
	private Button _btnNext;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnPrev")]
	private Button _btnPrev;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkNotToReplace")]
	private CheckBox _chkNotToReplace;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblZoom")]
	private Label _lblZoom;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblUpdateNotify")]
	private Label _lblUpdateNotify;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("TimerNotifyFlash")]
	private System.Windows.Forms.Timer _TimerNotifyFlash;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnClear")]
	private Button _btnClear;

	private bool msgShown;

	private List<Dictionary<string, string>> messagesHistory;

	public Microsoft.Office.Interop.Word.Application app;

	private string logFilePath;

	private string declinedLogFilePath;

	private string appName;

	private string docxFilePath;

	private string chineseTitle;

	private string englishTitle;

	private string chineseAbstract;

	private string englishAbstract;

	private string chineseKeywords;

	private string englishKeywords;

	private string chineseClassificationNumber;

	private List<string> chartTitles;

	private List<string> sectionTitles;

	private bool isProofed;

	private float originalFontSize;


	private int FontSize;


	private int sel_txt_start;

	private int sel_txt_end;

	private bool isReference;

	private bool DocIsOpen;

	private int PiecesN;


	private int PiecesTotal;

	private List<string> articleSegments;

	private int currentBatch;



	private bool isEndofDoc;

	private int endOfDocumentCount;

	public int currentIndex;

	private List<Range> wordRanges;

	private string FirstLine;



	private long TaskTokenUsed;

	private long TaskDurationMs;

	private int TaskSegmentCalls;











	private string htmlTemplate;

	private string EditTemplate;

	private string IndexTemplate;


	private string originalDir;

	private string originalName;

	private string newFileName;

	private string newFullPath;



	private List<DocumentSegment> SegmentsList;

	private int currentSendIndex;

	private object wpsApp;

	private object currentDoc;

	private object currentSelection;


	private string tmpStr;

	private const int wdParagraph = 4;

	private const int wdCharacter = 1;

	private const int wdCollapseStart = 1;

	private const int wdCollapseEnd = 0;

	private const int wdMove = 0;


	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnReplace")]
	private Button _btnReplace;

	private readonly Dictionary<string, List<Tuple<int, int, string>>> chemicalRules;

	private readonly char[] chineseEndChars;

	private readonly char[] englishEndChars;

	private readonly char[] extraEndChars;

	private long sentenceStart;

	private long sentenceEnd;

	private IDataObject originalClipboardContent;

	private const int HWND_TOPMOST = -1;

	private const int SWP_NOMOVE = 2;

	private const int SWP_NOSIZE = 1;

	private const int SWP_NOACTIVATE = 16;

	private bool isDragging;

	private Point startPoint;

	private Point dragFormStart;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("menuStrip")]
	private MenuStrip _menuStrip;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("fileMenuItem")]
	private ToolStripMenuItem _fileMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("openWpsMenuItem")]
	private ToolStripMenuItem _openWpsMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("settingsMenuItem")]
	private ToolStripMenuItem _settingsMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("apiSettingsMenuItem")]
	private ToolStripMenuItem _apiSettingsMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("promptSettingsMenuItem")]
	private ToolStripMenuItem _promptSettingsMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("loginSettingsMenuItem")]
	private ToolStripMenuItem _loginSettingsMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("myMenuItem")]
	private ToolStripMenuItem _myMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("helpMenuItem")]
	private ToolStripMenuItem _helpMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("aboutMenuItem")]
	private ToolStripMenuItem _aboutMenuItem;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("feedbackMenuItem")]
	private ToolStripMenuItem _feedbackMenuItem;

	private readonly ThemeColor CNTheme;

	private readonly ThemeColor ENTheme;

	private readonly ThemeColor SSCITheme;

	private readonly ThemeColor ProofTheme;

	private int zoomPercentValue;

	private int originalFormWidthValue;

	private int originalFormHeightValue;

	private Dictionary<Control, Rectangle> originalControlsInfoDict;

	private Dictionary<Control, Font> originalFontsInfoDict;


	private string updateDownloadUrl;

	private int selectParagraphRecursionDepth;

	private int updateNotifyFlashCount;


	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, int uFlags);

	private void BeginDrag(MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			isDragging = true;
			startPoint = Cursor.Position;
			dragFormStart = Location;
		}
	}

	private void ContinueDrag()
	{
		if (isDragging)
		{
			Point current = Cursor.Position;
			Location = new Point(
				dragFormStart.X + (current.X - startPoint.X),
				dragFormStart.Y + (current.Y - startPoint.Y));
		}
	}

	private void EndDrag()
	{
		isDragging = false;
	}

	private void AttachDragHandlers(Control control)
	{
		if (control == null)
		{
			return;
		}
		control.MouseDown += (_, e) => BeginDrag(e);
		control.MouseMove += (_, _) => ContinueDrag();
		control.MouseUp += (_, _) => EndDrag();
	}

	private void ApplyTheme(ThemeColor theme)
	{
		BackColor = theme.FormBack;
		Label1.BackColor = theme.PanelBack;
		Panel1.BackColor = theme.PanelBack;
		Panel2.BackColor = theme.FormBack;
		rtbReplace1.ForeColor = theme.ForeColor;
		rtbNote1.ForeColor = theme.ForeColor;
		rtbAImsgs.ForeColor = theme.ForeColor;
		rtbSentence1.ForeColor = theme.ForeColor;
		lblTitleEN.ForeColor = theme.ForeColor;
		lblTitleCN.ForeColor = theme.ForeColor;
	}

	private void ToggleRole()
	{
		switch (GlobalVariables.CurrentRole)
		{
		case GlobalVariables.Role.CN:
			GlobalVariables.CurrentRole = GlobalVariables.Role.EN;
			lblRoleToggle.Text = "英";
			break;
		case GlobalVariables.Role.EN:
			GlobalVariables.CurrentRole = GlobalVariables.Role.SSCI;
			lblRoleToggle.Text = "社";
			break;
		case GlobalVariables.Role.SSCI:
			GlobalVariables.CurrentRole = GlobalVariables.Role.Proof;
			lblRoleToggle.Text = "校";
			break;
		case GlobalVariables.Role.Proof:
			GlobalVariables.CurrentRole = GlobalVariables.Role.CN;
			lblRoleToggle.Text = "中";
			break;
		}
		Interaction.SaveSetting("MyApp", "bin", "CurrentRole", GlobalVariables.CurrentRole.ToString());
		changeRole(GlobalVariables.CurrentRole.ToString());
		GlobalVariables.Samples = Conversions.ToString(MySettingsProperty.Settings["Samples"]);
		if (Operators.CompareString(GlobalVariables.Samples, "", TextCompare: false) != 0)
		{
			GlobalVariables.Samples = "\\n\\n##参考样例：\\n" + GlobalVariables.Samples;
		}
		GlobalVariables.systemPrompt = GetSystemPromptByRole() + GlobalVariables.Samples;
		InitializeSettings();
		UpdateStatus("当前角色已切换为：" + lblRoleToggle.Text);
	}

	private void ApplyRoundedCorners(Form form, int radius)
	{
		checked
		{
			if (form.Width < radius * 2 || form.Height < radius * 2)
			{
				return;
			}
			try
			{
				using GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddArc(0, 0, radius, radius, 180f, 90f);
				graphicsPath.AddArc(form.Width - radius - 1, 0, radius, radius, 270f, 90f);
				graphicsPath.AddArc(form.Width - radius - 1, form.Height - radius - 1, radius, radius, 0f, 90f);
				graphicsPath.AddArc(0, form.Height - radius - 1, radius, radius, 90f, 90f);
				graphicsPath.CloseFigure();
				form.Region = new Region(graphicsPath);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				form.Region = null;
			}
		}
	}

	public ChunlinAIEditor()
	{
		Load += ChunlinAIEditor_Load;
		FormClosing += ChunlinAIEditor_FormClosing;
		MouseDown += (_, e) => BeginDrag(e);
		MouseMove += (_, _) => ContinueDrag();
		MouseUp += (_, _) => EndDrag();
		KeyPreview = true;
		KeyDown += Chunlinaieditor_KeyDown;
		msgShown = false;
		messagesHistory = new List<Dictionary<string, string>>();
		chartTitles = new List<string>();
		sectionTitles = new List<string>();
		isProofed = false;
		isReference = false;
		DocIsOpen = false;
		PiecesN = 0;
		PiecesTotal = 0;
		articleSegments = new List<string>();
		currentBatch = 1;
		isEndofDoc = false;
		endOfDocumentCount = 0;
		currentIndex = 0;
		wordRanges = new List<Range>();
		FirstLine = "";
		TaskTokenUsed = 0L;
		TaskDurationMs = 0L;
		TaskSegmentCalls = 0;
		htmlTemplate = "";
		EditTemplate = "";
		IndexTemplate = "";
		originalDir = "";
		originalName = "";
		newFileName = "";
		newFullPath = "";
		SegmentsList = new List<DocumentSegment>();
		currentSendIndex = 0;
		tmpStr = "";
		chemicalRules = new Dictionary<string, List<Tuple<int, int, string>>>
		{
			{
				"NH4+",
				new List<Tuple<int, int, string>>
				{
					Tuple.Create(2, 1, "sub"),
					Tuple.Create(3, 1, "super")
				}
			},
			{
				"HSO4-",
				new List<Tuple<int, int, string>>
				{
					Tuple.Create(4, 1, "sub"),
					Tuple.Create(5, 1, "super")
				}
			},
			{
				"H2PO4-",
				new List<Tuple<int, int, string>>
				{
					Tuple.Create(1, 1, "sub"),
					Tuple.Create(4, 1, "sub"),
					Tuple.Create(5, 1, "super")
				}
			},
			{
				"Fe3+",
				new List<Tuple<int, int, string>>
				{
					Tuple.Create(2, 1, "super"),
					Tuple.Create(3, 1, "super")
				}
			},
			{
				"SO42-",
				new List<Tuple<int, int, string>>
				{
					Tuple.Create(3, 1, "sub"),
					Tuple.Create(4, 1, "super")
				}
			}
		};
		chineseEndChars = new char[1] { '\r' };
		englishEndChars = new char[1] { '\r' };
		extraEndChars = new char[1] { '\r' };
		sentenceStart = 0L;
		sentenceEnd = 0L;
		originalClipboardContent = null;
		isDragging = false;
		startPoint = new Point(0, 0);
		CNTheme = default;
		CNTheme.FormBack = Color.FromArgb(131, 174, 206);
		CNTheme.PanelBack = Color.FromArgb(131, 174, 206);
		CNTheme.ForeColor = Color.Black;
		ENTheme = default;
		ENTheme.FormBack = Color.FromArgb(240, 190, 150);
		ENTheme.PanelBack = Color.FromArgb(182, 163, 150);
		ENTheme.ForeColor = Color.Black;
		SSCITheme = default;
		SSCITheme.FormBack = Color.FromArgb(154, 119, 179);
		SSCITheme.PanelBack = Color.FromArgb(204, 187, 216);
		SSCITheme.ForeColor = Color.White;
		ProofTheme = default;
		ProofTheme.FormBack = Color.FromArgb(204, 214, 240);
		ProofTheme.PanelBack = Color.FromArgb(131, 174, 206);
		ProofTheme.ForeColor = Color.Black;
		zoomPercentValue = 100;
		originalFormWidthValue = 0;
		originalFormHeightValue = 0;
		originalControlsInfoDict = new Dictionary<Control, Rectangle>();
		originalFontsInfoDict = new Dictionary<Control, Font>();
		updateDownloadUrl = "";
		InitializeComponent();
		AttachDragHandlers(Panel1);
		AttachDragHandlers(Label2);
		AttachDragHandlers(Label3);
		AttachDragHandlers(Label4);
		AttachDragHandlers(lblStatus);
		AttachDragHandlers(lblProgress);
		if (!SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 19))
		{
			MessageBox.Show("无法设置窗口为置顶。");
		}
		BackColor = Color.CornflowerBlue;
		Label1.BackColor = Color.LightSteelBlue;
		Panel1.BackColor = Color.LightSteelBlue;
		FormBorderStyle = FormBorderStyle.None;
		Opacity = 1.0;
		Rectangle workingArea = Screen.PrimaryScreen.WorkingArea;
		checked
		{
			FontSize = 12 + (int)Math.Round((double)Width / 300.0);
			if (FontSize < 10)
			{
				FontSize = 10;
			}
			if (FontSize > 15)
			{
				FontSize = 15;
			}
			rtbNote1.Font = new Font("Arial", FontSize);
			FontSize = Conversions.ToInteger(Interaction.GetSetting("MyApp", "bin", "FS", Conversions.ToString(0)));
			SetFontSize(FontSize);
			lblTitleEN.Text = GlobalVariables.softNameEN + GlobalVariables.softVersion;
			lblTitleCN.Text = GlobalVariables.softNote;
			Rectangle workingArea2 = Screen.PrimaryScreen.WorkingArea;
			int num = workingArea2.Right - Width;
			int num2 = unchecked(checked(workingArea2.Bottom - Height) / 2) - 50;
			Location = new Point(num, num2);
			GlobalVariables.systemPrompt = GetSystemPromptByRole();
		}
	}

	private void lblFontSize_Click(object sender, EventArgs e)
	{
		int num = 0;
		num = Conversions.ToInteger(Conversion.Int(lblFontSize.Text));
		num = ((num >= 24) ? 10 : checked(num + 2));
		SetFontSize(num);
	}

	private void SetFontSize(int FS)
	{
		FontSize = FS;
		lblFontSize.Text = Conversions.ToString(FS);
		Interaction.SaveSetting("MyApp", "bin", "FS", Conversions.ToString(FontSize));
		if (FontSize > 10)
		{
			rtbNote1.Font = new Font("黑体", FontSize);
		}
	}

	private void MaxForm()
	{
		int num = Screen.PrimaryScreen.Bounds.Width;
		int num2 = Screen.PrimaryScreen.Bounds.Height;
		Panel2.Visible = true;
		Width = 643;
		Height = 255;
		checked
		{
			Left = num - Width - 50;
			Top = num2 - Height - 100;
		}
	}

	private void MinForm()
	{
		int num = Screen.PrimaryScreen.Bounds.Width;
		int num2 = Screen.PrimaryScreen.Bounds.Height;
		Panel2.Visible = false;
		checked
		{
			Left = num - Width - 50;
			Top = num2 - Height - 60;
		}
	}

	private void ToolTip1_Draw(object sender, DrawToolTipEventArgs e)
	{
		e.Graphics.FillRectangle(Brushes.White, e.Bounds);
		TextRenderer.DrawText(e.Graphics, e.ToolTipText, e.Font, e.Bounds, Color.Red, TextFormatFlags.VerticalCenter);
	}

	/// <summary>
	/// 初始化对话消息历史的系统与用户占位消息。
	/// </summary>
	private void InitializeSettings()
	{
		try
		{
			messagesHistory.Add(new Dictionary<string, string>
			{
				{ "role", "system" },
				{ "content", GlobalVariables.systemPrompt }
			});
			messagesHistory.Add(new Dictionary<string, string>
			{
				{ "role", "user" },
				{ "content", "" }
			});
		}
		catch (Exception)
		{
		}
	}

	private void UpdateStatus(string message, string colorName = "DarkGray")
	{
		lblStatus.Text = message;
		lblStatus.ForeColor = Color.FromName(colorName);
	}

	private void btnReplace_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				btnReplace.Enabled = false;
				if (!string.IsNullOrEmpty(rtbReplace1.Text))
				{
					long num = sentenceEnd;
					string rtf = rtbReplace1.Rtf;
					rtbReplace1.SelectAll();
					string text = rtbReplace1.SelectedText.Trim();
					if (!string.IsNullOrEmpty(text))
					{
						int selectionStart = rtbReplace1.SelectionStart;
						int selectionLength = rtbReplace1.SelectionLength;
						rtbReplace1.SelectedText = text;
						rtbReplace1.Select(selectionStart, text.Length);
						Clipboard.Clear();
						Clipboard.SetData(DataFormats.Rtf, rtbReplace1.Rtf);
					}
					else
					{
						Clipboard.Clear();
					}
					NewLateBinding.LateCall(currentSelection, null, "Paste", new object[0], null, null, null, IgnoreReturn: true);
					long num2 = rtbReplace1.Text.Length - (sentenceEnd - sentenceStart);
					sentenceEnd = sentenceStart + rtbReplace1.Text.Length;
					NewLateBinding.LateCall(currentSelection, null, "Collapse", new object[1] { 0 }, null, null, null, IgnoreReturn: true);
					NewLateBinding.LateSet(currentSelection, null, "Start", new object[1] { sentenceEnd }, null, null);
					NewLateBinding.LateSet(currentSelection, null, "End", new object[1] { sentenceEnd }, null, null);
					NewLateBinding.LateCall(wpsApp, null, "Activate", new object[0], null, null, null, IgnoreReturn: true);
					NewLateBinding.LateCall(currentSelection, null, "Select", new object[0], null, null, null, IgnoreReturn: true);
					UpdateStatus("已替换", "Green");
					LogEntry(rtbSentence1.Text, rtbNote1.Text, "替换");
					if (originalClipboardContent != null)
					{
						Clipboard.SetDataObject(originalClipboardContent);
					}
				}
				else
				{
					UpdateStatus("替换内容为空", "Blue");
				}
				ReadCurrentParagraphFromCursor();
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				UpdateStatus("替换错误: " + ex2.Message, "Red");
			}
		}
	}

	private void rtbReplace1_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.KeyCode == Keys.Return && !e.Control)
		{
			btnReplace.PerformClick();
			e.Handled = true;
		}
	}

	private void setForm2()
	{
		checked
		{
			MyProject.Forms.Form2.Top = Height - 80 - MyProject.Forms.Form2.Height;
			MyProject.Forms.Form2.Left = Left - MyProject.Forms.Form2.Width + 10;
			MyProject.Forms.Form2.BringToFront();
		}
	}

	private void Form_MouseDown(object sender, MouseEventArgs e)
	{
		BeginDrag(e);
	}

	private void Chunlinaieditor_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control && e.Shift && e.KeyCode == Keys.S)
		{
			CaptureWindowToClipboard();
			e.Handled = true;
		}
		if (e.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	private void SetToolTip(string tipStr, Control control)
	{
		ToolTip1.SetToolTip(control, tipStr);
	}

	private void rtbSentence1_TextChanged(object sender, EventArgs e)
	{
		rtbNote1.Clear();
	}

	private void rtbReplace1_MouseHover(object sender, EventArgs e)
	{
		SetToolTip("Modified content", rtbReplace1);
	}

	private void rtbNote1_DoubleClick(object sender, EventArgs e)
	{
	}

	private void rtbNote1_Click(object sender, EventArgs e)
	{
		RichTextBox richTextBox = (RichTextBox)sender;
		Point pt = richTextBox.PointToClient(Control.MousePosition);
		int charIndexFromPosition = richTextBox.GetCharIndexFromPosition(pt);
		if (charIndexFromPosition < 0 || charIndexFromPosition >= richTextBox.TextLength)
		{
			return;
		}
		int num = richTextBox.Text.IndexOf('〗', charIndexFromPosition);
		if (num >= 0)
		{
			richTextBox.SelectionStart = charIndexFromPosition;
			richTextBox.SelectionLength = checked(num - charIndexFromPosition);
			tmpStr = richTextBox.SelectedText;
			if (Operators.CompareString(tmpStr, "", TextCompare: false) != 0)
			{
				revise2();
			}
		}
	}

	private void lblClose_Click(object sender, EventArgs e)
	{
		Close();
		MyProject.Forms.Form2.Close();
	}

	private void PicLogo_MouseDown(object sender, MouseEventArgs e)
	{
		if (isDragging)
		{
			Point point = PointToScreen(new Point(e.X, e.Y));
			Location = checked(new Point(point.X - startPoint.X, point.Y - startPoint.Y));
		}
	}

	private void PicLogo_MouseMove(object sender, MouseEventArgs e)
	{
	}

	private void PicLogo_MouseUp(object sender, MouseEventArgs e)
	{
		Focus();
		Interaction.MsgBox("该页面已截图，可粘贴在PPT中展示典型案例！", MsgBoxStyle.OkOnly, GlobalVariables.softNameEN + GlobalVariables.softVersion);
	}

	private void lblTitleCN_MouseDown(object sender, MouseEventArgs e)
	{
		BeginDrag(e);
	}

	private void lblTitleCN_MouseHover(object sender, EventArgs e)
	{
		lblTitleCN.Cursor = Cursors.SizeAll;
	}

	private void lblTitleCN_MouseMove(object sender, MouseEventArgs e)
	{
		ContinueDrag();
	}

	private void lblTitleCN_MouseUp(object sender, MouseEventArgs e)
	{
		EndDrag();
	}

	private void PicLogo_MouseHover(object sender, EventArgs e)
	{
		PicLogo.Cursor = Cursors.Hand;
		SetToolTip("点击三叶草可截图", PicLogo);
	}

	private void WebTime_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
	{
	}

	private void Label1_MouseDown(object sender, MouseEventArgs e)
	{
		BeginDrag(e);
	}

	private void Label1_MouseMove(object sender, MouseEventArgs e)
	{
		ContinueDrag();
	}

	private void Label1_MouseUp(object sender, MouseEventArgs e)
	{
		EndDrag();
	}

	private void menuStrip_MouseMove(object sender, MouseEventArgs e)
	{
		ContinueDrag();
	}

	private void menuStrip_MouseDown(object sender, MouseEventArgs e)
	{
		BeginDrag(e);
	}

	private void menuStrip_MouseUp(object sender, MouseEventArgs e)
	{
		EndDrag();
	}

	private void PicLogo_Click(object sender, EventArgs e)
	{
		CaptureWindowToClipboard();
	}

	private void CaptureWindowToClipboard()
	{
		try
		{
			Rectangle bounds = Bounds;
			using Bitmap image = new Bitmap(bounds.Width, bounds.Height);
			using (Graphics graphics = Graphics.FromImage(image))
			{
				graphics.CopyFromScreen(bounds.Location, Point.Empty, bounds.Size);
			}
			Clipboard.SetImage(image);
			UpdateStatus("窗口截图已复制到剪贴板", "Green");
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("截图失败: " + ex2.Message, "Red");
		}
	}

	private void ToggleText()
	{
		string selectedText = rtbNote1.SelectedText;
		int selectionStart = rtbNote1.SelectionStart;
		int selectionLength = rtbNote1.SelectionLength;
		if ((Operators.CompareString(selectedText, "改", TextCompare: false) == 0) | (Operators.CompareString(selectedText, "可改", TextCompare: false) == 0))
		{
			rtbNote1.SelectedText = "不改";
			rtbNote1.Select(selectionStart, "不改".Length);
			rtbNote1.SelectionColor = Color.Blue;
		}
		else if (Operators.CompareString(selectedText, "不改", TextCompare: false) == 0)
		{
			rtbNote1.SelectedText = "改";
			rtbNote1.Select(selectionStart, "改".Length);
			rtbNote1.SelectionColor = Color.Red;
		}
		rtbNote1.SelectionStart = checked(selectionStart + rtbNote1.SelectedText.Length);
		rtbNote1.SelectionLength = 0;
	}

	private void revise()
	{
		ApplyEdits();
	}

	private void revise2()
	{
		ToggleText();
		Thread.Sleep(50);
		ExtractEditsProof();
		Thread.Sleep(50);
		ApplyEdits();
		Thread.Sleep(50);
	}

	private void btnSkip_Click(object sender, EventArgs e)
	{
		try
		{
			ReadMultipleParagraphs();
			if (Operators.CompareString(rtbNote1.Text, "", TextCompare: false) != 0)
			{
				LogEntry(rtbSentence1.Text, "", "跳过，保留原句。");
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			UpdateStatus("跳过错误: " + ex2.Message);
			collectDocx();
		}
	}

	private void btnPrevParagraph_Click(object sender, EventArgs e)
	{
	}

	private void btnDeepSeek1_MouseHover(object sender, EventArgs e)
	{
		btnDeepSeek1.Cursor = Cursors.Hand;
	}

	private void btnDeepSeek1_MouseMove(object sender, MouseEventArgs e)
	{
		SetToolTip("Version: DeepSeek-V3-0324", btnDeepSeek1);
	}

	private void btnProof_MouseHover(object sender, EventArgs e)
	{
		btnProof.Cursor = Cursors.Hand;
		SetToolTip("一键修订全文格式", btnProof);
	}

	private void btnSkip_MouseHover(object sender, EventArgs e)
	{
		btnSkip.Cursor = Cursors.Hand;
	}

	private void btnSkip_MouseMove(object sender, MouseEventArgs e)
	{
		SetToolTip("下一批", btnSkip);
	}

	private void btnPasteToWps_MouseHover(object sender, EventArgs e)
	{
		btnPasteToDoc.Cursor = Cursors.Hand;
	}

	private void btnPasteToWps_MouseMove(object sender, MouseEventArgs e)
	{
		SetToolTip("替换", btnPasteToDoc);
	}

	private void btnPrevParagraph_MouseHover(object sender, EventArgs e)
	{
		btnPrevParagraph.Cursor = Cursors.Hand;
	}

	private void btnPrevParagraph_MouseMove(object sender, MouseEventArgs e)
	{
		SetToolTip("先在文中点击某段落或拖选多段，再按此按钮读取内容。", btnPrevParagraph);
	}

	private void lblRoleToggle_Click(object sender, EventArgs e)
	{
		ToggleRole();
	}

	private void ApplyThousandsSeparatorTortbReplace1()
	{
		string text = rtbReplace1.Text;
		string pattern = "\\b\\d{1,3}(?:\\d{3})*(?:\\.\\d+)?\\b";
		Regex regex = new Regex(pattern);
		string right = regex.Replace(text, (Match m) => decimal.TryParse(m.Value, out var result) ? result.ToString("#,##0.#########################", CultureInfo.CurrentCulture) : m.Value);
		if (Operators.CompareString(text, right, TextCompare: false) != 0)
		{
			Font selectionFont = rtbReplace1.SelectionFont;
			rtbReplace1.Text = right;
			rtbReplace1.SelectAll();
			if (selectionFont != null)
			{
				rtbReplace1.SelectionFont = selectionFont;
			}
			rtbReplace1.Select(0, 0);
		}
	}

	private void ShowMsgBoxOnce(string message)
	{
		if (!msgShown)
		{
			Interaction.MsgBox(message, MsgBoxStyle.Information, "提示");
			msgShown = true;
		}
	}

	private void lblTitleEN_MouseDown(object sender, MouseEventArgs e)
	{
		BeginDrag(e);
	}

	private void lblTitleEN_MouseHover(object sender, EventArgs e)
	{
		lblTitleEN.Cursor = Cursors.SizeAll;
	}

	private void lblTitleEN_MouseMove(object sender, MouseEventArgs e)
	{
		ContinueDrag();
	}

	private void lblTitleEN_MouseUp(object sender, MouseEventArgs e)
	{
		EndDrag();
	}

	private void Panel1_MouseDown(object sender, MouseEventArgs e)
	{
		BeginDrag(e);
	}

	private void btnPasteToWps_Click0(object sender, EventArgs e)
	{
		try
		{
			object objectValue = RuntimeHelpers.GetObjectValue(Interaction.GetObject(null, "Kwps.Application"));
			if (objectValue == null)
			{
				throw new Exception("无法找到已打开的WPS应用。");
			}
			object objectValue2 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, "ActiveDocument", new object[0], null, null, null));
			PasteRtfToWps(rtbReplace1, RuntimeHelpers.GetObjectValue(objectValue), RuntimeHelpers.GetObjectValue(objectValue2));
			NewLateBinding.LateCall(objectValue, null, "Activate", new object[0], null, null, null, IgnoreReturn: true);
			UpdateStatus("已替换");
			LogEntry(rtbSentence1.Text, rtbNote1.Text, "替换");
			if (originalClipboardContent != null)
			{
				Clipboard.SetDataObject(originalClipboardContent);
			}
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			ReadNextSentence(removeEmptyLines: true);
		}
	}

	private void btnProof_Click(object sender, EventArgs e)
	{
		ReviseAll();
	}

	private void btnDeepSeek1_Click(object sender, EventArgs e)
	{
		checked
		{
			if (!GlobalVariables.isYourAPI && GlobalVariables.apiN - GlobalVariables.TAEN <= 0)
			{
				Focus();
				Interaction.MsgBox("程序预置的开发者在DeepSeek申请的公用API密钥已过期，为了保障您使用deepseek API接口的私密性、稳定性、高效性，请从https://www.deepseek.com  官网右上角【API开放平台】申请您私有的API密钥，填入本程序【设置】菜单中的deepseek API输入框，更新后可继续使用。", MsgBoxStyle.OkOnly, GlobalVariables.softNameEN + GlobalVariables.softVersion);
				MyProject.Forms.Form2.Show();
				return;
			}
			rtbReplace1.Rtf = rtbSentence1.Rtf;
			btnPasteToDoc.Enabled = false;
			btnPrevParagraph.Enabled = false;
			btnSkip.Enabled = false;
			if (!string.IsNullOrEmpty(rtbSentence1.Text))
			{
				GlobalVariables.TAEN++;
				Interaction.SaveSetting("MyApp", "bin", "TAEN", Conversions.ToString(GlobalVariables.TAEN));
				btnDeepSeek1.Enabled = false;
				if (endOfDocumentCount < 1)
				{
					SendToAI(rtbNote1.Text.Trim());
				}
				else
				{
					btnPrevParagraph.Enabled = true;
				}
				UpdateStatus("已累计使用AI次数：(" + Conversions.ToString(GlobalVariables.TAEN) + ")");
			}
			else
			{
				Interaction.MsgBox("没有读出内容或读出了一个空行，在确保已打开word或WPS稿件的情况下，再按【>】读取下一段内容。");
				btnDeepSeek1.Enabled = true;
				btnPrevParagraph.Enabled = true;
				btnSkip.Enabled = true;
			}
		}
	}

	private void btnPasteToDoc_Click(object sender, EventArgs e)
	{
		EditDoc3();
	}

	private void btnReviseFromCursor_Click(object sender, EventArgs e)
	{
		if (!GlobalVariables.isYourAPI && GlobalVariables.apiN - GlobalVariables.TAEN <= 0)
		{
			Focus();
			Interaction.MsgBox("程序预置的开发者在DeepSeek申请的公用API密钥已过期，为了保障您使用deepseek API接口的私密性、稳定性、高效性，请从https://www.deepseek.com  官网右上角【API开放平台】申请您私有的API密钥，填入本程序【设置】菜单中的deepseek API输入框，更新后可继续使用。", MsgBoxStyle.OkOnly, GlobalVariables.softNameEN + GlobalVariables.softVersion);
			MyProject.Forms.Form2.Show();
		}
		else
		{
			ReviseCurrentParagraph();
		}
	}

	private void ChunlinAIEditor_Load(object sender, EventArgs e)
	{
		SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 19);
		ToolTip1.OwnerDraw = true;
		ToolTip1.Draw += ToolTip1_Draw;
		originalFontSize = Conversions.ToSingle(Conversion.Int(lblFontSize.Text));
		GlobalVariables.isAuthoredUser();
		if (Operators.CompareString(GlobalVariables.ApplicationScenarios, "", TextCompare: false) == 0)
		{
			MyProject.Forms.FormDirection.Show();
		}
		if (GlobalVariables.isYourAPI)
		{
			UpdateStatus("已配置私有API密钥");
		}
		else
		{
			UpdateStatus("公用API剩余次数： " + Conversions.ToString(Math.Max(0, GlobalVariables.apiN - GlobalVariables.TAEN)));
		}
		collectDocx();
		InitializeSettings();
		string setting = Interaction.GetSetting("MyApp", "bin", "CurrentRole", Conversions.ToString(0));
		changeRole(setting);
		GlobalVariables.SetWebBrowserFeatures(11001);
		WriteIndexHtm();
		RecordAllOriginalInfoMethod();
		if (lblZoom != null)
		{
			lblZoom.Text = "100%";
			lblZoom.Cursor = Cursors.Hand;
			lblZoom.TextAlign = ContentAlignment.MiddleCenter;
		}
		string setting2 = Interaction.GetSetting("MyApp", "bin", "WindowZoom", "100");
		int result = 100;
		if (int.TryParse(setting2, out result))
		{
			if (result == 100 || result == 130 || result == 150)
			{
				SetZoomLevel(result);
			}
			else
			{
				SetZoomLevel(100);
			}
		}
		else
		{
			SetZoomLevel(100);
		}
		lblProgress.Text = "已用次数：" + Conversions.ToString(GlobalVariables.TAEN);
		TestDeepSeekApiOnStartup();
	}

	private void changeRole(string RoleStr)
	{
		switch (RoleStr)
		{
		case "EN":
			lblRoleToggle.Text = "英";
			break;
		case "SSCI":
			lblRoleToggle.Text = "社";
			break;
		case "CN":
			lblRoleToggle.Text = "中";
			break;
		case "Proof":
			lblRoleToggle.Text = "校";
			break;
		default:
			RoleStr = "CN";
			lblRoleToggle.Text = "中";
			break;
		}
		GlobalVariables.CurrentRole = (GlobalVariables.Role)Conversions.ToInteger(Enum.Parse(typeof(GlobalVariables.Role), RoleStr));
		try
		{
			GlobalVariables.CurrentRole = (GlobalVariables.Role)Conversions.ToInteger(Enum.Parse(typeof(GlobalVariables.Role), RoleStr));
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			GlobalVariables.CurrentRole = GlobalVariables.Role.CN;
		}
		ChunlinAIEditor chunlinAIEditor = this;
		ThemeColor theme;
		if (GlobalVariables.CurrentRole != GlobalVariables.Role.CN)
		{
			theme = ((GlobalVariables.CurrentRole == GlobalVariables.Role.EN) ? ENTheme : SSCITheme);
		}
		else
		{
			theme = CNTheme;
		}
		chunlinAIEditor.ApplyTheme(theme);
		GlobalVariables.Samples = Conversions.ToString(MySettingsProperty.Settings["Samples"]);
		if (Operators.CompareString(GlobalVariables.Samples, "", TextCompare: false) != 0)
		{
			GlobalVariables.Samples = "\\n\\n##参考样例：\\n" + GlobalVariables.Samples;
		}
		GlobalVariables.systemPrompt = GetSystemPromptByRole() + GlobalVariables.Samples;
	}

	private void btnReviseFromCursor_MouseHover(object sender, EventArgs e)
	{
		btnReviseFromCursor.Cursor = Cursors.Hand;
		SetToolTip("修订当前段落格式", btnReviseFromCursor);
	}

	private void lblSetting_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Form2.Show();
	}

	private void lblAbout_Click(object sender, EventArgs e)
	{
		string text = "开源像一把永不枯竭的钥匙，参与越多世界就越亮。\r\n";
		text = text + GlobalVariables.softNameEN + GlobalVariables.softVersion + "是一款接入deepseek的论文润色程序，由春林AI团队开发，开发者享有软件著作权及其支配权。\r\n\r\n";
		text += "软件特点：\r\n（1）预制精准的系统提示词工程，控制语言温度与风格，小幅润色修改，不违背原意；\r\n（2）逐段逐句润色，避免整篇上传；调用API接口，聊天记录不留痕迹；\r\n（3）审改报告html保存本地，方便投稿时作为附件，用于披露AI使用过程。\r\n\r\n";
		text = text + "发布时间：" + Conversions.ToString(GlobalVariables.softPubTime) + "\r\n版本时间：" + Conversions.ToString(GlobalVariables.softVersionTime) + "\r\n";
		Focus();
		Interaction.MsgBox(text);
	}

	private void ckbMinToMax_Click(object sender, EventArgs e)
	{
		if (ckbMinToMax.Checked)
		{
			MinForm();
			MySettingsProperty.Settings["IsMinForm"] = true;
			MySettingsProperty.Settings.Save();
		}
		else
		{
			MaxForm();
			MySettingsProperty.Settings["IsMinForm"] = false;
			MySettingsProperty.Settings.Save();
		}
		FindDifferences("提高采收率效果主控因素不明确", "提高采收率的主控因素不明确");
	}

	private void Timer1_Tick(object sender, EventArgs e)
	{
		if (DocIsOpen)
		{
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(Marshal.GetActiveObject("Word.Application"));
				if (objectValue == null || Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, "Documents", new object[0], null, null, null), null, "Count", new object[0], null, null, null), 0, TextCompare: false))
				{
					DocIsOpen = false;
				}
				return;
			}
			catch (Exception)
			{
				DocIsOpen = false;
				return;
			}
		}
		try
		{
			collectDocx();
			DocIsOpen = true;
			Timer1.Enabled = false;
		}
		catch (Exception)
		{
			DocIsOpen = false;
		}
	}

	private void UpdateConnectionStatus()
	{
		switch (GetWordWpsStatus())
		{
		case 0:
			lblStatus.Text = "状态：未检测到Word/WPS";
			lblStatus.ForeColor = Color.Red;
			break;
		case 1:
			lblStatus.Text = "状态：Word/WPS已启动但无文档";
			lblStatus.ForeColor = Color.Orange;
			break;
		case 2:
			lblStatus.Text = "状态：已连接Word/WPS";
			lblStatus.ForeColor = Color.Green;
			break;
		}
	}

	private void lblFontSize_MouseHover(object sender, EventArgs e)
	{
		lblFontSize.Cursor = Cursors.Hand;
		SetToolTip("设置字体", lblFontSize);
	}

	private void Panel2_MouseDown(object sender, MouseEventArgs e)
	{
		BeginDrag(e);
	}

	private void Panel2_MouseMove(object sender, MouseEventArgs e)
	{
		ContinueDrag();
	}

	private void Panel2_MouseHover(object sender, EventArgs e)
	{
	}

	private void Panel2_MouseUp(object sender, MouseEventArgs e)
	{
		EndDrag();
	}

	private void btnSaveWebPage_Click(object sender, EventArgs e)
	{
		SaveWebPageToPng("【林智编】" + Conversions.ToString(currentIndex) + ".");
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

	private void lblRoleToggle_MouseHover(object sender, EventArgs e)
	{
		lblRoleToggle.ForeColor = Color.Red;
		lblRoleToggle.BorderStyle = BorderStyle.FixedSingle;
		lblRoleToggle.Cursor = Cursors.Hand;
		SetToolTip("选择角色(中文、英文、社科、校对)，AI润色结果更准确。", lblRoleToggle);
	}

	private void lblRoleToggle_MouseLeave(object sender, EventArgs e)
	{
		lblRoleToggle.ForeColor = Color.Black;
		lblRoleToggle.BorderStyle = BorderStyle.None;
	}

	private void lblSetting_MouseHover(object sender, EventArgs e)
	{
		lblSetting.ForeColor = Color.Red;
		lblSetting.BorderStyle = BorderStyle.FixedSingle;
		lblSetting.Cursor = Cursors.Hand;
		SetToolTip("设置API、序列号等", lblSetting);
	}

	private void lblSetting_MouseLeave(object sender, EventArgs e)
	{
		lblSetting.ForeColor = Color.Black;
		lblSetting.BorderStyle = BorderStyle.None;
	}

	private void TimerMonitor_Tick(object sender, EventArgs e)
	{
		int num = 0;
		checked
		{
			if (Operators.CompareString(rtb1.Text.Trim(), "", TextCompare: false) == 0)
			{
				num++;
			}
			if (Operators.CompareString(rtb2.Text.Trim(), "", TextCompare: false) == 0)
			{
				num++;
			}
			if (Operators.CompareString(rtb3.Text.Trim(), "", TextCompare: false) == 0)
			{
				num++;
			}
			if (Operators.CompareString(rtb4.Text.Trim(), "", TextCompare: false) == 0)
			{
				num++;
			}
			if (Operators.CompareString(rtb5.Text.Trim(), "", TextCompare: false) == 0)
			{
				num++;
			}
			int num2 = 0;
			num2 = ((num < 1) ? 4 : (5 - num - 2));
			if (num2 < 0)
			{
				num2 = 0;
			}
			if ((double)currentBatch == Conversion.Int((double)PiecesTotal / 5.0) + 1.0)
			{
				switch (num)
				{
				case 4:
					num2 = 1;
					break;
				case 3:
					num2 = 2;
					break;
				case 2:
					num2 = 3;
					break;
				case 1:
					num2 = 4;
					break;
				case 0:
					num2 = 5;
					break;
				}
			}
			PiecesN = (currentBatch - 1) * 5 + num2;
			if (PiecesN > PiecesTotal)
			{
				PiecesN = PiecesTotal;
			}
			if (PiecesTotal > 0)
			{
				setProgress((double)PiecesN / (double)PiecesTotal);
			}
			if (num2 >= 5)
			{
				rtb1.Clear();
				rtb2.Clear();
				rtb3.Clear();
				rtb4.Clear();
				rtb5.Clear();
			}
		}
	}

	private void lblmin_Click(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Minimized;
	}

	private void lblmin_MouseHover(object sender, EventArgs e)
	{
		lblmin.ForeColor = Color.Red;
		lblmin.BorderStyle = BorderStyle.FixedSingle;
		lblmin.Cursor = Cursors.Hand;
	}

	private void lblmin_MouseLeave(object sender, EventArgs e)
	{
		lblmin.ForeColor = Color.Black;
		lblmin.BorderStyle = BorderStyle.None;
	}

	private void lblAbout_MouseHover(object sender, EventArgs e)
	{
		lblAbout.ForeColor = Color.Red;
		lblAbout.BorderStyle = BorderStyle.FixedSingle;
		lblAbout.Cursor = Cursors.Hand;
	}

	private void lblAbout_MouseLeave(object sender, EventArgs e)
	{
		lblAbout.ForeColor = Color.Black;
		lblAbout.BorderStyle = BorderStyle.None;
	}

	private void chkManualInput_CheckedChanged(object sender, EventArgs e)
	{
		if (chkManualInput.Checked)
		{
			btnSend.Visible = true;
			rtbNote1.Visible = true;
			btnStart.Visible = false;
		}
		else
		{
			btnStart.Visible = true;
			btnSend.Visible = false;
			rtbNote1.Visible = false;
		}
	}

	private void btnSend_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrWhiteSpace(rtbNote1.Text))
		{
			if (currentSelection == null)
			{
				collectDocx();
			}
			ReadSelectedParagraphs();
			if (string.IsNullOrWhiteSpace(rtbNote1.Text))
			{
				ReadCurrentParagraphFromCursor();
			}
		}
		if (string.IsNullOrWhiteSpace(rtbNote1.Text))
		{
			Focus();
			Interaction.MsgBox("读取失败！\r\n请直接在 Word 中选中内容，复制并粘贴到上方文本框后，再点击【发送】。", MsgBoxStyle.Exclamation, "读取失败");
			return;
		}
		if (currentSelection == null)
		{
			collectDocx();
			if (currentSelection == null)
			{
				Interaction.MsgBox("未打开Word/WPS稿件，无法继续。请打开word文档，若需要【手动输入】功能，则需要手动从word中选取局部内容，再点击【发送】按钮。若从网页等其他地方复制粘贴，请先整理一个word文档，再次尝试。", MsgBoxStyle.Critical);
				return;
			}
		}
		OneCheck();
	}

	private void btnReplaceAll_Click(object sender, EventArgs e)
	{
		rtbNote1.Text = "";
		EditDocEx(fromStart: true);
		CommonFunctions.AutoCorrectDocument();
		if (chkManualInput.Checked)
		{
			rtbNote1.Visible = true;
		}
		else
		{
			rtbNote1.Visible = false;
		}
	}

	private void btnNext_Click(object sender, EventArgs e)
	{
		checked
		{
			if (GlobalVariables.edits.Count > 0)
			{
				currentIndex++;
				ShowCurrentRecord();
				UpdateStatus($"第 {currentIndex + 1}/{GlobalVariables.edits.Count} 条");
			}
		}
	}

	private void btnPrev_Click(object sender, EventArgs e)
	{
		checked
		{
			if (GlobalVariables.edits.Count > 0)
			{
				currentIndex--;
				ShowCurrentRecord();
				UpdateStatus($"第 {currentIndex + 1}/{GlobalVariables.edits.Count} 条");
			}
			else
			{
				UpdateStatus("尚未开始");
			}
		}
	}

	private void chkNotToReplace_CheckedChanged(object sender, EventArgs e)
	{
		if (GlobalVariables.edits.Count > 0)
		{
			SaveCurrentRecord("decision", chkNotToReplace.Checked);
		}
	}

	private void btnStart_Click(object sender, EventArgs e)
	{
		AutoCheck();
	}

	private void chkNote_CheckedChanged(object sender, EventArgs e)
	{
		if (chkNote.Checked)
		{
			chkNote.Text = "批注所有";
		}
		else
		{
			chkNote.Text = "只注需核";
		}
	}

	private List<Control> GetAllControlsOnFormMethod(Control parent)
	{
		List<Control> list = new List<Control>();
		foreach (Control control in parent.Controls)
		{
			list.Add(control);
			if (control.HasChildren)
			{
				list.AddRange(GetAllControlsOnFormMethod(control));
			}
		}
		return list;
	}

	private void RecordAllOriginalInfoMethod()
	{
		originalFormWidthValue = Width;
		originalFormHeightValue = Height;
		originalControlsInfoDict.Clear();
		originalFontsInfoDict.Clear();
		foreach (Control item in GetAllControlsOnFormMethod(this))
		{
			if (!originalControlsInfoDict.ContainsKey(item))
			{
				originalControlsInfoDict.Add(item, new Rectangle(item.Left, item.Top, item.Width, item.Height));
			}
			if (item.Font != null && !originalFontsInfoDict.ContainsKey(item))
			{
				originalFontsInfoDict.Add(item, item.Font);
			}
		}
	}

	private void SetZoomLevel(int newZoom)
	{
		if (newZoom != 100 && newZoom != 130 && newZoom != 150)
		{
			return;
		}
		if (originalFormWidthValue == 0)
		{
			Region region = Region;
			Region = null;
			RecordAllOriginalInfoMethod();
			if (region != null)
			{
				ApplyRoundedCorners(this, 20);
				region.Dispose();
			}
		}
		zoomPercentValue = newZoom;
		double num = (double)newZoom / 100.0;
		Region region2 = Region;
		Region = null;
		SuspendLayout();
		Rectangle workingArea;
		int num4;
		checked
		{
			Width = (int)Math.Round((double)originalFormWidthValue * num);
			Height = (int)Math.Round((double)originalFormHeightValue * num);
			foreach (KeyValuePair<Control, Rectangle> item in originalControlsInfoDict)
			{
				Control key = item.Key;
				Rectangle value = item.Value;
				if (key != null && !key.IsDisposed)
				{
					try
					{
						key.Left = (int)Math.Round((double)value.Left * num);
						key.Top = (int)Math.Round((double)value.Top * num);
						key.Width = (int)Math.Round((double)value.Width * num);
						key.Height = (int)Math.Round((double)value.Height * num);
					}
					catch (Exception)
					{
					}
				}
			}
			foreach (KeyValuePair<Control, Font> item2 in originalFontsInfoDict)
			{
				Control key2 = item2.Key;
				Font value2 = item2.Value;
				if (key2 == null || key2.IsDisposed || value2 == null)
				{
					continue;
				}
				try
				{
					float num2 = (float)((double)value2.Size * num);
					if (num2 < 6f)
					{
						num2 = 6f;
					}
					if (num2 > 48f)
					{
						num2 = 48f;
					}
					key2.Font = new Font(value2.FontFamily, num2, value2.Style);
				}
				catch (Exception)
				{
				}
			}
			if (web1 != null && (object)web1.Document != null && (object)web1.Document.Body != null)
			{
				try
				{
					double num3 = 1.0;
					switch (zoomPercentValue)
					{
					case 100:
						num3 = 1.0;
						break;
					case 130:
						num3 = 1.2;
						break;
					case 150:
						num3 = 1.3;
						break;
					}
					string text = "document.body.style.zoom = '" + num3.ToString(CultureInfo.InvariantCulture) + "';";
					web1.Document.InvokeScript("eval", new object[1] { text });
				}
				catch (Exception)
				{
				}
			}
			ResumeLayout();
			Refresh();
			region2?.Dispose();
			ApplyRoundedCorners(this, 20);
			workingArea = Screen.PrimaryScreen.WorkingArea;
			num4 = workingArea.Right - Width;
		}
		int num5 = checked(workingArea.Bottom - Height) / 2;
		Location = new Point(num4, num5);
		if (lblZoom != null)
		{
			lblZoom.Text = Conversions.ToString(zoomPercentValue) + "%";
		}
		UpdateStatus("缩放比例: " + Conversions.ToString(zoomPercentValue) + "%", "Green");
		System.Windows.Forms.Application.DoEvents();
	}

	private void ToggleZoomLevelMethod()
	{
		if (zoomPercentValue == 100)
		{
			SetZoomLevel(130);
		}
		else if (zoomPercentValue == 130)
		{
			SetZoomLevel(150);
		}
		else
		{
			SetZoomLevel(100);
		}
	}

	private void lblZoom_Click(object sender, EventArgs e)
	{
		ToggleZoomLevelMethod();
	}

	private void ChunlinAIEditor_FormClosing(object sender, FormClosingEventArgs e)
	{
		Interaction.SaveSetting("MyApp", "bin", "WindowZoom", zoomPercentValue.ToString());
		ReleaseCOMObjects();
	}

	private object direction()
	{
		return GlobalVariables.Language + "、" + GlobalVariables.SubjectCategory + "、" + GlobalVariables.ApplicationScenarios;
	}

	private void btnClear_Click(object sender, EventArgs e)
	{
		string text = CommonFunctions.ClearAllHighlightsAndComments();
		UpdateStatus("已清除高亮和批注");
	}
}
