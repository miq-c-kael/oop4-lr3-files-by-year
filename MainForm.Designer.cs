#nullable enable
namespace FilesByYear;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private Label labelSource = null!;
    private TextBox txtSource = null!;
    private Button btnBrowseSource = null!;
    private Label labelDest = null!;
    private TextBox txtDestination = null!;
    private Button btnBrowseDest = null!;
    private Label labelParallel = null!;
    private NumericUpDown numParallelism = null!;
    private CheckBox chkRecursive = null!;
    private Button btnStart = null!;
    private Button btnCancel = null!;
    private ProgressBar progressBar = null!;
    private Label labelStatus = null!;

    private void InitializeComponent()
    {
        labelSource = new Label();
        txtSource = new TextBox();
        btnBrowseSource = new Button();
        labelDest = new Label();
        txtDestination = new TextBox();
        btnBrowseDest = new Button();
        labelParallel = new Label();
        numParallelism = new NumericUpDown();
        chkRecursive = new CheckBox();
        btnStart = new Button();
        btnCancel = new Button();
        progressBar = new ProgressBar();
        labelStatus = new Label();

        ((System.ComponentModel.ISupportInitialize)numParallelism).BeginInit();
        SuspendLayout();

        labelSource.Location = new Point(12, 15);
        labelSource.Size = new Size(100, 22);
        labelSource.Text = "Источник:";
        labelSource.TextAlign = ContentAlignment.MiddleRight;

        txtSource.Location = new Point(118, 14);
        txtSource.Size = new Size(440, 23);

        btnBrowseSource.Location = new Point(564, 12);
        btnBrowseSource.Size = new Size(110, 27);
        btnBrowseSource.Text = "Обзор...";
        btnBrowseSource.Click += btnBrowseSource_Click;

        labelDest.Location = new Point(12, 45);
        labelDest.Size = new Size(100, 22);
        labelDest.Text = "Приёмник:";
        labelDest.TextAlign = ContentAlignment.MiddleRight;

        txtDestination.Location = new Point(118, 44);
        txtDestination.Size = new Size(440, 23);

        btnBrowseDest.Location = new Point(564, 42);
        btnBrowseDest.Size = new Size(110, 27);
        btnBrowseDest.Text = "Обзор...";
        btnBrowseDest.Click += btnBrowseDest_Click;

        labelParallel.Location = new Point(12, 80);
        labelParallel.Size = new Size(140, 22);
        labelParallel.Text = "Потоков копирования:";
        labelParallel.TextAlign = ContentAlignment.MiddleLeft;

        numParallelism.Location = new Point(158, 79);
        numParallelism.Size = new Size(70, 23);
        numParallelism.Minimum = 1;
        numParallelism.Maximum = 32;
        numParallelism.Value = 4;

        chkRecursive.Location = new Point(250, 80);
        chkRecursive.Size = new Size(260, 22);
        chkRecursive.Text = "Включать подпапки источника";

        btnStart.Location = new Point(12, 115);
        btnStart.Size = new Size(150, 32);
        btnStart.Text = "Сортировать";
        btnStart.Click += btnStart_Click;

        btnCancel.Location = new Point(170, 115);
        btnCancel.Size = new Size(120, 32);
        btnCancel.Text = "Отмена";
        btnCancel.Click += btnCancel_Click;

        progressBar.Location = new Point(12, 155);
        progressBar.Size = new Size(662, 22);

        labelStatus.Location = new Point(12, 185);
        labelStatus.Size = new Size(662, 40);
        labelStatus.Text = "Выберите папки и нажмите «Сортировать»";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(686, 235);
        Controls.Add(labelSource);
        Controls.Add(txtSource);
        Controls.Add(btnBrowseSource);
        Controls.Add(labelDest);
        Controls.Add(txtDestination);
        Controls.Add(btnBrowseDest);
        Controls.Add(labelParallel);
        Controls.Add(numParallelism);
        Controls.Add(chkRecursive);
        Controls.Add(btnStart);
        Controls.Add(btnCancel);
        Controls.Add(progressBar);
        Controls.Add(labelStatus);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ЛР 3 — Сортировка файлов по году создания (вариант 8)";

        ((System.ComponentModel.ISupportInitialize)numParallelism).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
