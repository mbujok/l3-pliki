# Office — L03, etap 1 (4 pkt)

Samodzielna rekonstrukcja projektu na podstawie zdjęcia zadania. Nie jest to oryginalny szkielet uczelniany. Oba dostarczone zdjęcia pokazują tę samą stronę, więc etapy 2 (4,5 pkt) i 3 (1,5 pkt) nie zostały zaimplementowane.

## Uruchomienie

1. Rozpakuj ZIP.
2. Otwórz `Office.slnx` w Riderze (SDK .NET 9.0.200 lub nowsze obsługujące SLNX) albo `Office.sln` (starszy format). Projekty są kierowane na .NET 8.0.
3. Przy pierwszym uruchomieniu potrzebny jest dostęp do NuGet, aby pobrać zależności Testably oraz xUnit.

Z terminala w katalogu projektu:

```sh
dotnet restore Office.sln
dotnet build Office.sln
dotnet test Office.sln
dotnet run --project Office.App
```

## Pliki

- `Office.Lib/OfficeWorkers.cs` — cztery rozwiązane metody z polecenia: `ReadValue`, `WriteValue`, `AddComponent<T>`, `RemoveComponent<T>`.
- `Office.Lib/Office.cs` — odtworzone metody pomocnicze (`GetPath`, `PathOf`, `GetEntityAndComponents`), konstruktor, tworzenie encji do przykładu.
- `Office.Lib/IComponent.cs` — przyjęty interfejs z `static abstract int Id` i dwa przykładowe komponenty.
- `Office.Test` — sześć własnych testów xUnit z MockFileSystem; to nie są oficjalne testy uczelni.
- `Office.App` — demonstracja z prawdziwym systemem plików w tymczasowym katalogu; usuwa wyłącznie swój katalog.
- `Office.props` — włączony symbol STAGE1.

## Założenia i ograniczenia

Brak oryginalnych plików: typ identyfikatora, nazwa interfejsu, konstruktor i sygnatury metod pomocniczych są przyjęte na potrzeby tej rekonstrukcji. W razie użycia oryginalnego projektu należy dopasować sygnatury i przenieść ciała czterech metod. Nazwy plików przyjęto z numerycznie posortowanymi identyfikatorami, bez duplikatów. WriteValue zachowuje kolejność i treść pozostałych linii, w tym komentarzy, lecz może normalizować zakończenia linii podczas przepisywania. Jeśli wejściowy plik zawiera powtórzoną linię komponentu (przypadek nieopisany), modyfikowana jest pierwsza. Zakładamy poprawne pliki ECS, jeden plik na encję i jednowierszowe wartości. Operacje na plikach wykonuje Testably IFileSystem.

Nie uruchomiono kompilacji ani testów: środowisko przygotowania ZIP nie posiada SDK .NET. Zależności nie są dołączone binarnie; pobiera je NuGet.

Pakiet: https://www.nuget.org/packages/Testably.Abstractions/10.0.0
