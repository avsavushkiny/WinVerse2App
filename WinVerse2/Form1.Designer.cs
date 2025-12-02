using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WinVerse2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnClone;
        private Button btnCommit;
        private Button btnPush;
        private Button btnPull;
        private Button btnAdd;
        private Button btnSelectRepo;
        private Button btnRefreshFiles;
        private Button btnDeleteFile;
        private Button btnAddExternalFile;
        private Button btnSaveSettings;
        private Button btnLoadSettings;
        private Button btnAddSelectedFiles;
        private TextBox txtRepoUrl;
        private TextBox txtToken;
        private TextBox txtCommitMessage;
        private TextBox txtRepoPath;
        private TextBox txtFileName;
        private RichTextBox txtOutput;
        private Label lblRepoUrl;
        private Label lblToken;
        private Label lblCommitMessage;
        private Label lblRepoPath;
        private Label lblFileName;

        private ListBox lstFiles;

        private Label lblFiles;
        private FolderBrowserDialog folderBrowserDialog;
        private CheckBox chkSelectAll;
        private OpenFileDialog openFileDialog;
        private CheckBox chkAutoDateTime;
        private GroupBox grpSettings;
        private Label lblSelectedCount;
        private ContextMenuStrip contextMenuFiles;
        private ToolStripMenuItem menuOpenInEditor;
        private ToolStripMenuItem menuCopyFilePath;
        private ToolStripMenuItem menuDeleteFile;
        private ToolStripMenuItem menuOpenWithDefault;
        private ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ComboBox cmbRepositoriesHistory;
        private System.Windows.Forms.Button btnAddCurrentToHistory;
        private System.Windows.Forms.Button btnRemoveFromHistory;
        private System.Windows.Forms.Button btnClearHistory;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lblRepoUrl = new System.Windows.Forms.Label();
            this.txtRepoUrl = new System.Windows.Forms.TextBox();
            this.lblToken = new System.Windows.Forms.Label();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.lblRepoPath = new System.Windows.Forms.Label();
            this.txtRepoPath = new System.Windows.Forms.TextBox();
            this.btnSelectRepo = new System.Windows.Forms.Button();
            this.lblFileName = new System.Windows.Forms.Label();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.lblCommitMessage = new System.Windows.Forms.Label();
            this.txtCommitMessage = new System.Windows.Forms.TextBox();
            this.chkAutoDateTime = new System.Windows.Forms.CheckBox();
            this.btnClone = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnAddExternalFile = new System.Windows.Forms.Button();
            this.btnCommit = new System.Windows.Forms.Button();
            this.btnPush = new System.Windows.Forms.Button();
            this.btnPull = new System.Windows.Forms.Button();
            this.btnRefreshFiles = new System.Windows.Forms.Button();
            this.btnDeleteFile = new System.Windows.Forms.Button();
            this.btnAddSelectedFiles = new System.Windows.Forms.Button();
            this.grpSettings = new System.Windows.Forms.GroupBox();
            this.btnSaveSettings = new System.Windows.Forms.Button();
            this.btnLoadSettings = new System.Windows.Forms.Button();
            this.lblFiles = new System.Windows.Forms.Label();
            this.chkSelectAll = new System.Windows.Forms.CheckBox();
            this.lblSelectedCount = new System.Windows.Forms.Label();

            this.lstFiles = new System.Windows.Forms.ListBox();

            this.contextMenuFiles = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuOpenWithDefault = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpenInEditor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCopyFilePath = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuDeleteFile = new System.Windows.Forms.ToolStripMenuItem();
            this.txtOutput = new System.Windows.Forms.RichTextBox();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.btnOpenUrl = new System.Windows.Forms.Button();
            this.btnStatus = new System.Windows.Forms.Button();
            this.statusTimer = new System.Windows.Forms.Timer(this.components);
            this.btnSyncRepository = new System.Windows.Forms.Button();
            this.lblVersion = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnPasteAndClone = new System.Windows.Forms.Button();
            this.chkShowToken = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnOpenCurrentFolder = new System.Windows.Forms.Button();
            this.cmbRepositoriesHistory = new System.Windows.Forms.ComboBox();
            this.btnAddCurrentToHistory = new System.Windows.Forms.Button();
            this.btnRemoveFromHistory = new System.Windows.Forms.Button();
            this.btnClearHistory = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lblRepositoriesHistory = new System.Windows.Forms.Label();
            this.lblCurrentPath = new System.Windows.Forms.Label();
            this.groupBoxBranches = new System.Windows.Forms.GroupBox();
            this.btnBackupBranch = new System.Windows.Forms.Button();
            this.btnSetUpstream = new System.Windows.Forms.Button();
            this.lblBranches = new System.Windows.Forms.Label();
            this.cmbBranches = new System.Windows.Forms.ComboBox();
            this.lblNewBranch = new System.Windows.Forms.Label();
            this.txtNewBranchName = new System.Windows.Forms.TextBox();
            this.btnPushBranch = new System.Windows.Forms.Button();
            this.btnSwitchBranch = new System.Windows.Forms.Button();
            this.btnMergeBranch = new System.Windows.Forms.Button();
            this.btnCreateBranch = new System.Windows.Forms.Button();
            this.btnDeleteBranch = new System.Windows.Forms.Button();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.grpSettings.SuspendLayout();
            this.contextMenuFiles.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBoxBranches.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRepoUrl
            // 
            this.lblRepoUrl.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblRepoUrl.Location = new System.Drawing.Point(9, 19);
            this.lblRepoUrl.Name = "lblRepoUrl";
            this.lblRepoUrl.Size = new System.Drawing.Size(100, 20);
            this.lblRepoUrl.TabIndex = 0;
            this.lblRepoUrl.Text = "Repository URL:";
            // 
            // txtRepoUrl
            // 
            this.txtRepoUrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.txtRepoUrl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRepoUrl.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.txtRepoUrl.Location = new System.Drawing.Point(104, 19);
            this.txtRepoUrl.Name = "txtRepoUrl";
            this.txtRepoUrl.Size = new System.Drawing.Size(252, 20);
            this.txtRepoUrl.TabIndex = 1;
            this.txtRepoUrl.Text = "https://github.com/username/repository.git";
            this.txtRepoUrl.Enter += new System.EventHandler(this.txtRepoUrl_Enter);
            this.txtRepoUrl.Leave += new System.EventHandler(this.txtRepoUrl_Leave);
            // 
            // lblToken
            // 
            this.lblToken.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblToken.Location = new System.Drawing.Point(9, 49);
            this.lblToken.Name = "lblToken";
            this.lblToken.Size = new System.Drawing.Size(100, 20);
            this.lblToken.TabIndex = 2;
            this.lblToken.Text = "Access Token:";
            // 
            // txtToken
            // 
            this.txtToken.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.txtToken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtToken.ForeColor = System.Drawing.Color.LightGray;
            this.txtToken.Location = new System.Drawing.Point(104, 49);
            this.txtToken.Name = "txtToken";
            this.txtToken.PasswordChar = '*';
            this.txtToken.Size = new System.Drawing.Size(252, 20);
            this.txtToken.TabIndex = 3;
            this.txtToken.Text = "Enter your personal access token";
            this.txtToken.Enter += new System.EventHandler(this.txtToken_Enter);
            this.txtToken.Leave += new System.EventHandler(this.txtToken_Leave);
            // 
            // lblRepoPath
            // 
            this.lblRepoPath.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblRepoPath.Location = new System.Drawing.Point(9, 79);
            this.lblRepoPath.Name = "lblRepoPath";
            this.lblRepoPath.Size = new System.Drawing.Size(100, 20);
            this.lblRepoPath.TabIndex = 4;
            this.lblRepoPath.Text = "Repository Path:";
            // 
            // txtRepoPath
            // 
            this.txtRepoPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.txtRepoPath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRepoPath.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.txtRepoPath.Location = new System.Drawing.Point(104, 79);
            this.txtRepoPath.Name = "txtRepoPath";
            this.txtRepoPath.ReadOnly = true;
            this.txtRepoPath.Size = new System.Drawing.Size(252, 20);
            this.txtRepoPath.TabIndex = 5;
            this.txtRepoPath.Text = "C:\\Users\\avsav\\OneDrive\\Документы\\GitRepos";
            // 
            // btnSelectRepo
            // 
            this.btnSelectRepo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnSelectRepo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSelectRepo.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSelectRepo.Location = new System.Drawing.Point(362, 77);
            this.btnSelectRepo.Name = "btnSelectRepo";
            this.btnSelectRepo.Size = new System.Drawing.Size(80, 23);
            this.btnSelectRepo.TabIndex = 6;
            this.btnSelectRepo.Text = "Browse";
            this.btnSelectRepo.UseVisualStyleBackColor = false;
            this.btnSelectRepo.Click += new System.EventHandler(this.btnSelectRepo_Click);
            // 
            // lblFileName
            // 
            this.lblFileName.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblFileName.Location = new System.Drawing.Point(6, 21);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(46, 20);
            this.lblFileName.TabIndex = 7;
            this.lblFileName.Text = "Name:";
            // 
            // txtFileName
            // 
            this.txtFileName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.txtFileName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFileName.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.txtFileName.Location = new System.Drawing.Point(58, 19);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.Size = new System.Drawing.Size(157, 20);
            this.txtFileName.TabIndex = 8;
            this.txtFileName.Text = "newfile.txt";
            this.txtFileName.Enter += new System.EventHandler(this.txtFileName_Enter);
            this.txtFileName.Leave += new System.EventHandler(this.txtFileName_Leave);
            // 
            // lblCommitMessage
            // 
            this.lblCommitMessage.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblCommitMessage.Location = new System.Drawing.Point(9, 19);
            this.lblCommitMessage.Name = "lblCommitMessage";
            this.lblCommitMessage.Size = new System.Drawing.Size(60, 20);
            this.lblCommitMessage.TabIndex = 9;
            this.lblCommitMessage.Text = "Message:";
            // 
            // txtCommitMessage
            // 
            this.txtCommitMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.txtCommitMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCommitMessage.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.txtCommitMessage.Location = new System.Drawing.Point(76, 19);
            this.txtCommitMessage.Multiline = true;
            this.txtCommitMessage.Name = "txtCommitMessage";
            this.txtCommitMessage.Size = new System.Drawing.Size(280, 80);
            this.txtCommitMessage.TabIndex = 10;
            this.txtCommitMessage.Text = "Auto commit";
            // 
            // chkAutoDateTime
            // 
            this.chkAutoDateTime.Checked = true;
            this.chkAutoDateTime.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoDateTime.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkAutoDateTime.Location = new System.Drawing.Point(11, 47);
            this.chkAutoDateTime.Name = "chkAutoDateTime";
            this.chkAutoDateTime.Size = new System.Drawing.Size(55, 20);
            this.chkAutoDateTime.TabIndex = 11;
            this.chkAutoDateTime.Text = "date";
            this.chkAutoDateTime.CheckedChanged += new System.EventHandler(this.chkAutoDateTime_CheckedChanged);
            // 
            // btnClone
            // 
            this.btnClone.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnClone.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClone.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnClone.Location = new System.Drawing.Point(190, 106);
            this.btnClone.Name = "btnClone";
            this.btnClone.Size = new System.Drawing.Size(80, 23);
            this.btnClone.TabIndex = 12;
            this.btnClone.Text = "Clone Repository";
            this.btnClone.UseVisualStyleBackColor = false;
            this.btnClone.Click += new System.EventHandler(this.btnClone_Click);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAdd.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAdd.Location = new System.Drawing.Point(9, 50);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 23);
            this.btnAdd.TabIndex = 13;
            this.btnAdd.Text = "New File";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnAddExternalFile
            // 
            this.btnAddExternalFile.BackColor = System.Drawing.Color.Bisque;
            this.btnAddExternalFile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddExternalFile.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddExternalFile.Location = new System.Drawing.Point(9, 79);
            this.btnAddExternalFile.Name = "btnAddExternalFile";
            this.btnAddExternalFile.Size = new System.Drawing.Size(100, 23);
            this.btnAddExternalFile.TabIndex = 14;
            this.btnAddExternalFile.Text = "Add External File";
            this.btnAddExternalFile.UseVisualStyleBackColor = false;
            this.btnAddExternalFile.Click += new System.EventHandler(this.btnAddExternalFile_Click);
            // 
            // btnCommit
            // 
            this.btnCommit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnCommit.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCommit.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnCommit.Location = new System.Drawing.Point(362, 19);
            this.btnCommit.Name = "btnCommit";
            this.btnCommit.Size = new System.Drawing.Size(80, 23);
            this.btnCommit.TabIndex = 15;
            this.btnCommit.Text = "Commit";
            this.btnCommit.UseVisualStyleBackColor = false;
            this.btnCommit.Click += new System.EventHandler(this.btnCommit_Click);
            // 
            // btnPush
            // 
            this.btnPush.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnPush.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPush.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnPush.Location = new System.Drawing.Point(362, 47);
            this.btnPush.Name = "btnPush";
            this.btnPush.Size = new System.Drawing.Size(80, 23);
            this.btnPush.TabIndex = 16;
            this.btnPush.Text = "Push";
            this.btnPush.UseVisualStyleBackColor = false;
            this.btnPush.Click += new System.EventHandler(this.btnPush_Click);
            // 
            // btnPull
            // 
            this.btnPull.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnPull.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPull.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnPull.Location = new System.Drawing.Point(362, 76);
            this.btnPull.Name = "btnPull";
            this.btnPull.Size = new System.Drawing.Size(80, 23);
            this.btnPull.TabIndex = 17;
            this.btnPull.Text = "Pull";
            this.btnPull.UseVisualStyleBackColor = false;
            this.btnPull.Click += new System.EventHandler(this.btnPull_Click);
            // 
            // btnRefreshFiles
            // 
            this.btnRefreshFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnRefreshFiles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRefreshFiles.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnRefreshFiles.Location = new System.Drawing.Point(115, 50);
            this.btnRefreshFiles.Name = "btnRefreshFiles";
            this.btnRefreshFiles.Size = new System.Drawing.Size(100, 23);
            this.btnRefreshFiles.TabIndex = 18;
            this.btnRefreshFiles.Text = "Refresh Files";
            this.btnRefreshFiles.UseVisualStyleBackColor = false;
            this.btnRefreshFiles.Click += new System.EventHandler(this.btnRefreshFiles_Click);
            // 
            // btnDeleteFile
            // 
            this.btnDeleteFile.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteFile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDeleteFile.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnDeleteFile.Location = new System.Drawing.Point(115, 108);
            this.btnDeleteFile.Name = "btnDeleteFile";
            this.btnDeleteFile.Size = new System.Drawing.Size(100, 23);
            this.btnDeleteFile.TabIndex = 19;
            this.btnDeleteFile.Text = "Delete File";
            this.btnDeleteFile.UseVisualStyleBackColor = false;
            this.btnDeleteFile.Click += new System.EventHandler(this.btnDeleteFile_Click);
            // 
            // btnAddSelectedFiles
            // 
            this.btnAddSelectedFiles.BackColor = System.Drawing.Color.LightSalmon;
            this.btnAddSelectedFiles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddSelectedFiles.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddSelectedFiles.Location = new System.Drawing.Point(115, 79);
            this.btnAddSelectedFiles.Name = "btnAddSelectedFiles";
            this.btnAddSelectedFiles.Size = new System.Drawing.Size(100, 23);
            this.btnAddSelectedFiles.TabIndex = 20;
            this.btnAddSelectedFiles.Text = "Add Selected to Git";
            this.btnAddSelectedFiles.UseVisualStyleBackColor = false;
            this.btnAddSelectedFiles.Click += new System.EventHandler(this.btnAddSelectedFiles_Click);
            // 
            // grpSettings
            // 
            this.grpSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.grpSettings.Controls.Add(this.btnSaveSettings);
            this.grpSettings.Controls.Add(this.btnLoadSettings);
            this.grpSettings.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.grpSettings.Location = new System.Drawing.Point(471, 12);
            this.grpSettings.Name = "grpSettings";
            this.grpSettings.Size = new System.Drawing.Size(225, 55);
            this.grpSettings.TabIndex = 21;
            this.grpSettings.TabStop = false;
            this.grpSettings.Text = "Settings Management";
            // 
            // btnSaveSettings
            // 
            this.btnSaveSettings.BackColor = System.Drawing.Color.SteelBlue;
            this.btnSaveSettings.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSaveSettings.Location = new System.Drawing.Point(9, 20);
            this.btnSaveSettings.Name = "btnSaveSettings";
            this.btnSaveSettings.Size = new System.Drawing.Size(100, 23);
            this.btnSaveSettings.TabIndex = 0;
            this.btnSaveSettings.Text = "Save Settings";
            this.btnSaveSettings.UseVisualStyleBackColor = false;
            this.btnSaveSettings.Click += new System.EventHandler(this.btnSaveSettings_Click);
            // 
            // btnLoadSettings
            // 
            this.btnLoadSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnLoadSettings.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLoadSettings.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLoadSettings.Location = new System.Drawing.Point(115, 20);
            this.btnLoadSettings.Name = "btnLoadSettings";
            this.btnLoadSettings.Size = new System.Drawing.Size(100, 23);
            this.btnLoadSettings.TabIndex = 1;
            this.btnLoadSettings.Text = "Load Settings";
            this.btnLoadSettings.UseVisualStyleBackColor = false;
            this.btnLoadSettings.Click += new System.EventHandler(this.btnLoadSettings_Click);
            // 
            // lblFiles
            // 
            this.lblFiles.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblFiles.Location = new System.Drawing.Point(477, 230);
            this.lblFiles.Name = "lblFiles";
            this.lblFiles.Size = new System.Drawing.Size(53, 20);
            this.lblFiles.TabIndex = 22;
            this.lblFiles.Text = "Files in:";
            // 
            // chkSelectAll
            // 
            this.chkSelectAll.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkSelectAll.Location = new System.Drawing.Point(529, 228);
            this.chkSelectAll.Name = "chkSelectAll";
            this.chkSelectAll.Size = new System.Drawing.Size(74, 20);
            this.chkSelectAll.TabIndex = 23;
            this.chkSelectAll.Text = "Select All";
            this.chkSelectAll.CheckedChanged += new System.EventHandler(this.chkSelectAll_CheckedChanged);
            // 
            // lblSelectedCount
            // 
            this.lblSelectedCount.BackColor = System.Drawing.Color.Transparent;
            this.lblSelectedCount.ForeColor = System.Drawing.Color.LightBlue;
            this.lblSelectedCount.Location = new System.Drawing.Point(609, 230);
            this.lblSelectedCount.Name = "lblSelectedCount";
            this.lblSelectedCount.Size = new System.Drawing.Size(68, 20);
            this.lblSelectedCount.TabIndex = 24;
            this.lblSelectedCount.Text = "Selected: 0";
            this.lblSelectedCount.Click += new System.EventHandler(this.lblSelectedCount_Click);
            // 
            // lstFiles
            // 
            this.lstFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.lstFiles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstFiles.ContextMenuStrip = this.contextMenuFiles;
            this.lstFiles.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lstFiles.ForeColor = System.Drawing.Color.LightGray;
            this.lstFiles.ItemHeight = 15;
            this.lstFiles.Location = new System.Drawing.Point(473, 255);
            this.lstFiles.Name = "lstFiles";
            this.lstFiles.SelectionMode = System.Windows.Forms.SelectionMode.MultiExtended;
            this.lstFiles.Size = new System.Drawing.Size(221, 227);
            this.lstFiles.TabIndex = 25;
            this.lstFiles.SelectedIndexChanged += new System.EventHandler(this.lstFiles_SelectedIndexChanged);
            this.lstFiles.DoubleClick += new System.EventHandler(this.lstFiles_DoubleClick);
            this.lstFiles.MouseDown += new System.Windows.Forms.MouseEventHandler(this.lstFiles_MouseDown);
            // 
            // contextMenuFiles
            // 
            this.contextMenuFiles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.contextMenuFiles.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuOpenWithDefault,
            this.menuOpenInEditor,
            this.menuCopyFilePath,
            this.toolStripSeparator1,
            this.menuDeleteFile});
            this.contextMenuFiles.Name = "contextMenuFiles";
            this.contextMenuFiles.Size = new System.Drawing.Size(190, 99);
            // 
            // menuOpenWithDefault
            // 
            this.menuOpenWithDefault.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.menuOpenWithDefault.ForeColor = System.Drawing.Color.White;
            this.menuOpenWithDefault.Name = "menuOpenWithDefault";
            this.menuOpenWithDefault.Size = new System.Drawing.Size(189, 22);
            this.menuOpenWithDefault.Text = "Открыть в редакторе";
            this.menuOpenWithDefault.Click += new System.EventHandler(this.menuOpenWithDefault_Click);
            // 
            // menuOpenInEditor
            // 
            this.menuOpenInEditor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.menuOpenInEditor.ForeColor = System.Drawing.Color.White;
            this.menuOpenInEditor.Name = "menuOpenInEditor";
            this.menuOpenInEditor.Size = new System.Drawing.Size(189, 22);
            this.menuOpenInEditor.Text = "Открыть в блокноте";
            this.menuOpenInEditor.Click += new System.EventHandler(this.menuOpenInEditor_Click);
            // 
            // menuCopyFilePath
            // 
            this.menuCopyFilePath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.menuCopyFilePath.ForeColor = System.Drawing.Color.White;
            this.menuCopyFilePath.Name = "menuCopyFilePath";
            this.menuCopyFilePath.Size = new System.Drawing.Size(189, 22);
            this.menuCopyFilePath.Text = "Копировать путь";
            this.menuCopyFilePath.Click += new System.EventHandler(this.menuCopyFilePath_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.toolStripSeparator1.ForeColor = System.Drawing.Color.White;
            this.toolStripSeparator1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 1);
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(186, 6);
            // 
            // menuDeleteFile
            // 
            this.menuDeleteFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.menuDeleteFile.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.menuDeleteFile.Name = "menuDeleteFile";
            this.menuDeleteFile.Size = new System.Drawing.Size(189, 22);
            this.menuDeleteFile.Text = "Удалить файл";
            this.menuDeleteFile.Click += new System.EventHandler(this.menuDeleteFile_Click);
            // 
            // txtOutput
            // 
            this.txtOutput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.txtOutput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOutput.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.txtOutput.ForeColor = System.Drawing.Color.LightGray;
            this.txtOutput.Location = new System.Drawing.Point(12, 489);
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.Size = new System.Drawing.Size(682, 123);
            this.txtOutput.TabIndex = 26;
            this.txtOutput.Text = "";
            this.txtOutput.DetectUrls = true; // Включить обнаружение URL
            this.txtOutput.WordWrap = true;   // Перенос слов
            // 
            // folderBrowserDialog
            // 
            this.folderBrowserDialog.Description = "Select repository directory";
            this.folderBrowserDialog.RootFolder = System.Environment.SpecialFolder.MyDocuments;
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "All files (*.*)|*.*";
            this.openFileDialog.Multiselect = true;
            this.openFileDialog.Title = "Select file(s) to add to repository";
            // 
            // btnOpenUrl
            // 
            this.btnOpenUrl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnOpenUrl.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOpenUrl.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnOpenUrl.Location = new System.Drawing.Point(362, 17);
            this.btnOpenUrl.Name = "btnOpenUrl";
            this.btnOpenUrl.Size = new System.Drawing.Size(80, 23);
            this.btnOpenUrl.TabIndex = 27;
            this.btnOpenUrl.Text = "Open URL";
            this.btnOpenUrl.UseVisualStyleBackColor = false;
            this.btnOpenUrl.Click += new System.EventHandler(this.btnOpenUrl_Click);
            // 
            // btnStatus
            // 
            this.btnStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnStatus.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnStatus.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnStatus.Location = new System.Drawing.Point(362, 106);
            this.btnStatus.Name = "btnStatus";
            this.btnStatus.Size = new System.Drawing.Size(80, 23);
            this.btnStatus.TabIndex = 28;
            this.btnStatus.Text = "Status";
            this.btnStatus.UseVisualStyleBackColor = false;
            this.btnStatus.Click += new System.EventHandler(this.btnStatus_Click);
            // 
            // btnSyncRepository
            // 
            this.btnSyncRepository.BackColor = System.Drawing.Color.Bisque;
            this.btnSyncRepository.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSyncRepository.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSyncRepository.Location = new System.Drawing.Point(276, 106);
            this.btnSyncRepository.Name = "btnSyncRepository";
            this.btnSyncRepository.Size = new System.Drawing.Size(80, 23);
            this.btnSyncRepository.TabIndex = 29;
            this.btnSyncRepository.Text = "Sync Repo";
            this.btnSyncRepository.UseVisualStyleBackColor = false;
            this.btnSyncRepository.Click += new System.EventHandler(this.btnSyncRepository_Click);
            // 
            // lblVersion
            // 
            this.lblVersion.AutoSize = true;
            this.lblVersion.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblVersion.Location = new System.Drawing.Point(9, 59);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(13, 13);
            this.lblVersion.TabIndex = 2;
            this.lblVersion.Text = "v";
            this.lblVersion.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnPasteAndClone);
            this.groupBox2.Controls.Add(this.btnSyncRepository);
            this.groupBox2.Controls.Add(this.btnStatus);
            this.groupBox2.Controls.Add(this.btnClone);
            this.groupBox2.Controls.Add(this.chkShowToken);
            this.groupBox2.Controls.Add(this.txtRepoUrl);
            this.groupBox2.Controls.Add(this.btnSelectRepo);
            this.groupBox2.Controls.Add(this.txtRepoPath);
            this.groupBox2.Controls.Add(this.lblRepoPath);
            this.groupBox2.Controls.Add(this.txtToken);
            this.groupBox2.Controls.Add(this.btnOpenUrl);
            this.groupBox2.Controls.Add(this.lblToken);
            this.groupBox2.Controls.Add(this.lblRepoUrl);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox2.Location = new System.Drawing.Point(12, 103);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(452, 142);
            this.groupBox2.TabIndex = 31;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Git";
            // 
            // btnPasteAndClone
            // 
            this.btnPasteAndClone.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnPasteAndClone.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPasteAndClone.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPasteAndClone.Location = new System.Drawing.Point(104, 106);
            this.btnPasteAndClone.Name = "btnPasteAndClone";
            this.btnPasteAndClone.Size = new System.Drawing.Size(80, 23);
            this.btnPasteAndClone.TabIndex = 30;
            this.btnPasteAndClone.Text = "Force Setup";
            this.btnPasteAndClone.UseVisualStyleBackColor = false;
            this.btnPasteAndClone.Click += new System.EventHandler(this.btnPasteAndClone_Click);
            // 
            // chkShowToken
            // 
            this.chkShowToken.Checked = true;
            this.chkShowToken.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowToken.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.chkShowToken.Location = new System.Drawing.Point(364, 52);
            this.chkShowToken.Name = "chkShowToken";
            this.chkShowToken.Size = new System.Drawing.Size(76, 20);
            this.chkShowToken.TabIndex = 18;
            this.chkShowToken.Text = "visibly";
            this.chkShowToken.CheckedChanged += new System.EventHandler(this.chkShowToken_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtCommitMessage);
            this.groupBox1.Controls.Add(this.lblCommitMessage);
            this.groupBox1.Controls.Add(this.btnPush);
            this.groupBox1.Controls.Add(this.chkAutoDateTime);
            this.groupBox1.Controls.Add(this.btnPull);
            this.groupBox1.Controls.Add(this.btnCommit);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Location = new System.Drawing.Point(12, 370);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(452, 113);
            this.groupBox1.TabIndex = 32;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Commit";
            // 
            // btnOpenCurrentFolder
            // 
            this.btnOpenCurrentFolder.BackColor = System.Drawing.Color.LightSeaGreen;
            this.btnOpenCurrentFolder.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOpenCurrentFolder.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnOpenCurrentFolder.Location = new System.Drawing.Point(9, 108);
            this.btnOpenCurrentFolder.Name = "btnOpenCurrentFolder";
            this.btnOpenCurrentFolder.Size = new System.Drawing.Size(100, 23);
            this.btnOpenCurrentFolder.TabIndex = 30;
            this.btnOpenCurrentFolder.Text = "Current Folder";
            this.btnOpenCurrentFolder.UseVisualStyleBackColor = false;
            this.btnOpenCurrentFolder.Click += new System.EventHandler(this.btnOpenCurrentFolder_Click);
            // 
            // cmbRepositoriesHistory
            // 
            this.cmbRepositoriesHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.cmbRepositoriesHistory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbRepositoriesHistory.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.cmbRepositoriesHistory.FormattingEnabled = true;
            this.cmbRepositoriesHistory.Location = new System.Drawing.Point(40, 21);
            this.cmbRepositoriesHistory.Name = "cmbRepositoriesHistory";
            this.cmbRepositoriesHistory.Size = new System.Drawing.Size(402, 21);
            this.cmbRepositoriesHistory.TabIndex = 26;
            this.cmbRepositoriesHistory.Visible = false;
            this.cmbRepositoriesHistory.SelectedIndexChanged += new System.EventHandler(this.cmbRepositoriesHistory_SelectedIndexChanged);
            // 
            // btnAddCurrentToHistory
            // 
            this.btnAddCurrentToHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnAddCurrentToHistory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddCurrentToHistory.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnAddCurrentToHistory.Location = new System.Drawing.Point(190, 49);
            this.btnAddCurrentToHistory.Name = "btnAddCurrentToHistory";
            this.btnAddCurrentToHistory.Size = new System.Drawing.Size(80, 23);
            this.btnAddCurrentToHistory.TabIndex = 27;
            this.btnAddCurrentToHistory.Text = "Add to";
            this.btnAddCurrentToHistory.UseVisualStyleBackColor = false;
            this.btnAddCurrentToHistory.Click += new System.EventHandler(this.btnAddCurrentToHistory_Click);
            // 
            // btnRemoveFromHistory
            // 
            this.btnRemoveFromHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnRemoveFromHistory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRemoveFromHistory.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnRemoveFromHistory.Location = new System.Drawing.Point(276, 49);
            this.btnRemoveFromHistory.Name = "btnRemoveFromHistory";
            this.btnRemoveFromHistory.Size = new System.Drawing.Size(80, 23);
            this.btnRemoveFromHistory.TabIndex = 28;
            this.btnRemoveFromHistory.Text = "Remove from";
            this.btnRemoveFromHistory.UseVisualStyleBackColor = false;
            this.btnRemoveFromHistory.Click += new System.EventHandler(this.btnRemoveFromHistory_Click);
            // 
            // btnClearHistory
            // 
            this.btnClearHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnClearHistory.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClearHistory.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnClearHistory.Location = new System.Drawing.Point(362, 49);
            this.btnClearHistory.Name = "btnClearHistory";
            this.btnClearHistory.Size = new System.Drawing.Size(80, 23);
            this.btnClearHistory.TabIndex = 29;
            this.btnClearHistory.Text = "Clear History";
            this.btnClearHistory.UseVisualStyleBackColor = false;
            this.btnClearHistory.Click += new System.EventHandler(this.btnClearHistory_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.cmbRepositoriesHistory);
            this.groupBox4.Controls.Add(this.lblRepositoriesHistory);
            this.groupBox4.Controls.Add(this.btnAddCurrentToHistory);
            this.groupBox4.Controls.Add(this.btnClearHistory);
            this.groupBox4.Controls.Add(this.btnRemoveFromHistory);
            this.groupBox4.Controls.Add(this.lblVersion);
            this.groupBox4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox4.Location = new System.Drawing.Point(12, 12);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(452, 84);
            this.groupBox4.TabIndex = 34;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "History";
            // 
            // lblRepositoriesHistory
            // 
            this.lblRepositoriesHistory.AutoSize = true;
            this.lblRepositoriesHistory.ForeColor = System.Drawing.Color.LightGray;
            this.lblRepositoriesHistory.Location = new System.Drawing.Point(8, 24);
            this.lblRepositoriesHistory.Name = "lblRepositoriesHistory";
            this.lblRepositoriesHistory.Size = new System.Drawing.Size(26, 13);
            this.lblRepositoriesHistory.TabIndex = 25;
            this.lblRepositoriesHistory.Text = "RR:";
            this.lblRepositoriesHistory.Visible = false;
            // 
            // lblCurrentPath
            // 
            this.lblCurrentPath.AutoSize = true;
            this.lblCurrentPath.ForeColor = System.Drawing.Color.LightBlue;
            this.lblCurrentPath.Location = new System.Drawing.Point(50, 503);
            this.lblCurrentPath.Name = "lblCurrentPath";
            this.lblCurrentPath.Size = new System.Drawing.Size(70, 13);
            this.lblCurrentPath.TabIndex = 30;
            this.lblCurrentPath.Text = "Current path:";
            // 
            // groupBoxBranches
            // 
            this.groupBoxBranches.Controls.Add(this.btnBackupBranch);
            this.groupBoxBranches.Controls.Add(this.btnSetUpstream);
            this.groupBoxBranches.Controls.Add(this.lblBranches);
            this.groupBoxBranches.Controls.Add(this.cmbBranches);
            this.groupBoxBranches.Controls.Add(this.lblNewBranch);
            this.groupBoxBranches.Controls.Add(this.txtNewBranchName);
            this.groupBoxBranches.Controls.Add(this.btnPushBranch);
            this.groupBoxBranches.Controls.Add(this.btnSwitchBranch);
            this.groupBoxBranches.Controls.Add(this.btnMergeBranch);
            this.groupBoxBranches.Controls.Add(this.btnCreateBranch);
            this.groupBoxBranches.Controls.Add(this.btnDeleteBranch);
            this.groupBoxBranches.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBoxBranches.Location = new System.Drawing.Point(12, 251);
            this.groupBoxBranches.Name = "groupBoxBranches";
            this.groupBoxBranches.Size = new System.Drawing.Size(452, 113);
            this.groupBoxBranches.TabIndex = 35;
            this.groupBoxBranches.TabStop = false;
            this.groupBoxBranches.Text = "Branch Management";
            // 
            // btnBackupBranch
            // 
            this.btnBackupBranch.BackColor = System.Drawing.Color.LightSalmon;
            this.btnBackupBranch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnBackupBranch.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnBackupBranch.Location = new System.Drawing.Point(190, 77);
            this.btnBackupBranch.Name = "btnBackupBranch";
            this.btnBackupBranch.Size = new System.Drawing.Size(80, 23);
            this.btnBackupBranch.TabIndex = 10;
            this.btnBackupBranch.Text = "Backup";
            this.btnBackupBranch.UseVisualStyleBackColor = false;
            this.btnBackupBranch.Click += new System.EventHandler(this.btnBackupBranch_Click);
            // 
            // btnSetUpstream
            // 
            this.btnSetUpstream.BackColor = System.Drawing.Color.Bisque;
            this.btnSetUpstream.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSetUpstream.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSetUpstream.Location = new System.Drawing.Point(362, 77);
            this.btnSetUpstream.Name = "btnSetUpstream";
            this.btnSetUpstream.Size = new System.Drawing.Size(80, 23);
            this.btnSetUpstream.TabIndex = 9;
            this.btnSetUpstream.Text = "UpStream";
            this.btnSetUpstream.UseVisualStyleBackColor = false;
            this.btnSetUpstream.Click += new System.EventHandler(this.btnSetUpstream_Click);
            // 
            // lblBranches
            // 
            this.lblBranches.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblBranches.Location = new System.Drawing.Point(10, 20);
            this.lblBranches.Name = "lblBranches";
            this.lblBranches.Size = new System.Drawing.Size(60, 20);
            this.lblBranches.TabIndex = 0;
            this.lblBranches.Text = "Branches:";
            // 
            // cmbBranches
            // 
            this.cmbBranches.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.cmbBranches.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cmbBranches.ForeColor = System.Drawing.Color.LightGray;
            this.cmbBranches.Location = new System.Drawing.Point(76, 20);
            this.cmbBranches.Name = "cmbBranches";
            this.cmbBranches.Size = new System.Drawing.Size(194, 21);
            this.cmbBranches.TabIndex = 1;
            // 
            // lblNewBranch
            // 
            this.lblNewBranch.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.lblNewBranch.Location = new System.Drawing.Point(10, 47);
            this.lblNewBranch.Name = "lblNewBranch";
            this.lblNewBranch.Size = new System.Drawing.Size(57, 20);
            this.lblNewBranch.TabIndex = 4;
            this.lblNewBranch.Text = "New:";
            // 
            // txtNewBranchName
            // 
            this.txtNewBranchName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.txtNewBranchName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNewBranchName.ForeColor = System.Drawing.Color.LightGray;
            this.txtNewBranchName.Location = new System.Drawing.Point(76, 48);
            this.txtNewBranchName.Name = "txtNewBranchName";
            this.txtNewBranchName.Size = new System.Drawing.Size(194, 20);
            this.txtNewBranchName.TabIndex = 5;
            // 
            // btnPushBranch
            // 
            this.btnPushBranch.BackColor = System.Drawing.Color.Bisque;
            this.btnPushBranch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPushBranch.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnPushBranch.Location = new System.Drawing.Point(276, 77);
            this.btnPushBranch.Name = "btnPushBranch";
            this.btnPushBranch.Size = new System.Drawing.Size(80, 23);
            this.btnPushBranch.TabIndex = 8;
            this.btnPushBranch.Text = "Push Branch";
            this.btnPushBranch.UseVisualStyleBackColor = false;
            this.btnPushBranch.Click += new System.EventHandler(this.btnPushBranch_Click);
            // 
            // btnSwitchBranch
            // 
            this.btnSwitchBranch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(51)))));
            this.btnSwitchBranch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSwitchBranch.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnSwitchBranch.Location = new System.Drawing.Point(276, 19);
            this.btnSwitchBranch.Name = "btnSwitchBranch";
            this.btnSwitchBranch.Size = new System.Drawing.Size(80, 23);
            this.btnSwitchBranch.TabIndex = 2;
            this.btnSwitchBranch.Text = "Switch to";
            this.btnSwitchBranch.UseVisualStyleBackColor = false;
            // 
            // btnMergeBranch
            // 
            this.btnMergeBranch.BackColor = System.Drawing.Color.SteelBlue;
            this.btnMergeBranch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnMergeBranch.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnMergeBranch.Location = new System.Drawing.Point(362, 19);
            this.btnMergeBranch.Name = "btnMergeBranch";
            this.btnMergeBranch.Size = new System.Drawing.Size(80, 23);
            this.btnMergeBranch.TabIndex = 3;
            this.btnMergeBranch.Text = "Merge";
            this.btnMergeBranch.UseVisualStyleBackColor = false;
            // 
            // btnCreateBranch
            // 
            this.btnCreateBranch.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.btnCreateBranch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCreateBranch.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnCreateBranch.Location = new System.Drawing.Point(276, 47);
            this.btnCreateBranch.Name = "btnCreateBranch";
            this.btnCreateBranch.Size = new System.Drawing.Size(80, 23);
            this.btnCreateBranch.TabIndex = 6;
            this.btnCreateBranch.Text = "Create";
            this.btnCreateBranch.UseVisualStyleBackColor = false;
            // 
            // btnDeleteBranch
            // 
            this.btnDeleteBranch.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteBranch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnDeleteBranch.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnDeleteBranch.Location = new System.Drawing.Point(362, 48);
            this.btnDeleteBranch.Name = "btnDeleteBranch";
            this.btnDeleteBranch.Size = new System.Drawing.Size(80, 23);
            this.btnDeleteBranch.TabIndex = 7;
            this.btnDeleteBranch.Text = "Delete";
            this.btnDeleteBranch.UseVisualStyleBackColor = false;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.btnOpenCurrentFolder);
            this.groupBox5.Controls.Add(this.lblFileName);
            this.groupBox5.Controls.Add(this.btnDeleteFile);
            this.groupBox5.Controls.Add(this.btnAddSelectedFiles);
            this.groupBox5.Controls.Add(this.btnAddExternalFile);
            this.groupBox5.Controls.Add(this.txtFileName);
            this.groupBox5.Controls.Add(this.btnAdd);
            this.groupBox5.Controls.Add(this.btnRefreshFiles);
            this.groupBox5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox5.Location = new System.Drawing.Point(471, 73);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(225, 145);
            this.groupBox5.TabIndex = 36;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Files";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(26)))), ((int)(((byte)(26)))));
            this.ClientSize = new System.Drawing.Size(706, 627);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.grpSettings);
            this.Controls.Add(this.groupBoxBranches);
            this.Controls.Add(this.lblFiles);
            this.Controls.Add(this.chkSelectAll);
            this.Controls.Add(this.lblSelectedCount);
            this.Controls.Add(this.lstFiles);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WinVerse2";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpSettings.ResumeLayout(false);
            this.contextMenuFiles.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBoxBranches.ResumeLayout(false);
            this.groupBoxBranches.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        private Button btnOpenUrl;
        private Button btnStatus;
        private Timer statusTimer;
        private Button btnSyncRepository;
        private Label lblVersion;
        private GroupBox groupBox2;
        private GroupBox groupBox1;
        private GroupBox groupBox4;
        private Label lblRepositoriesHistory;

        private ToolStripMenuItem menuOpenInExplorer;

        private Label lblCurrentPath;
        private Button btnOpenCurrentFolder;
        private CheckBox chkShowToken;
        private Button btnPasteAndClone;

        //2510
        private ComboBox cmbBranches;
        private TextBox txtNewBranchName;
        private Button btnCreateBranch;
        private Button btnDeleteBranch;
        private Button btnSwitchBranch;
        private Button btnMergeBranch;
        private Label lblBranches;
        private Label lblNewBranch;
        private GroupBox groupBoxBranches;
        private Button btnPushBranch;
        private Button btnSetUpstream;
        private GroupBox groupBox5;
        private Button btnBackupBranch;
    }
}