using RybarskyDenik.Controls;
using RybarskyDenik.Forms;
using RybarskyDenik.Models;
using RybarskyDenik.Services;

namespace RybarskyDenik;

public partial class MainForm : Form
{
    private readonly CatchStore _catchStore;
    private readonly SpotStore _spotStore;
    private readonly SettingsStore _settingsStore;
    private readonly WeatherService _weatherService;

    private CancellationTokenSource? _weatherCts;
    private Guid? _weatherSpotId;
    private bool _isWeatherLoading;
    private bool _suppressSpotEvents;

    public MainForm()
    {
        InitializeComponent();

        // Align the checkbox's right edge with the "Add catch" button (AutoSize changes its width at runtime).
        chkFavoritesOnly.Location = new Point(btnAddCatch.Right - chkFavoritesOnly.Width, chkFavoritesOnly.Top);

        UiTheme.StylePrimaryButton(btnAddCatch);
        UiTheme.StyleHeaderButton(btnSettings);
        UiTheme.StyleSecondaryButton(btnRefreshWeather);
        UiTheme.StyleSecondaryButton(btnAddSpot);
        UiTheme.StyleSecondaryButton(btnEditSpot);
        UiTheme.StyleSecondaryButton(btnRemoveSpot);

        _catchStore = new CatchStore(DataPaths.CatchesFile);
        _spotStore = new SpotStore(DataPaths.SpotsFile);
        _settingsStore = new SettingsStore(DataPaths.SettingsFile);
        _weatherService = new WeatherService();

        _catchStore.CatchesChanged += CatchStore_CatchesChanged;
        _spotStore.SpotsChanged += SpotStore_SpotsChanged;
        _weatherService.WeatherReceived += WeatherService_WeatherReceived;

        Load += MainForm_Load;
        FormClosed += MainForm_FormClosed;
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        ApplySettingsToUi();
        weatherTimer.Interval = _settingsStore.Settings.AutoRefreshIntervalMs;
        weatherTimer.Start();

        PopulateSpots(_settingsStore.Settings.DefaultSpotId);
        RefreshCatches();
        UpdateStatus("Aplikace připravena.");

        if (_catchStore.LoadError is not null || _spotStore.LoadError is not null || _settingsStore.LoadError is not null)
        {
            BeginInvoke(new Action(ShowLoadWarnings));
        }
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        weatherTimer.Stop();
        CancelWeatherRequest();
        _catchStore.CatchesChanged -= CatchStore_CatchesChanged;
        _spotStore.SpotsChanged -= SpotStore_SpotsChanged;
        _weatherService.WeatherReceived -= WeatherService_WeatherReceived;
    }

    // --- Settings -----------------------------------------------------------

    private void ApplySettingsToUi()
    {
        var settings = _settingsStore.Settings;
        lblGreeting.Text = string.IsNullOrWhiteSpace(settings.AnglerName)
            ? "Ahoj, rybáři!"
            : $"Ahoj, {settings.AnglerName.Trim()}!";
        lblAutoRefresh.Text = $"Automatická obnova počasí každých {settings.AutoRefreshMinutes} min.";
        lblAutoInfo.Text = $"Auto-obnova: {settings.AutoRefreshMinutes} min";
    }

    private void btnSettings_Click(object? sender, EventArgs e)
    {
        using var dialog = new SettingsForm(_settingsStore.Settings, _spotStore.Spots);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultSettings is null)
        {
            return;
        }

        try
        {
            _settingsStore.Update(dialog.ResultSettings);
        }
        catch (DataStorageException ex)
        {
            ShowStorageError("uložit nastavení", ex);
        }

        ApplySettingsToUi();

        weatherTimer.Stop();
        weatherTimer.Interval = _settingsStore.Settings.AutoRefreshIntervalMs;
        weatherTimer.Start();

