using RybarskyDenik.Models;
using RybarskyDenik.Services;

namespace RybarskyDenik.Forms;

/// <summary>
/// Dialog for adding or editing a fishing spot. The "Vyhledat podle názvu"
/// button uses the geocoding API through <see cref="WeatherService"/>.
/// </summary>
public partial class SpotEditForm : Form
{
    private readonly FishingSpot? _original;
    private readonly WeatherService _weatherService;
    private CancellationTokenSource? _searchCts;

    public FishingSpot? ResultSpot { get; private set; }

    public SpotEditForm(FishingSpot? existing, WeatherService weatherService)
    {
        InitializeComponent();
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);
        UiTheme.StyleSecondaryButton(btnSearch);

        _original = existing;
        _weatherService = weatherService;

        Text = existing is null ? "Nové místo" : "Úprava místa";
        lblTitle.Text = Text;

        if (existing is not null)
        {
            txtName.Text = existing.Name;
            nudLat.Value = Math.Clamp((decimal)existing.Latitude, nudLat.Minimum, nudLat.Maximum);
            nudLon.Value = Math.Clamp((decimal)existing.Longitude, nudLon.Minimum, nudLon.Maximum);
            txtNote.Text = existing.Note;
        }
    }

    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        var query = txtName.Text.Trim();
        if (query.Length == 0)
        {
            ShowError("Nejdřív napiš název místa, které chceš vyhledat.");
            txtName.Focus();
            return;
        }

        _searchCts?.Cancel();
        _searchCts?.Dispose();
        _searchCts = new CancellationTokenSource();
        var cts = _searchCts;

        SetSearching(true);
        lblSearchStatus.ForeColor = UiTheme.TextMuted;
        lblSearchStatus.Text = $"Hledám „{query}“ přes Open-Meteo…";

        try
        {
            var results = await _weatherService.SearchPlacesAsync(query, cts.Token);
            if (IsDisposed || Disposing || cts.IsCancellationRequested)
            {
                return;
            }

            lstResults.BeginUpdate();
            lstResults.Items.Clear();
            foreach (var place in results)
            {
                lstResults.Items.Add(place);
            }

            lstResults.EndUpdate();

            if (results.Count == 0)
            {
                lblSearchStatus.ForeColor = UiTheme.Danger;
                lblSearchStatus.Text = "Nic jsme nenašli. Zkus jiný název, nebo zadej souřadnice ručně.";
            }
            else
            {
                lblSearchStatus.ForeColor = UiTheme.TextMuted;
                lblSearchStatus.Text = $"Nalezeno {results.Count} míst. Klikni na výsledek a doplní se souřadnice.";
                if (results.Count == 1)
                {
                    lstResults.SelectedIndex = 0;
                }
            }
        }
        catch (OperationCanceledException)
        {
            // A newer search or closing the dialog cancelled this request.
        }
        catch (WeatherServiceException ex)
        {
            if (IsDisposed || Disposing || cts.IsCancellationRequested)
            {
                return;
            }

            lblSearchStatus.ForeColor = UiTheme.Danger;
            lblSearchStatus.Text = "Vyhledávání se nezdařilo.";
            ShowError(ex.Message);
        }
        finally
        {
            if (!IsDisposed && !Disposing)
            {
                SetSearching(false);
            }
        }
    }

    private void lstResults_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (lstResults.SelectedItem is not PlaceResult place)
        {
            return;
        }

        nudLat.Value = Math.Clamp((decimal)place.Latitude, nudLat.Minimum, nudLat.Maximum);
        nudLon.Value = Math.Clamp((decimal)place.Longitude, nudLon.Minimum, nudLon.Maximum);
        lblError.Visible = false;
        lblSearchStatus.ForeColor = UiTheme.TextMuted;
        lblSearchStatus.Text = $"Vybráno: {place}";
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        var name = txtName.Text.Trim();
        if (name.Length == 0)
        {
            ShowError("Zadej název místa.");
            txtName.Focus();
            return;
        }

        var latitude = (double)nudLat.Value;
        var longitude = (double)nudLon.Value;
        if (latitude == 0 && longitude == 0)
        {
            ShowError("Zadej souřadnice místa – použij vyhledávání podle názvu, nebo je napiš ručně.");
            btnSearch.Focus();
            return;
        }

        var model = _original?.Clone() ?? new FishingSpot();
        model.Name = name;
        model.Latitude = latitude;
        model.Longitude = longitude;
        model.Note = txtNote.Text.Trim();
        ResultSpot = model;

        DialogResult = DialogResult.OK;
        Close();
    }

    private void SetSearching(bool searching)
    {
        btnSearch.Enabled = !searching;
        btnSearch.Text = searching ? "Hledám…" : "Vyhledat podle názvu";
        UseWaitCursor = searching;
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        _searchCts?.Cancel();
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _searchCts?.Dispose();
        _searchCts = null;
        base.OnFormClosed(e);
    }
}
