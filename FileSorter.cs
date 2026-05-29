namespace FilesByYear;

public readonly record struct SortStats(int TotalFiles, int Copied, long TotalBytes);

/// <summary>
/// Сортировка файлов по году создания: копирует каждый файл из исходной папки
/// в подпапку <c>{destination}/{YYYY}/</c>
/// Операция асинхронна (async/await + CopyToAsync), поддерживает прогресс и отмену.
/// </summary>
public sealed class FileSorter
{
    private readonly int _parallelism;
    private readonly bool _recursive;

    public FileSorter(int parallelism = 4, bool recursive = false)
    {
        if (parallelism <= 0) throw new ArgumentException("parallelism должен быть положительным");
        _parallelism = parallelism;
        _recursive = recursive;
    }

    public async Task<SortStats> SortByYearAsync(
        string source,
        string destination,
        IProgress<(int copied, int total, string lastFile)>? progress,
        CancellationToken ct)
    {
        if (!Directory.Exists(source))
            throw new DirectoryNotFoundException($"Папка-источник не найдена: {source}");
        Directory.CreateDirectory(destination);

        var option = _recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        var files = Directory.GetFiles(source, "*", option);
        var total = files.Length;
        if (total == 0) return new SortStats(0, 0, 0);

        var copied = 0;
        long totalBytes = 0;

        var opts = new ParallelOptions
        {
            MaxDegreeOfParallelism = _parallelism,
            CancellationToken = ct,
        };

        await Parallel.ForEachAsync(files, opts, async (filePath, token) =>
        {
            var info = new FileInfo(filePath);
            // По «дате создания» 
            var year = info.CreationTime.Year;
            var yearDir = Path.Combine(destination, year.ToString());

            // Directory.CreateDirectory потокобезопасен и идемпотентен.
            Directory.CreateDirectory(yearDir);

            var destPath = Path.Combine(yearDir, info.Name);
            destPath = MakeUniqueIfExists(destPath);

            await CopyFileAsync(filePath, destPath, token);

            var done = Interlocked.Increment(ref copied);
            Interlocked.Add(ref totalBytes, info.Length);
            progress?.Report((done, total, info.Name));
        });

        return new SortStats(total, copied, totalBytes);
    }

    private static async Task CopyFileAsync(string source, string destination, CancellationToken ct)
    {
        const int bufferSize = 81920;
        await using var src = new FileStream(source, FileMode.Open, FileAccess.Read,
            FileShare.Read, bufferSize, useAsync: true);
        await using var dst = new FileStream(destination, FileMode.CreateNew, FileAccess.Write,
            FileShare.None, bufferSize, useAsync: true);
        await src.CopyToAsync(dst, bufferSize, ct);
    }

    /// <summary>
    /// Если файл с таким именем уже существует — добавляет суффикс " (1)", " (2)", ...
    /// Это безопаснее, чем перезаписывать или падать.
    /// </summary>
    private static string MakeUniqueIfExists(string path)
    {
        if (!File.Exists(path)) return path;

        var dir = Path.GetDirectoryName(path)!;
        var name = Path.GetFileNameWithoutExtension(path);
        var ext = Path.GetExtension(path);
        for (int i = 1; ; i++)
        {
            var candidate = Path.Combine(dir, $"{name} ({i}){ext}");
            if (!File.Exists(candidate)) return candidate;
        }
    }
}
