using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Avalonia.Controls;

namespace notatnik;

public partial class MainWindow : Window
{
    private static readonly string NotesFilePath = NotesFileStore.GetDefaultPath();
    private bool _canSave = true;
    private bool _isSaving;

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

            var savedNotes = await NotesFileStore.LoadAsync(NotesFilePath);
            foreach (var note in savedNotes.OrderByDescending(note => note.CreatedAt))
            {
                Notes.Add(note);
            }

            StatusText.Text = Notes.Count == 0
                ? "Możesz zapisać swoją pierwszą notatkę."
                : $"Wczytano notatek: {Notes.Count}.";
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or FormatException)
        {
            StatusText.Text = $"Nie udało się wczytać notatek: {exception.Message}";
            _canSave = false;
            SaveButton.IsEnabled = false;
        }
    }

    private async void SaveButton_OnClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (!_canSave || _isSaving)
        {
            return;
        }

        var title = TitleInput.Text?.Trim();
        var content = ContentInput.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(title))
        {
            StatusText.Text = "Wpisz tytuł notatki.";
            TitleInput.Focus();
            return;
        }

        var note = new Note
        {
            Title = title.Replace("\r", " ").Replace("\n", " "),
            Content = content,
            CreatedAt = DateTimeOffset.Now
        };
        var updatedNotes = Notes.Prepend(note).ToList();

        try
        {
            _isSaving = true;
            SaveButton.IsEnabled = false;
            StatusText.Text = "Zapisywanie notatki…";
            await NotesFileStore.SaveAsync(NotesFilePath, updatedNotes);

            Notes.Insert(0, note);
            TitleInput.Text = string.Empty;
            ContentInput.Text = string.Empty;
            StatusText.Text = "Notatka została zapisana.";
        }
        catch (Exception exception) when (
            exception is IOException or UnauthorizedAccessException or ArgumentException)
        {
            StatusText.Text = $"Nie udało się zapisać notatki: {exception.Message}";
        }
        finally
        {
            _isSaving = false;
            SaveButton.IsEnabled = _canSave;
        }
    }
}

public sealed class Note
{
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }

    public string DisplayDate => CreatedAt.ToLocalTime().ToString("dd.MM.yyyy, HH:mm");
}