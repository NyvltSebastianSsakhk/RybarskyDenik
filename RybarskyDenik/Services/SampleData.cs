using RybarskyDenik.Models;

namespace RybarskyDenik.Services;

/// <summary>Creates first-run sample data (spots, catches, settings) when the files are missing.</summary>
public static class SampleData
{
    public static void EnsureCreated()
    {
        try
        {
            var spotsStore = new SpotStore(DataPaths.SpotsFile);
            if (!File.Exists(DataPaths.SpotsFile) && spotsStore.Spots.Count == 0)
            {
                spotsStore.Add(new FishingSpot
                {
                    Name = "Berounka – Beroun",
                    Latitude = 49.9638,
                    Longitude = 14.0720,
                    Note = "Oblíbený úsek pod jezem, dobrý přístup k vodě."
                });
                spotsStore.Add(new FishingSpot
                {
                    Name = "Vltava – Praha",
                    Latitude = 50.0875,
                    Longitude = 14.4213,
                    Note = "Městský rybolov s výhledem na Hradčany."
                });
                spotsStore.Add(new FishingSpot
                {
                    Name = "Sázava – Pikovice",
                    Latitude = 49.8737,
                    Longitude = 14.4380,
                    Note = "Klidné místo u soutoku, ideální na večerní rybolov."
                });
            }

            if (!File.Exists(DataPaths.CatchesFile))
            {
                var berounka = FindSpot(spotsStore, "Berounka");
                var vltava = FindSpot(spotsStore, "Vltava") ?? berounka;
                var sazava = FindSpot(spotsStore, "Sázava") ?? berounka;

                var catchesStore = new CatchStore(DataPaths.CatchesFile);
                catchesStore.Add(CreateCatch("Kapr", 4.6, 62, berounka, DateTime.Today.AddDays(-1).AddHours(6).AddMinutes(40),
                    "Krásný tlustý kapr na kukuřici.", true));
                catchesStore.Add(CreateCatch("Losos", 3.2, 58, vltava, DateTime.Today.AddDays(-3).AddHours(17).AddMinutes(15),
                    "Chycen na třpytku při západu slunce.", false));
                catchesStore.Add(CreateCatch("Úhoř", 1.4, 78, sazava, DateTime.Today.AddDays(-5).AddHours(21).AddMinutes(30),
                    "Noční rybolov, klasika.", true));
                catchesStore.Add(CreateCatch("Koi kapr", 3.8, 55, berounka, DateTime.Today.AddDays(-8).AddHours(7).AddMinutes(5),
                    "Vzácný úlovek – dnes pustím zpátky do vody.", false));
            }

            if (!File.Exists(DataPaths.SettingsFile))
            {
                var settingsStore = new SettingsStore(DataPaths.SettingsFile);
                settingsStore.Update(new AppSettings
                {
                    AnglerName = string.Empty,
                    AutoRefreshMinutes = 5,
                    DefaultSpotId = spotsStore.Spots.FirstOrDefault()?.Id
                });
            }
        }
        catch (DataStorageException)
        {
            // The application still starts; saving errors are reported when the user edits data.
        }
    }

    private static FishingSpot? FindSpot(SpotStore store, string namePrefix) =>
        store.Spots.FirstOrDefault(s => s.Name.StartsWith(namePrefix, StringComparison.OrdinalIgnoreCase));

    private static Catch CreateCatch(string species, double weightKg, double lengthCm, FishingSpot? spot,
        DateTime caughtAt, string note, bool isFavorite) => new()
    {
        SpeciesName = species,
        WeightKg = weightKg,
        LengthCm = lengthCm,
        SpotId = spot?.Id,
        SpotName = spot?.Name ?? string.Empty,
        CaughtAt = caughtAt,
        Note = note,
        IsFavorite = isFavorite
    };
}
