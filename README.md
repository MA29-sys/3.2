# Notatnik — zadania 3.2 i 3.4

Projekt utworzony z czystego szablonu Avalonia. Uruchomienie:

```powershell
dotnet run
```

## Runda 1

W świeżym wątku użyj prośby:

> Zrób notatnik: pole na tytuł, pole na treść, przycisk zapisu i lista zapisanych notatek. Notatki mają być zapisywane do pliku.

Uruchom aplikację, zapisz dwie notatki, otwórz plik wynikowy w edytorze tekstu i zachowaj jego rzeczywistą zawartość jako `rundy/runda-1.md`. Zapisz też nazwę pliku i commit z opisem `runda 1`.

## Wymagane artefakty

- `rundy/runda-1.md`–`rundy/runda-5.md`: rzeczywiste pliki wynikowe kolejnych rund.
- `rundy/runda-X-powtorka.md`: rezultat jednego ponownego uruchomienia identycznej prośby.
- W README: obserwacje z powtórki, rekomendacja promptowa producenta używanego modelu, link i data odczytania.
- Osobny commit dla każdej rundy. Obsługę błędu zapisu dopisz i zatwierdź własnoręcznie.

## Implementacja i weryfikacja

Kod zapisuje wpisy do `notatki.md` w formacie Markdown, z najnowszą notatką na górze. Zapis jest wykonywany przez plik tymczasowy i zastąpienie docelowego pliku, a polskie znaki są kodowane w UTF-8. `dotnet build` oraz smoke test pięciu wpisów przechodzą. Test sprawdził również, że nieznany format pliku jest zgłaszany zamiast ładowany jako pusta lista. Szczegóły i nierozstrzygnięte przypadki są w [`dziennik.md`](./dziennik.md).

### Artefakty eksperymentu promptowego nadal brakują

Nie zachowano rzeczywistych plików wynikowych rund 1–5 ani powtórki, oryginalnych próśb, token countów lub obserwacji z porównania rund. Nie są odtwarzane z pamięci ani zastępowane wymyślonymi danymi; do pełnego wykonania zadania trzeba wykonać eksperyment i zapisać jego wyniki.

Obsługa błędów zapisu jest obecna w aplikacji, lecz została dopracowana przez asystenta w tej sesji; nie stanowi dowodu, że wymagany blok został wykonany własnoręcznie przez ucznia.

### Sprawdzenie interfejsu

1 grudnia 2026 r. uruchomiono aplikację i potwierdzono widoczność pola tytułu, pola treści, przycisku zapisu i listy notatek. Nie zapisano notatek w aplikacji ani nie sprawdzono odmowy dostępu; smoke test warstwy plikowej jest opisany w [`dziennik.md`](./dziennik.md). To sprawdzenie interfejsu wykonał asystent i nie jest zapisem rundy promptowej ani samodzielnego testu ucznia.

### Zadanie 3.4

Analiza trzech błędów i uczciwy zapis dostępnych sprawdzeń są w [`rozbierz-to.md`](./rozbierz-to.md) i [`dziennik.md`](./dziennik.md). Uruchomiono GUI, ale test zapisu notatki w oknie i test odmowy dostępu nadal nie zostały wykonane.
