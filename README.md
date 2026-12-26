# Rybářský deník

Školní projekt do Programování – Windows Forms aplikace (.NET 9) pro rybáře.
Aplikace vede přehled úlovků a rybářských míst a zobrazuje aktuální podmínky
u vody (teplota, tlak, vítr, východ a západ slunce) z API Open-Meteo.

![Hlavní okno aplikace](docs/screenshot.png)

## Autor

- **Sebastian Nývlt** – nyvlt.sebastian@ssakhk.cz
- GitHub: <https://github.com/NyvltSebastianSsakhk/RybarskyDenik>

## Co aplikace umí

- **Přehled úlovků** – karty s druhem ryby, váhou, délkou, místem, datem a poznámkou.
  Oblíbené úlovky jsou zvýrazněné a řadí se nahoru, jde filtrovat jen oblíbené.
- **Přidání, úprava a mazání úlovku** – dialog s výběrem druhu ryby (našeptávač
  s vlastními druhy i možností napsat jiný), váhou, délkou, datem, místem a poznámkou.
  Vše se validuje (povinný druh, váha 0,01–500 kg, délka 1–300 cm, datum nesmí být
  v budoucnosti).
- **Správa rybolovných míst** – přidání, úprava a odebrání místa. Místo lze najít
  podle názvu přes vyhledávací API a souřadnice se doplní automaticky (nebo se
  dají zadat ručně).
- **Počasí pro vybrané místo** – teplota, slovní popis, tlak, rychlost větru,
  východ a západ slunce, čas poslední aktualizace. Počasí se načte po výběru místa
  a pak se automaticky obnovuje časovačem (výchozí 5 minut, nastavitelné 1–60 min).
- **Nastavení** – jméno rybáře (pozdrav v hlavičce), interval automatické obnovy
  počasí, výchozí místo po spuštění a tlačítko pro otevření složky s daty.
- **Ukládání dat** – vše se ukládá do JSON souborů, při prvním spuštění se aplikace
  naplní ukázkovými místy a úlovky.

## Požadavky zadání a kde jsou splněné

