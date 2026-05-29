using System.Diagnostics;

namespace FilesByYear;

public partial class MainForm : Form
{
    private CancellationTokenSource? _cts;

    public MainForm()
    {
        InitializeComponent();
        UpdateButtons(running: false);
    }

    private void btnBrowseSource_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog { Description = "Выберите папку-источник" };
        if (dlg.ShowDialog(this) == DialogResult.OK) txtSource.Text = dlg.SelectedPath;
    }

    private void btnBrowseDest_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog { Description = "Выберите целевую папку" };
        if (dlg.ShowDialog(this) == DialogResult.OK) txtDestination.Text = dlg.SelectedPath;
    }

    private async void btnStart_Click(object? sender, EventArgs e)
    {
        var source = txtSource.Text.Trim();
        var dest = txtDestination.Text.Trim();
        if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(dest))
        {
            MessageBox.Show("Укажите обе папки", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        if (string.Equals(Path.GetFullPath(source), Path.GetFullPath(dest), StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Источник и приёмник не должны совпадать", "Ошибка",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _cts = new CancellationTokenSource();
        UpdateButtons(running: true);
        progressBar.Value = 0;
        progressBar.Maximum = 100;
        labelStatus.Text = "Запуск...";

        // Progress<T> захватывает SynchronizationContext UI-потока, поэтому
        // обновления приходят на UI без явного Invoke — это идиоматичный шаблон .NET.
        var progress = new Progress<(int copied, int total, string lastFile)>(p =>
        {
            progressBar.Maximum = Math.Max(1, p.total);
            progressBar.Value = Math.Min(p.copied, progressBar.Maximum);
            labelStatus.Text = $"Скопировано {p.copied}/{p.total}: {p.lastFile}";
        });

        var sorter = new FileSorter(parallelism: (int)numParallelism.Value, recursive: chkRecursive.Checked);
        var sw = Stopwatch.StartNew();
        try
        {
            var stats = await sorter.SortByYearAsync(source, dest, progress, _cts.Token);
            sw.Stop();
            labelStatus.Text = $"Готово: {stats.Copied}/{stats.TotalFiles} файлов, {FormatBytes(stats.TotalBytes)} за {sw.ElapsedMilliseconds} мс";
        }
        catch (OperationCanceledException)
        {
            labelStatus.Text = "Отменено пользователем";
        }
        catch (Exception ex)
        {
            labelStatus.Text = "Ошибка: " + ex.Message;
        }
        finally
        {
            UpdateButtons(running: false);
            _cts?.Dispose();
            _cts = null;
        }
    }

    private void btnCancel_Click(object? sender, EventArgs e) => _cts?.Cancel();

    private void UpdateButtons(bool running)
    {
        btnStart.Enabled = !running;
        btnCancel.Enabled = running;
        btnBrowseSource.Enabled = !running;
        btnBrowseDest.Enabled = !running;
        txtSource.ReadOnly = running;
        txtDestination.ReadOnly = running;
        numParallelism.Enabled = !running;
        chkRecursive.Enabled = !running;
    }

    private static string FormatBytes(long bytes)
    {
        string[] units = { "Б", "КБ", "МБ", "ГБ" };
        double size = bytes;
        int u = 0;
        while (size >= 1024 && u < units.Length - 1) { size /= 1024; u++; }
        return $"{size:F2} {units[u]}";
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _cts?.Cancel();
        base.OnFormClosing(e);
    }
}
