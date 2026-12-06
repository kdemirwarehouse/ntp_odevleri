namespace ImageClassifier.App;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlTop = new Panel();
        btnLoadModel = new Button();
        lblModel = new Label();
        tabs = new TabControl();
        tabSingle = new TabPage();
        grpImage = new GroupBox();
        picImage = new PictureBox();
        btnSelectImage = new Button();
        btnPredict = new Button();
        grpResult = new GroupBox();
        lblPredicted = new Label();
        lblConfidence = new Label();
        barConfidence = new ProgressBar();
        lblNote = new Label();
        gridScores = new DataGridView();
        colScoreClass = new DataGridViewTextBoxColumn();
        colScorePercent = new DataGridViewTextBoxColumn();
        colScoreBar = new DataGridViewTextBoxColumn();
        btnSaveSingle = new Button();
        tabBatch = new TabPage();
        pnlBatchTop = new Panel();
        txtFolder = new TextBox();
        btnBrowseFolder = new Button();
        chkRecursive = new CheckBox();
        btnRunBatch = new Button();
        btnCancelBatch = new Button();
        pnlBatchBottom = new Panel();
        barBatch = new ProgressBar();
        lblBatchSummary = new Label();
        btnSaveBatch = new Button();
        picBatchPreview = new PictureBox();
        gridBatch = new DataGridView();
        colBFile = new DataGridViewTextBoxColumn();
        colBLabel = new DataGridViewTextBoxColumn();
        colBConf = new DataGridViewTextBoxColumn();
        colBSecond = new DataGridViewTextBoxColumn();
        status = new StatusStrip();
        lblStatus = new ToolStripStatusLabel();
        tip = new ToolTip(components);

        pnlTop.SuspendLayout();
        tabs.SuspendLayout();
        tabSingle.SuspendLayout();
        grpImage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
        grpResult.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)gridScores).BeginInit();
        tabBatch.SuspendLayout();
        pnlBatchTop.SuspendLayout();
        pnlBatchBottom.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picBatchPreview).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridBatch).BeginInit();
        status.SuspendLayout();
        SuspendLayout();

        // pnlTop
        pnlTop.Dock = DockStyle.Top;
        pnlTop.Height = 46;
        pnlTop.Padding = new Padding(12, 8, 12, 6);
        pnlTop.BackColor = Color.FromArgb(32, 41, 64);
        pnlTop.Controls.Add(btnLoadModel);
        pnlTop.Controls.Add(lblModel);

        // lblModel
        lblModel.Dock = DockStyle.Fill;
        lblModel.ForeColor = Color.White;
        lblModel.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblModel.TextAlign = ContentAlignment.MiddleLeft;
        lblModel.Text = "Model: yüklenmedi";

        // btnLoadModel
        btnLoadModel.Dock = DockStyle.Right;
        btnLoadModel.Width = 140;
        btnLoadModel.Text = "Model Yükle...";
        btnLoadModel.FlatStyle = FlatStyle.Flat;
        btnLoadModel.ForeColor = Color.White;
        btnLoadModel.FlatAppearance.BorderColor = Color.FromArgb(120, 140, 190);
        btnLoadModel.Click += btnLoadModel_Click;
        tip.SetToolTip(btnLoadModel, "Eğitilmiş bir ML.NET model dosyası (.zip) seçin");

        // tabs
        tabs.Dock = DockStyle.Fill;
        tabs.Padding = new Point(18, 6);
        tabs.Controls.Add(tabSingle);
        tabs.Controls.Add(tabBatch);

        // tabSingle
        tabSingle.Text = "Tek Görüntü Tahmini";
        tabSingle.Padding = new Padding(10);
        tabSingle.UseVisualStyleBackColor = true;
        tabSingle.Controls.Add(grpResult);
        tabSingle.Controls.Add(grpImage);

        // grpImage
        grpImage.Dock = DockStyle.Left;
        grpImage.Width = 470;
        grpImage.Text = "Seçilen görüntü";
        grpImage.Padding = new Padding(10);
        grpImage.Controls.Add(picImage);
        grpImage.Controls.Add(btnSelectImage);
        grpImage.Controls.Add(btnPredict);

        // picImage
        picImage.Dock = DockStyle.Fill;
        picImage.BorderStyle = BorderStyle.FixedSingle;
        picImage.SizeMode = PictureBoxSizeMode.Zoom;
        picImage.BackColor = Color.FromArgb(245, 246, 250);
        picImage.AllowDrop = true;
        picImage.DragEnter += picImage_DragEnter;
        picImage.DragDrop += picImage_DragDrop;
        tip.SetToolTip(picImage, "Bir görüntü dosyasını buraya sürükleyip bırakabilirsiniz");

        // btnSelectImage
        btnSelectImage.Dock = DockStyle.Bottom;
        btnSelectImage.Height = 40;
        btnSelectImage.Text = "Görüntü Seç...";
        btnSelectImage.Click += btnSelectImage_Click;

        // btnPredict
        btnPredict.Dock = DockStyle.Bottom;
        btnPredict.Height = 44;
        btnPredict.Text = "Tahmin Et";
        btnPredict.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnPredict.BackColor = Color.FromArgb(46, 125, 50);
        btnPredict.ForeColor = Color.White;
        btnPredict.FlatStyle = FlatStyle.Flat;
        btnPredict.Enabled = false;
        btnPredict.Click += btnPredict_Click;

        // grpResult
        grpResult.Dock = DockStyle.Fill;
        grpResult.Text = "Tahmin sonucu";
        grpResult.Padding = new Padding(14);
        grpResult.Controls.Add(gridScores);
        grpResult.Controls.Add(btnSaveSingle);
        grpResult.Controls.Add(lblNote);
        grpResult.Controls.Add(barConfidence);
        grpResult.Controls.Add(lblConfidence);
        grpResult.Controls.Add(lblPredicted);

        // lblPredicted
        lblPredicted.Dock = DockStyle.Top;
        lblPredicted.Height = 56;
        lblPredicted.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
        lblPredicted.TextAlign = ContentAlignment.MiddleLeft;
        lblPredicted.Text = "—";

        // lblConfidence
        lblConfidence.Dock = DockStyle.Top;
        lblConfidence.Height = 28;
        lblConfidence.Font = new Font("Segoe UI", 12F);
        lblConfidence.TextAlign = ContentAlignment.MiddleLeft;
        lblConfidence.Text = "Güven skoru: —";

        // barConfidence
        barConfidence.Dock = DockStyle.Top;
        barConfidence.Height = 22;
        barConfidence.Maximum = 1000;
        barConfidence.Style = ProgressBarStyle.Continuous;

        // lblNote
        lblNote.Dock = DockStyle.Top;
        lblNote.Height = 30;
        lblNote.ForeColor = Color.DimGray;
        lblNote.TextAlign = ContentAlignment.MiddleLeft;
        lblNote.Text = "Bir görüntü seçip \"Tahmin Et\" düğmesine basın.";

        // btnSaveSingle
        btnSaveSingle.Dock = DockStyle.Bottom;
        btnSaveSingle.Height = 38;
        btnSaveSingle.Text = "Bu Sonucu Kaydet (CSV / JSON)...";
        btnSaveSingle.Enabled = false;
        btnSaveSingle.Click += btnSaveSingle_Click;

        // gridScores
        gridScores.Dock = DockStyle.Fill;
        gridScores.AllowUserToAddRows = false;
        gridScores.AllowUserToDeleteRows = false;
        gridScores.AllowUserToResizeRows = false;
        gridScores.ReadOnly = true;
        gridScores.RowHeadersVisible = false;
        gridScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridScores.BackgroundColor = Color.White;
        gridScores.BorderStyle = BorderStyle.None;
        gridScores.RowTemplate.Height = 30;
        gridScores.ColumnHeadersHeight = 32;
        gridScores.EnableHeadersVisualStyles = false;
        gridScores.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 236, 245);
        gridScores.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gridScores.Columns.AddRange(new DataGridViewColumn[] { colScoreClass, colScorePercent, colScoreBar });
        gridScores.CellPainting += gridScores_CellPainting;

        colScoreClass.HeaderText = "Sınıf";
        colScoreClass.Width = 150;
        colScorePercent.HeaderText = "Olasılık";
        colScorePercent.Width = 90;
        colScoreBar.HeaderText = "Dağılım";
        colScoreBar.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

        // tabBatch
        tabBatch.Text = "Toplu Tahmin (Klasör)";
        tabBatch.Padding = new Padding(10);
        tabBatch.UseVisualStyleBackColor = true;
        tabBatch.Controls.Add(gridBatch);
        tabBatch.Controls.Add(picBatchPreview);
        tabBatch.Controls.Add(pnlBatchBottom);
        tabBatch.Controls.Add(pnlBatchTop);

        // pnlBatchTop
        pnlBatchTop.Dock = DockStyle.Top;
        pnlBatchTop.Height = 76;
        pnlBatchTop.Controls.Add(btnCancelBatch);
        pnlBatchTop.Controls.Add(btnRunBatch);
        pnlBatchTop.Controls.Add(chkRecursive);
        pnlBatchTop.Controls.Add(btnBrowseFolder);
        pnlBatchTop.Controls.Add(txtFolder);

        // txtFolder
        txtFolder.Location = new Point(0, 6);
        txtFolder.Width = 640;
        txtFolder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtFolder.ReadOnly = true;
        txtFolder.PlaceholderText = "Tahmin edilecek görüntülerin bulunduğu klasörü seçin...";

        // btnBrowseFolder
        btnBrowseFolder.Location = new Point(652, 4);
        btnBrowseFolder.Size = new Size(150, 30);
        btnBrowseFolder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseFolder.Text = "Klasör Seç...";
        btnBrowseFolder.Click += btnBrowseFolder_Click;

        // chkRecursive
        chkRecursive.Location = new Point(0, 44);
        chkRecursive.AutoSize = true;
        chkRecursive.Text = "Alt klasörleri de tara";

        // btnRunBatch
        btnRunBatch.Location = new Point(652, 38);
        btnRunBatch.Size = new Size(150, 34);
        btnRunBatch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRunBatch.Text = "Toplu Tahmin Et";
        btnRunBatch.BackColor = Color.FromArgb(46, 125, 50);
        btnRunBatch.ForeColor = Color.White;
        btnRunBatch.FlatStyle = FlatStyle.Flat;
        btnRunBatch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRunBatch.Enabled = false;
        btnRunBatch.Click += btnRunBatch_Click;

        // btnCancelBatch
        btnCancelBatch.Location = new Point(540, 38);
        btnCancelBatch.Size = new Size(100, 34);
        btnCancelBatch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancelBatch.Text = "İptal";
        btnCancelBatch.Enabled = false;
        btnCancelBatch.Click += btnCancelBatch_Click;

        // pnlBatchBottom
        pnlBatchBottom.Dock = DockStyle.Bottom;
        pnlBatchBottom.Height = 78;
        pnlBatchBottom.Controls.Add(btnSaveBatch);
        pnlBatchBottom.Controls.Add(lblBatchSummary);
        pnlBatchBottom.Controls.Add(barBatch);

        // barBatch
        barBatch.Dock = DockStyle.Top;
        barBatch.Height = 20;
        barBatch.Style = ProgressBarStyle.Continuous;

        // lblBatchSummary
        lblBatchSummary.Dock = DockStyle.Fill;
        lblBatchSummary.TextAlign = ContentAlignment.MiddleLeft;
        lblBatchSummary.Text = "Henüz toplu tahmin yapılmadı.";

        // btnSaveBatch
        btnSaveBatch.Dock = DockStyle.Right;
        btnSaveBatch.Width = 260;
        btnSaveBatch.Text = "Sonuçları Dosyaya Kaydet (CSV / JSON)...";
        btnSaveBatch.Enabled = false;
        btnSaveBatch.Click += btnSaveBatch_Click;

        // picBatchPreview
        picBatchPreview.Dock = DockStyle.Right;
        picBatchPreview.Width = 300;
        picBatchPreview.BorderStyle = BorderStyle.FixedSingle;
        picBatchPreview.SizeMode = PictureBoxSizeMode.Zoom;
        picBatchPreview.BackColor = Color.FromArgb(245, 246, 250);

        // gridBatch
        gridBatch.Dock = DockStyle.Fill;
        gridBatch.AllowUserToAddRows = false;
        gridBatch.AllowUserToDeleteRows = false;
        gridBatch.ReadOnly = true;
        gridBatch.RowHeadersVisible = false;
        gridBatch.MultiSelect = false;
        gridBatch.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridBatch.BackgroundColor = Color.White;
        gridBatch.BorderStyle = BorderStyle.None;
        gridBatch.EnableHeadersVisualStyles = false;
        gridBatch.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(232, 236, 245);
        gridBatch.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        gridBatch.Columns.AddRange(new DataGridViewColumn[] { colBFile, colBLabel, colBConf, colBSecond });
        gridBatch.SelectionChanged += gridBatch_SelectionChanged;

        colBFile.HeaderText = "Dosya";
        colBFile.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colBFile.FillWeight = 40;
        colBLabel.HeaderText = "Tahmin";
        colBLabel.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colBLabel.FillWeight = 20;
        colBConf.HeaderText = "Güven";
        colBConf.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colBConf.FillWeight = 14;
        colBSecond.HeaderText = "İkinci olası sınıf";
        colBSecond.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colBSecond.FillWeight = 26;

        // status
        status.Items.Add(lblStatus);
        lblStatus.Text = "Hazır";

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 640);
        MinimumSize = new Size(960, 600);
        Text = "YMH219 – ML.NET Görüntü Sınıflandırıcı";
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5F);
        Controls.Add(tabs);
        Controls.Add(pnlTop);
        Controls.Add(status);
        Load += MainForm_Load;
        FormClosed += MainForm_FormClosed;

        pnlTop.ResumeLayout(false);
        tabs.ResumeLayout(false);
        tabSingle.ResumeLayout(false);
        grpImage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
        grpResult.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)gridScores).EndInit();
        tabBatch.ResumeLayout(false);
        pnlBatchTop.ResumeLayout(false);
        pnlBatchTop.PerformLayout();
        pnlBatchBottom.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picBatchPreview).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridBatch).EndInit();
        status.ResumeLayout(false);
        status.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Panel pnlTop = null!;
    private Button btnLoadModel = null!;
    private Label lblModel = null!;
    private TabControl tabs = null!;
    private TabPage tabSingle = null!;
    private GroupBox grpImage = null!;
    private PictureBox picImage = null!;
    private Button btnSelectImage = null!;
    private Button btnPredict = null!;
    private GroupBox grpResult = null!;
    private Label lblPredicted = null!;
    private Label lblConfidence = null!;
    private ProgressBar barConfidence = null!;
    private Label lblNote = null!;
    private DataGridView gridScores = null!;
    private DataGridViewTextBoxColumn colScoreClass = null!;
    private DataGridViewTextBoxColumn colScorePercent = null!;
    private DataGridViewTextBoxColumn colScoreBar = null!;
    private Button btnSaveSingle = null!;
    private TabPage tabBatch = null!;
    private Panel pnlBatchTop = null!;
    private TextBox txtFolder = null!;
    private Button btnBrowseFolder = null!;
    private CheckBox chkRecursive = null!;
    private Button btnRunBatch = null!;
    private Button btnCancelBatch = null!;
    private Panel pnlBatchBottom = null!;
    private ProgressBar barBatch = null!;
    private Label lblBatchSummary = null!;
    private Button btnSaveBatch = null!;
    private PictureBox picBatchPreview = null!;
    private DataGridView gridBatch = null!;
    private DataGridViewTextBoxColumn colBFile = null!;
    private DataGridViewTextBoxColumn colBLabel = null!;
    private DataGridViewTextBoxColumn colBConf = null!;
    private DataGridViewTextBoxColumn colBSecond = null!;
    private StatusStrip status = null!;
    private ToolStripStatusLabel lblStatus = null!;
    private ToolTip tip = null!;
}
