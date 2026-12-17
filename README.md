# Skaner płaski (WIA 2.0) – plan i podział pracy

Wklej ten plik do czatu, którym robisz swoją część. Repo: `csharp-wia-scanner` na GitHubie (KML333).

## Zakres
Robimy tylko **zadanie 1 i 2** z polecenia. Zadania 3 (tryby przesyłania, zapis do pliku, zoom z przesuwaniem, skanowanie fragmentu) **nie robimy**.

## Projekt – zasady
- C#, Windows Forms, **.NET Framework 4.6.2**, musi się otwierać i budować w **Visual Studio 2017** (na zajęciach jest VS2017). Bez NuGetów.
- Okno robimy w **designerze** (przeciąganie kontrolek). Całe okno układa Kamil, ty dopisujesz tylko kod.
- Biblioteka WIA jest już podpięta w projekcie jako referencja COM **Microsoft Windows Image Acquisition Library v2.0** (`using WIA;`).
- Kod i komentarze po angielsku, jak najprostszy: zwykłe pętle i if-y, bez LINQ, lambd, async, var-ów na siłę. Trzeba go umieć wytłumaczyć prowadzącemu.
- Nie klikaj „Uaktualnij/Przekieruj projekt” w nowszym VS i nie zmieniaj frameworka.
- W designerze **nie klikaj dwa razy** na kontrolki (VS dopisuje wtedy handlery w `Designer.cs`). Zdarzenia podpinamy w konstruktorze formy, np. `checkButton.Click += CheckButton_Click;`.

## Gałęzie
- `master` – szkielet projektu, nic tu nie commitujemy bezpośrednio.
- `feature/kamil-scan-settings` – część Kamila.
- `feature/device-check-ui-scan` – twoja część.
Na końcu Pull Request do `master`. Przed pracą `git pull`.

## Podział

### Kolega – zadanie 1 + skanowanie z UI + wyświetlanie
1. **Sprawdzenie skanera (zad. 1) – w programie:**
   - lista podłączonych urządzeń WIA (`DeviceManager.DeviceInfos`) w `ComboBox`, tylko skanery (`Type == WiaDeviceType.ScannerDeviceType`),
   - przycisk „Check scanner”: łączy się z wybranym skanerem (`DeviceInfo.Connect()`) i wypisuje w `TextBox` podstawowe informacje (nazwa, producent – z `Properties`). Jak się połączy, skaner działa.
   - jeśli nie ma żadnego skanera – komunikat.
   - dodatkowo na zajęciach: test w Windows („Faksowanie i skanowanie”) – do sprawozdania.
2. **Skanowanie z UI:** przycisk „Scan with UI” – `CommonDialog.ShowAcquireImage(...)` (okno skanowania Windows).
3. **Wyświetlanie obrazu:** metoda `ShowImage(Image image)` – pokazuje obraz w `PictureBox` (dopasowany do okna, `SizeMode = Zoom`), zwalnia poprzedni obraz.
4. Udostępnia Kamilowi: `string GetSelectedDeviceId()` – ID wybranego skanera z `ComboBox`.
5. Sprawozdanie: zasada działania skanera płaskiego, struktura danych graficznych w Windows (bitmapa, DIB, formaty), opis testu z zadania 1.

### Kamil – skanowanie bez UI z ustawieniami
1. Repo, projekt, podpięcie WIA, **całe okno w designerze** (również twoje kontrolki).
2. `WiaScanner.cs`:
   - skanowanie **bez UI** dla wybranego skanera (`ScanWithoutUI(deviceId, ...)`),
   - **rozdzielczość** (DPI),
   - **tryb**: 1-bitowy / skala szarości / RGB,
   - **jasność i kontrast**,
   - zamiana wyniku WIA (`ImageFile`) na zwykły `Image` – metoda `ToImage(ImageFile file)`. **Użyj jej też przy skanowaniu z UI.**
3. Obsługa kontrolek ustawień i przycisku „Scan” w formie; wynik idzie do twojego `ShowImage`.
4. Sprawozdanie: biblioteka WIA 2.0, tryby pracy i parametry skanerów.

## Jak części się łączą
```
[ComboBox skanerów] --GetSelectedDeviceId()--> Kamil: WiaScanner.ScanWithoutUI(...) --> Image --> ShowImage(image)
[Scan with UI] --ShowAcquireImage--> ImageFile --> WiaScanner.ToImage(...) --> Image --> ShowImage(image)
```
Nazwy kontrolek będą w README po ułożeniu okna.

## Na zajęciach (razem)
- Test na skanerze z labu, zrzuty ekranu do sprawozdania.
- Oddanie: sprawozdanie + źródła + .exe + dokumentacja programu.
