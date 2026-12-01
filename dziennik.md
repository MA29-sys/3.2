# Dziennik weryfikacji

## 2026-12-01 — przegląd notatnika po budowie 2

- **Sprawdzone:** zapisany kod projektu i dostępna historia; `dotnet build notatnik.csproj --no-restore` przechodzi.
- **Wynik:** poprzednia implementacja używała JSON w katalogu LocalApplicationData. Nie ma zachowanego wyniku ręcznego zapisu dwóch notatek ani potwierdzenia, że plik otwarto w edytorze tekstu.
- **Nie wiadomo:** czy zachowanie działającej aplikacji odpowiadało poprzedniej prośbie; dostępne dane nie potwierdzają testu GUI ani pliku wynikowego. Nie przypisuję użytkownikowi niezapisanej obserwacji.

## 2026-12-01 — zapis i ponowny odczyt pięciu wpisów

- **Sprawdzone:** `dotnet build notatnik.csproj --no-restore`.
- **Wynik:** kompilacja zakończona bez błędów i ostrzeżeń. Harness .NET zapisał i odczytał pięć wpisów; sprawdzono nagłówki Markdown, kolejność najnowszy-pierwszy, polskie znaki, treść wielowierszową oraz UTF-8 bez BOM. Osobno potwierdzono odrzucenie pliku o nieznanym formacie, bez zmiany jego zawartości. Wszystkie asercje przeszły.
- **Nie wiadomo:** nie uruchomiono ręcznie okna Avalonia; nie sprawdzono odmowy dostępu do pliku ani równoczesnej edycji zewnętrznej.
- **Sprawdzone pojęcie:** `File.Move(source, destination, overwrite: true)` przenosi plik i może zastąpić istniejący cel; w zapisie notatek służy do przeniesienia pliku tymczasowego na ścieżkę docelową. [Dokumentacja Microsoft](https://learn.microsoft.com/en-us/dotnet/api/system.io.file.move?view=net-10.0), odczytana 1 grudnia 2026 r.

## 2026-12-01 — uruchomienie interfejsu

- **Sprawdzone:** aplikację uruchomiono z kompilacji Debug. W drzewie dostępności widoczne były pola tytułu i treści, przycisk „Zapisz notatkę” oraz lista zapisanych notatek.
- **Wynik:** okno uruchomiło się bez widocznego błędu i pokazało stan pierwszej notatki. Nie wprowadzano ani nie zapisywano przykładowych wpisów.
- **Nie sprawdzono:** zapisu z GUI, ponownego odczytu po restarcie i odmowy dostępu. Uruchomienie interfejsu wykonał asystent; nie jest to dowód ręcznego wykonania ćwiczenia przez ucznia.
