using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace notatnik;

public static class NotesFileStore
{
    private static readonly Regex HeaderPattern = new(
        @"^## (?<date>\d{4}-\d{2}-\d{2} \d{2}:\d{2}) — (?<title>[^\r\n]+)\r?$",
        RegexOptions.Multiline | RegexOptions.CultureInvariant);

    public static string GetDefaultPath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (File.Exists(Path.Combine(directory.FullName, "notatnik.csproj")))
            {
                return Path.Combine(directory.FullName, "notatki.md");
            }

            directory = directory.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "notatki.md");
    }

    public static async Task<List<Note>> LoadAsync(string path)
    {
        if (!File.Exists(path))
        {
            return [];
        }

        var content = await File.ReadAllTextAsync(path, Encoding.UTF8);
        var headers = HeaderPattern.Matches(content);
        if (headers.Count == 0 && !string.IsNullOrWhiteSpace(content))
        {
            throw new FormatException("Plik zawiera tekst, którego nie rozpoznano jako notatki.");
        }

        if (headers.Count > 0 && !string.IsNullOrWhiteSpace(content[..headers[0].Index]))
        {
            throw new FormatException("Plik zawiera tekst przed pierwszą notatką.");
        }

        var notes = new List<Note>(headers.Count);

        for (var index = 0; index < headers.Count; index++)
        {
            var header = headers[index];
            var dateText = header.Groups["date"].Value;
            if (!DateTime.TryParseExact(
                    dateText,
                    "yyyy-MM-dd HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeLocal,
                    out var date))
            {
                throw new FormatException($"Niepoprawna data wpisu: {dateText}.");
            }

            var bodyStart = header.Index + header.Length;
            var bodyEnd = index + 1 < headers.Count ? headers[index + 1].Index : content.Length;
            var body = content[bodyStart..bodyEnd].Trim('\r', '\n');
            if (body.StartsWith(Environment.NewLine, StringComparison.Ordinal))
            {
                body = body[Environment.NewLine.Length..];
            }

            notes.Add(new Note
            {
                Title = header.Groups["title"].Value,
                Content = body,
                CreatedAt = new DateTimeOffset(date)
            });
        }

        return notes;
    }

    public static async Task SaveAsync(string path, IReadOnlyList<Note> notes)
    {
        var directory = Path.GetDirectoryName(path)
            ?? throw new ArgumentException("Ścieżka pliku notatek musi zawierać folder.", nameof(path));
        Directory.CreateDirectory(directory);

        var content = new StringBuilder();
        for (var index = 0; index < notes.Count; index++)
        {
            if (index > 0)
            {
                content.AppendLine();
            }

            var note = notes[index];
            content.Append("## ")
                .Append(note.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture))
                .Append(" — ")
                .AppendLine(note.Title);
            content.Append(note.Content.TrimEnd('\r', '\n'));
            content.AppendLine();
        }

        var temporaryPath = Path.Combine(directory, $".notatki-{Guid.NewGuid():N}.tmp");
        try
        {
            await File.WriteAllTextAsync(temporaryPath, content.ToString(), new UTF8Encoding(false));
            File.Move(temporaryPath, path, overwrite: true);
        }
        finally
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
    }
}
