using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia.Controls;

namespace notatnik;

public partial class MainWindow : Window
{
    private static readonly string DataDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Notatnik");
    private static readonly string NotesFilePath = Path.Combine(DataDirectory, "notatki.json");
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        Loaded += Window_OnLoaded;
    }

    public ObservableCollection<Note> Notes { get; } = [];

    private async void Window_OnLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            if (!File.Exists(NotesFilePath))
            {
                StatusText.Text = "Możesz zapisać swoją pierwszą notatkę.";
                return;
            }

            var json = await File.ReadAllTextAsync(NotesFilePath);
            var savedNotes = JsonSerializer.Deserialize<List<Note>>(json, JsonOptions) ?? [];
            foreach (var note in savedNotes.OrderByDescending(note => note.CreatedAt))
            {
                Notes.Add(note);
            }

            StatusText.Text = Notes.Count == 0
                ? "Możesz zapisać swoją pierwszą notatkę."
                : $"Wczytano notatek: {Notes.Count}.";
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or JsonException)
        {
            StatusText.Text = $"Nie udało się wczytać notatek: {exception.Message}";
            SaveButton.IsEnabled = false;
        }
    }

    private async void SaveButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var title = TitleInput.Text?.Trim();
        var content = ContentInput.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            StatusText.Text = "Wpisz tytuł notatki.";
            TitleInput.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            StatusText.Text = "Wpisz treść notatki.";
            ContentInput.Focus();
            return;
        }

        var note = new Note
        {
            Title = title,
            Content = content,
            CreatedAt = DateTimeOffset.UtcNow
        };
        var updatedNotes = Notes.Prepend(note).ToList();

        try
        {
            Directory.CreateDirectory(DataDirectory);
            var json = JsonSerializer.Serialize(updatedNotes, JsonOptions);
            await File.WriteAllTextAsync(NotesFilePath, json);

            Notes.Insert(0, note);
            TitleInput.Text = string.Empty;
            ContentInput.Text = string.Empty;
            StatusText.Text = "Notatka została zapisana.";
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException)
        {
            StatusText.Text = $"Nie udało się zapisać notatki: {exception.Message}";
        }
    }
}

public sealed class Note
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }

    [JsonIgnore]
    public string DisplayDate => CreatedAt.ToLocalTime().ToString("dd.MM.yyyy, HH:mm");
}