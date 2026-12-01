# Rozbierz to — przykładowy zapis pliku

Poniższa analiza jest pomocą przygotowaną przez asystenta na podstawie kodu i sprawdzeń opisanych w repozytorium. Nie zastępuje samodzielnego wykonania ćwiczenia przez ucznia.

Analizowany fragment z lekcji używa `System.Timers.Timer`, aktualizuje `StatusText` w obsłudze `Elapsed`, tworzy `SaveFileDialog`, a potem zapisuje zawartość przez `File.WriteAllText`.

## Trzy pozostałe błędy

### 1. Aktualizacja interfejsu spoza wątku UI

`System.Timers.Timer.Elapsed` może wykonać się na wątku puli. Zdarzenie ustawia bezpośrednio `StatusText.Text`, mimo że kontrolki Avalonia powinny być modyfikowane na wątku interfejsu. Błąd ujawni się podczas działania, przy tyknięciu zegara; sprawdzenie polega na uruchomieniu aplikacji i obserwacji wyjątku w logu. W Avalonii należy przekazać aktualizację na dispatcher UI.

**Mój notatnik:** nie używa `System.Timers.Timer` ani okresowych aktualizacji UI. Zdarzenia przycisków i odświeżanie kolekcji są w kodzie okna; samo sprawdzenie statyczne nie dowodzi zachowania w czasie działania.

### 2. Nadpisanie istniejącego pliku bez ochrony

`File.WriteAllText(path, ...)` tworzy plik albo zastępuje jego dotychczasową zawartość. Jeśli użytkownik wybierze plik z danymi, których nie chce utracić, zostaną one nadpisane bez potwierdzenia. Błąd jest widoczny dopiero po wykonaniu zapisu; sprawdzenie wymaga wskazania pliku z istniejącą treścią i porównania go przed i po zapisie.

**Mój notatnik:** zapisuje jeden plik `notatki.md` i celowo zastępuje go pełną, odczytaną wcześniej listą wpisów, a nie dopisuje pojedynczy wpis w ciemno. Test round-trip pięciu wpisów potwierdził zachowanie liczby, kolejności, polskich znaków i treści wielowierszowej w tej ścieżce. Nie sprawdzono jeszcze interakcji GUI ani zachowania przy równoczesnej zewnętrznej edycji pliku.

### 3. Komentarz obiecuje obsługę błędu, której nie ma

Komentarz mówi, że obsługa błędów zapisu jest wewnątrz metody, ale metoda nie ma `try`/`catch`. To nie błąd kompilacji: treść komentarza trzeba porównać z implementacją. Błąd może ujawnić się podczas zapisu, gdy system odrzuci ścieżkę lub dostęp.

**Mój notatnik:** handler zapisu jawnie przechwytuje `IOException`, `UnauthorizedAccessException` i `ArgumentException`, pokazując komunikat w oknie. Potwierdza to przegląd kodu; nie wykonano jeszcze ręcznego testu odmowy dostępu.

## Błąd omówiony w lekcji

`SaveFileDialog` został usunięty w Avalonia 12, więc przykładowy kod nie skompiluje się z używaną wersją biblioteki. To osobny, kompilacyjny błąd; właściwym współczesnym API jest `IStorageProvider`.