| Požadavek | Řešení v projektu |
|---|---|
| Alespoň 2 formuláře s rozdílným zaměřením | `MainForm` (hlavní přehled), `Forms/CatchEditForm` (úlovek), `Forms/SpotEditForm` (místo), `Forms/SettingsForm` (nastavení) |
| Alespoň 4 třídy z oblasti (modely) | `Models/FishSpecies`, `FishCatalog`, `FishingSpot`, `Catch`, `WeatherInfo`, `PlaceResult`, `AppSettings`; **služba** `Services/WeatherService` + `CatchStore`, `SpotStore`, `SettingsStore` |
| Vlastní UserControl přijímající model a zobrazující data pro více položek | `Controls/CatchCard` – vlastnost `Catch` (model `Catch`), v `FlowLayoutPanel` je jedna karta pro každý úlovek |
| Alespoň 2 vlastní události s vlastními delegáty, každá k něčemu jinému | `WeatherService.WeatherReceived` (delegát `WeatherReceivedEventHandler` – dorazila data z API), `CatchStore.CatchesChanged` (delegát `EventHandler<CatchesChangedEventArgs>` – změna seznamu úlovků), `SpotStore.SpotsChanged` (změna míst), `CatchCard.EditRequested` / `DeleteRequested` / `FavoriteToggleRequested` (akce z karty) |
| Časovač s nějakou funkcí | `weatherTimer` (`System.Windows.Forms.Timer`) v `MainForm` – každých N minut z nastavení znovu načte počasí pro vybrané místo; po změně nastavení se interval restartuje |
| Alespoň 2 různé API dotazy, oba použité, s ošetřením chyb | Open-Meteo **Geocoding API** (`WeatherService.SearchPlacesAsync` – hledání místa podle názvu v `SpotEditForm`) a Open-Meteo **Forecast API** (`WeatherService.GetCurrentWeatherAsync` – aktuální počasí v `MainForm`). Chyby: timeout, HTTP chyba, chybný JSON, nedostupná síť → `WeatherServiceException` s českou zprávou, chybějící data → výjimka, zrušení → `OperationCanceledException`; všechno odchycené v UI a zobrazené uživateli |
| Práce se soubory | JSON soubory v `%LocalAppData%\RybarskyDenik\`: `catches.json`, `spots.json`, `settings.json` (`DataPaths`, `JsonFileHelper`, store třídy). Chyby čtení/zápisu řeší `DataStorageException` a upozornění při startu |
| Průběžné verzování v Gitu | historie commitů „Krok 1“ až „Krok 10“ v tomto repozitáři |

## Ošetření chyb

- **Načtení dat při startu** – pokud se některý JSON soubor nepodaří přečíst, aplikace
  nespadne: použije prázdný seznam / výchozí nastavení a zobrazí varovné okno
  s důvodem a cestou ke složce s daty (`LoadError` ve store třídách).
- **Ukládání dat** – chyba zápisu (`DataStorageException`) se zobrazí hláškou, data
  zůstanou v paměti a aplikace běží dál.
- **Počasí** – chyba se zobrazí v postranním panelu (červený text + bublina s detailem)
  a ve stavovém řádku; předchozí načtení se zruší, když uživatel přepne místo.
- **Validace formulářů** – chybějící druh ryby, nulové souřadnice místa, neplatné
  rozsahy apod. se zobrazí přímo ve formuláři a nejde je uložit.

## Spuštění

Potřebuješ **Visual Studio 2022** (nebo novější) s workloadem *.NET desktop development*
a .NET 9 SDK, případně stačí .NET 9 SDK a příkazovou řádku.

1. Otevři `RybarskyDenik.sln` ve Visual Studiu.
2. Spusť projekt klávesou **F5** (nebo zeleným tlačítkem ▶).

Z příkazové řádky:

```powershell
dotnet run --project RybarskyDenik\RybarskyDenik.csproj
```

Při prvním spuštění se vytvoří složka `%LocalAppData%\RybarskyDenik\` a naplní se
ukázkovými místy a úlovky. Pro reset dat stačí tuto složku smazat (nebo použít
tlačítko **Otevřít složku s daty** v nastavení).

## Struktura projektu

```
RybarskyDenik.sln
RybarskyDenik/
├── Program.cs                    – start aplikace, první naplnění dat
├── MainForm.cs (+ Designer)      – hlavní okno: úlovky, místa, počasí, časovač
├── UiTheme.cs                    – barvy a jednotné styly tlačítek
├── Models/
│   ├── FishSpecies.cs, FishCatalog.cs   – druh ryby a katalog druhů
│   ├── FishingSpot.cs                   – rybolovné místo
│   ├── Catch.cs                         – úlovek
│   ├── WeatherInfo.cs                   – počasí + překlad kódů na češtinu
│   ├── PlaceResult.cs                   – výsledek hledání místa
│   └── AppSettings.cs                   – nastavení aplikace
├── Services/
│   ├── WeatherService.cs                – dvě volání Open-Meteo API
│   ├── WeatherReceivedEventArgs.cs      – vlastní delegát a args pro událost
│   ├── WeatherServiceException.cs
│   ├── CatchStore.cs, SpotStore.cs, SettingsStore.cs – načítání a ukládání JSON
│   ├── CatchesChangedEventArgs.cs
│   ├── JsonFileHelper.cs, DataPaths.cs, DataStorageException.cs
│   └── SampleData.cs                    – ukázková data při prvním spuštění
├── Controls/
│   └── CatchCard.cs (+ Designer)        – UserControl pro jeden úlovek
└── Forms/
    ├── CatchEditForm.cs (+ Designer)    – přidání / úprava úlovku
    ├── SpotEditForm.cs (+ Designer)     – přidání / úprava místa + hledání podle názvu
    └── SettingsForm.cs (+ Designer)     – nastavení
```

## Datové soubory

| Soubor | Obsah |
|---|---|
| `%LocalAppData%\RybarskyDenik\catches.json` | seznam úlovků |
| `%LocalAppData%\RybarskyDenik\spots.json` | seznam rybolovných míst |
| `%LocalAppData%\RybarskyDenik\settings.json` | jméno rybáře, interval obnovy, výchozí místo |

## Použité API

- Geokódování: `https://geocoding-api.open-meteo.com/v1/search?name=...&count=5&language=cs&format=json`
- Předpověď: `https://api.open-meteo.com/v1/forecast?latitude=...&longitude=...&current=temperature_2m,surface_pressure,wind_speed_10m,weather_code&daily=sunrise,sunset&timezone=auto&forecast_days=1`

Obě API jsou zdarma a nevyžadují API klíč. Aplikace potřebuje připojení k internetu
(při výpadku se zobrazí chyba, zbytek deníku funguje dál).