        // Changing the default spot also switches the weather panel to it.
        var defaultSpot = _settingsStore.Settings.DefaultSpotId is Guid id ? _spotStore.FindById(id) : null;
        if (defaultSpot is not null && !ReferenceEquals(cboSpot.SelectedItem, defaultSpot))
        {
            cboSpot.SelectedItem = defaultSpot;
        }

        UpdateStatus("Nastavení bylo uloženo.");
    }

    private void ShowLoadWarnings()
    {
        var problems = new List<string>();
        if (_catchStore.LoadError is not null)
        {
            problems.Add("• úlovky (catches.json): " + _catchStore.LoadError);
        }

        if (_spotStore.LoadError is not null)
        {
            problems.Add("• místa (spots.json): " + _spotStore.LoadError);
        }

        if (_settingsStore.LoadError is not null)
        {
            problems.Add("• nastavení (settings.json): " + _settingsStore.LoadError);
        }

        if (problems.Count == 0)
        {
            return;
        }

        MessageBox.Show(
            this,
            "Některá data se nepodařilo načíst, aplikace proto použije prázdný seznam nebo výchozí nastavení:\n\n" +
            string.Join("\n", problems) +
            "\n\nSoubory najdeš ve složce:\n" + DataPaths.DataDirectory,
            "Upozornění",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    // --- Catches overview ---------------------------------------------------

    private void CatchStore_CatchesChanged(object? sender, CatchesChangedEventArgs e)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => CatchStore_CatchesChanged(sender, e)));
            return;
        }

        RefreshCatches();
    }

    private void RefreshCatches()
    {
        if (IsDisposed)
        {
            return;
        }

        var all = _catchStore.Catches;
        var favoritesOnly = chkFavoritesOnly.Checked;
        var items = all
            .Where(c => !favoritesOnly || c.IsFavorite)
            .OrderByDescending(c => c.IsFavorite)
            .ThenByDescending(c => c.CaughtAt)
            .ToList();

        flowCatches.SuspendLayout();
        var oldCards = flowCatches.Controls.Cast<Control>().ToList();
        flowCatches.Controls.Clear();
        foreach (var old in oldCards)
        {
            old.Dispose();
        }

        foreach (var item in items)
        {
            var card = new CatchCard
            {
                Catch = item,
                Margin = new Padding(0, 0, 16, 16)
            };
            card.EditRequested += Card_EditRequested;
            card.DeleteRequested += Card_DeleteRequested;
            card.FavoriteToggleRequested += Card_FavoriteToggleRequested;
            flowCatches.Controls.Add(card);
        }

        flowCatches.ResumeLayout();

        var hasItems = items.Count > 0;
        flowCatches.Visible = hasItems;
        lblEmpty.Visible = !hasItems;
        if (!hasItems)
        {
            lblEmpty.Text = all.Count == 0
                ? "Zatím tu nejsou žádné úlovky.\nKlikni na „+ Přidat úlovek“ a zapiš svůj první záchyt."
                : "Žádné oblíbené úlovky.\nZruš zaškrtnutí „Jen oblíbené“ nebo označ hvězdičkou úlovek, který se ti povedl.";
        }

        var favorites = all.Count(c => c.IsFavorite);
        lblCatchesSummary.Text = $"{FormatCatchCount(all.Count)} • {FormatFavoriteCount(favorites)}";
    }

    private static string FormatCatchCount(int count) => count switch
    {
        1 => "1 úlovek",
        2 or 3 or 4 => $"{count} úlovky",
        _ => $"{count} úlovků"
    };

    private static string FormatFavoriteCount(int count) => count switch
    {
        1 => "1 oblíbený",
        2 or 3 or 4 => $"{count} oblíbené",
        _ => $"{count} oblíbených"
    };

    private void chkFavoritesOnly_CheckedChanged(object? sender, EventArgs e) => RefreshCatches();

    private void btnAddCatch_Click(object? sender, EventArgs e)
    {
        using var dialog = new CatchEditForm(null, _spotStore.Spots);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultCatch is null)
        {
            return;
        }

        try
        {
            _catchStore.Add(dialog.ResultCatch);
            UpdateStatus($"Úlovek „{dialog.ResultCatch.SpeciesName}“ byl přidán.");
        }
        catch (DataStorageException ex)
        {
            ShowStorageError("přidat úlovek", ex);
        }
    }

    // Card events are handled after the button click finishes, so rebuilding
    // the list (which disposes the old cards) is safe.
    private void Card_EditRequested(object? sender, EventArgs e)
    {
        if (sender is CatchCard { Catch: { } item })
        {
            BeginInvoke(new Action(() => EditCatch(item)));
        }
    }

    private void Card_DeleteRequested(object? sender, EventArgs e)
    {
        if (sender is CatchCard { Catch: { } item })
        {
            BeginInvoke(new Action(() => DeleteCatch(item)));
        }
    }

    private void Card_FavoriteToggleRequested(object? sender, EventArgs e)
    {
        if (sender is CatchCard { Catch: { } item })
        {
            BeginInvoke(new Action(() => ToggleFavorite(item)));
        }
    }

    private void EditCatch(Catch item)
    {
        using var dialog = new CatchEditForm(item, _spotStore.Spots);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultCatch is null)
        {
            return;
        }

        try
        {
            _catchStore.Update(dialog.ResultCatch);
            UpdateStatus($"Úlovek „{dialog.ResultCatch.SpeciesName}“ byl upraven.");
        }
        catch (DataStorageException ex)
        {
            ShowStorageError("upravit úlovek", ex);
        }
    }

    private void DeleteCatch(Catch item)
    {
        var answer = MessageBox.Show(
            this,
            $"Opravdu smazat úlovek „{item}“?\nTato akce nejde vrátit.",
            "Smazat úlovek",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _catchStore.Remove(item.Id);
            UpdateStatus("Úlovek byl smazán.");
        }
        catch (DataStorageException ex)
        {
            ShowStorageError("smazat úlovek", ex);
        }
    }

    private void ToggleFavorite(Catch item)
    {
        try
        {
            _catchStore.ToggleFavorite(item.Id);
            var updated = _catchStore.Catches.FirstOrDefault(c => c.Id == item.Id);
            UpdateStatus(updated?.IsFavorite == true
                ? "Úlovek byl přidán do oblíbených."
                : "Úlovek byl odebrán z oblíbených.");
        }
        catch (DataStorageException ex)
        {
            ShowStorageError("označit úlovek jako oblíbený", ex);
        }
    }

    // --- Spots --------------------------------------------------------------

    private void SpotStore_SpotsChanged(object? sender, EventArgs e)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => SpotStore_SpotsChanged(sender, e)));
            return;
        }

        PopulateSpots();
    }

    private void PopulateSpots(Guid? preferredId = null)
    {
        _suppressSpotEvents = true;
        try
        {
            var wantedId = preferredId
                           ?? (cboSpot.SelectedItem as FishingSpot)?.Id
                           ?? _settingsStore.Settings.DefaultSpotId;

            cboSpot.BeginUpdate();
            cboSpot.Items.Clear();
            foreach (var spot in _spotStore.Spots.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase))
            {
                cboSpot.Items.Add(spot);
            }

            cboSpot.EndUpdate();

            FishingSpot? toSelect = wantedId is Guid id ? _spotStore.FindById(id) : null;
            toSelect ??= _spotStore.Spots.FirstOrDefault();
            cboSpot.SelectedItem = toSelect;
        }
        finally
        {
            _suppressSpotEvents = false;
        }

        UpdateSpotButtons();
        LoadWeatherForSelectedSpotIfNeeded(force: false);
    }

    private void UpdateSpotButtons()
    {
        var hasSpot = cboSpot.SelectedItem is FishingSpot;
        btnEditSpot.Enabled = hasSpot;
        btnRemoveSpot.Enabled = hasSpot;
        btnRefreshWeather.Enabled = hasSpot;
    }

    private void cboSpot_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_suppressSpotEvents)
        {
            return;
        }

        LoadWeatherForSelectedSpotIfNeeded(force: true);
    }

    private void btnAddSpot_Click(object? sender, EventArgs e)
    {
        using var dialog = new SpotEditForm(null, _weatherService);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultSpot is null)
        {
            return;
        }

        var newSpot = dialog.ResultSpot;
        try
        {
            _spotStore.Add(newSpot); // raises SpotsChanged -> PopulateSpots
            cboSpot.SelectedItem = newSpot; // selecting it also loads its weather
            UpdateStatus($"Místo „{newSpot.Name}“ bylo přidáno.");
        }
        catch (DataStorageException ex)
        {
            ShowStorageError("přidat místo", ex);
        }
    }

    private void btnEditSpot_Click(object? sender, EventArgs e)
    {
        if (cboSpot.SelectedItem is not FishingSpot selected)
        {
            return;
        }

        using var dialog = new SpotEditForm(selected, _weatherService);
        if (dialog.ShowDialog(this) != DialogResult.OK || dialog.ResultSpot is null)
        {
            return;
        }

        try
        {
            _spotStore.Update(dialog.ResultSpot);
            LoadWeatherForSelectedSpotIfNeeded(force: true);
            UpdateStatus($"Místo „{dialog.ResultSpot.Name}“ bylo upraveno.");
        }
        catch (DataStorageException ex)
        {
            ShowStorageError("upravit místo", ex);
        }
    }

    private void btnRemoveSpot_Click(object? sender, EventArgs e)
    {
        if (cboSpot.SelectedItem is not FishingSpot selected)
        {
            return;
        }

        var answer = MessageBox.Show(
            this,
            $"Opravdu odebrat místo „{selected.Name}“?\nÚlovky zůstanou v deníku zachované, jen u nich bude dál uvedený název místa.",
            "Odebrat místo",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
        if (answer != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _spotStore.Remove(selected.Id); // raises SpotsChanged -> selects another spot and reloads weather
            UpdateStatus($"Místo „{selected.Name}“ bylo odebráno.");
        }
        catch (DataStorageException ex)
        {
            ShowStorageError("odebrat místo", ex);
        }
    }

    // --- Weather (forecast API + timer) -------------------------------------

    private void weatherTimer_Tick(object? sender, EventArgs e)
    {
        if (_isWeatherLoading || cboSpot.SelectedItem is not FishingSpot spot)
        {
            return;
        }

        StartWeatherLoad(spot);
    }

    private void btnRefreshWeather_Click(object? sender, EventArgs e)
    {
        if (cboSpot.SelectedItem is FishingSpot spot)
        {
            StartWeatherLoad(spot);
        }
    }

    private void LoadWeatherForSelectedSpotIfNeeded(bool force)
    {
        if (cboSpot.SelectedItem is not FishingSpot spot)
        {
            CancelWeatherRequest();
            _weatherSpotId = null;
            _isWeatherLoading = false;
            ShowNoSpotState();
            return;
        }

        if (!force && _weatherSpotId == spot.Id)
        {
            return;
        }

        StartWeatherLoad(spot);
    }

    private async void StartWeatherLoad(FishingSpot spot)
    {
        CancelWeatherRequest();
        var cts = new CancellationTokenSource();
        _weatherCts = cts;
        _weatherSpotId = spot.Id;
        _isWeatherLoading = true;
        ShowWeatherLoading(spot);

        try
        {
            await _weatherService.GetCurrentWeatherAsync(spot, cts.Token);
            // On success the WeatherReceived event has already updated the panel.
        }
        catch (OperationCanceledException)
        {
            // A newer request replaced this one, or the form is closing.
        }
        catch (WeatherServiceException ex)
        {
            if (ReferenceEquals(_weatherCts, cts) && !cts.IsCancellationRequested)
            {
                ShowWeatherError(spot, ex.Message);
                UpdateStatus("Chyba počasí: " + ex.Message);
            }
        }
        finally
        {
            if (ReferenceEquals(_weatherCts, cts))
            {
                _isWeatherLoading = false;
                _weatherCts = null;
                cts.Dispose();
            }
        }
    }

    private void CancelWeatherRequest()
    {
        _weatherCts?.Cancel();
        _weatherCts?.Dispose();
        _weatherCts = null;
    }

    private void WeatherService_WeatherReceived(object? sender, WeatherReceivedEventArgs e)
    {
        if (IsDisposed)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => WeatherService_WeatherReceived(sender, e)));
            return;
        }

        if (_weatherSpotId != e.SpotId)
        {
            return;
        }

        ShowWeather(e.Weather, e.SpotName);
    }

    private void ShowWeatherLoading(FishingSpot spot)
    {
        toolTipWeather.SetToolTip(lblWeatherStatus, string.Empty);
        lblWeatherStatus.ForeColor = UiTheme.TextMuted;
        lblWeatherStatus.Text = $"Načítám počasí pro {spot.Name}…";
        SetWeatherDetails("— °C", "Načítám…", "—", "—", "—", "—", "Aktualizováno: —");
        UpdateStatus($"Načítám počasí pro {spot.Name}…");
    }

    private void ShowNoSpotState()
    {
        toolTipWeather.SetToolTip(lblWeatherStatus, string.Empty);
        lblWeatherStatus.ForeColor = UiTheme.TextMuted;
        lblWeatherStatus.Text = "Zatím nemáš žádné místo. Přidej ho tlačítkem „+ Přidat“.";
        SetWeatherDetails("— °C", "—", "—", "—", "—", "—", "Aktualizováno: —");
    }

    private void ShowWeather(WeatherInfo info, string spotName)
    {
        toolTipWeather.SetToolTip(lblWeatherStatus, string.Empty);
        lblWeatherStatus.ForeColor = UiTheme.TextMuted;
        lblWeatherStatus.Text = $"Aktuální počasí • {spotName}";
        SetWeatherDetails(
            $"{info.TemperatureC:0.0} °C",
            info.Description,
            $"{info.PressureHpa:0} hPa",
            $"{info.WindSpeedKmh:0.0} km/h",
            info.Sunrise?.ToString("HH:mm") ?? "—",
            info.Sunset?.ToString("HH:mm") ?? "—",
            $"Aktualizováno: {info.RetrievedAt:HH:mm:ss}");
        UpdateStatus($"Počasí aktualizováno v {info.RetrievedAt:HH:mm:ss}.");
    }

    private void ShowWeatherError(FishingSpot spot, string message)
    {
        lblWeatherStatus.ForeColor = UiTheme.Danger;
        lblWeatherStatus.Text = $"Počasí pro {spot.Name} se nepodařilo načíst.";
        SetWeatherDetails("— °C", "Data nejsou k dispozici", "—", "—", "—", "—", "Aktualizováno: —");
        toolTipWeather.SetToolTip(lblWeatherStatus, message);
    }

    private void SetWeatherDetails(string temperature, string description, string pressure,
        string wind, string sunrise, string sunset, string updated)
    {
        lblWeatherTemp.Text = temperature;
        lblWeatherDesc.Text = description;
        lblPressureValue.Text = pressure;
        lblWindValue.Text = wind;
        lblSunriseValue.Text = sunrise;
        lblSunsetValue.Text = sunset;
        lblWeatherUpdated.Text = updated;
    }

    private void UpdateStatus(string message) => lblStatus.Text = message;

    private void ShowStorageError(string action, DataStorageException ex)
    {
        MessageBox.Show(
            this,
            $"Nepodařilo se {action}.\n{ex.Message}\n\nData zůstala v paměti, ale nemusela se uložit na disk.",
            "Chyba ukládání",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
