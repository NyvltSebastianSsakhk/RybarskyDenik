using RybarskyDenik.Models;

namespace RybarskyDenik.Forms;

/// <summary>
/// Dialog for adding a new catch or editing an existing one. It validates the
/// inputs and returns the edited copy in <see cref="ResultCatch"/>.
/// </summary>
public partial class CatchEditForm : Form
{
    private const string NoSpotText = "— bez místa —";

    private readonly Catch? _original;

    public Catch? ResultCatch { get; private set; }

    public CatchEditForm(Catch? existing, IReadOnlyList<FishingSpot> spots)
    {
        InitializeComponent();
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);

        _original = existing;
        Text = existing is null ? "Nový úlovek" : "Úprava úlovku";
        lblTitle.Text = Text;

        foreach (var species in FishCatalog.All)
        {
            cboSpecies.Items.Add(species.Name);
        }

        cboSpot.Items.Add(NoSpotText);
        foreach (var spot in spots)
        {
            cboSpot.Items.Add(spot);
        }

        var model = existing?.Clone() ?? new Catch();
        cboSpecies.Text = model.SpeciesName;
        nudWeight.Value = Math.Clamp((decimal)model.WeightKg, nudWeight.Minimum, nudWeight.Maximum);
        nudLength.Value = Math.Clamp((decimal)model.LengthCm, nudLength.Minimum, nudLength.Maximum);
        dtpCaughtAt.Value = model.CaughtAt < dtpCaughtAt.MinDate ? DateTime.Now : model.CaughtAt;
        txtNote.Text = model.Note;
        chkFavorite.Checked = model.IsFavorite;

        cboSpot.SelectedIndex = 0;
        if (model.SpotId is not null)
        {
            for (var i = 1; i < cboSpot.Items.Count; i++)
            {
                if (cboSpot.Items[i] is FishingSpot spot && spot.Id == model.SpotId)
                {
                    cboSpot.SelectedIndex = i;
                    break;
                }
            }
        }

        if (existing is null)
        {
            nudWeight.Value = 1.00m;
            nudLength.Value = 30m;
        }

        UpdateSpeciesInfo();
    }

    private void cboSpecies_TextChanged(object? sender, EventArgs e) => UpdateSpeciesInfo();

    private void UpdateSpeciesInfo()
    {
        var species = FishCatalog.FindByName(cboSpecies.Text);
        if (species is null)
        {
            lblSpeciesInfo.Text = "Vyber druh ze seznamu nebo napiš vlastní název ryby.";
            lblSpeciesInfo.ForeColor = UiTheme.TextMuted;
            return;
        }

        lblSpeciesInfo.Text = species.Description +
                              (species.IsSpecial ? "  •  Vzácný druh (na kartě bude oranžově zvýrazněný)." : string.Empty);
        lblSpeciesInfo.ForeColor = species.IsSpecial ? UiTheme.Accent : UiTheme.TextMuted;
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        lblError.Visible = false;

        var speciesName = cboSpecies.Text.Trim();
        if (speciesName.Length == 0)
        {
            ShowError("Vyber nebo napiš druh ryby.");
            cboSpecies.Focus();
            return;
        }

        if (dtpCaughtAt.Value > DateTime.Now.AddMinutes(5))
        {
            ShowError("Datum a čas úlovku nemůže být v budoucnosti.");
            dtpCaughtAt.Focus();
            return;
        }

        var model = _original?.Clone() ?? new Catch();
        model.SpeciesName = speciesName;
        model.WeightKg = (double)nudWeight.Value;
        model.LengthCm = (double)nudLength.Value;
        model.CaughtAt = dtpCaughtAt.Value;
        model.Note = txtNote.Text.Trim();
        model.IsFavorite = chkFavorite.Checked;

        if (cboSpot.SelectedItem is FishingSpot spot)
        {
            model.SpotId = spot.Id;
            model.SpotName = spot.Name;
        }
        else
        {
            model.SpotId = null;
            model.SpotName = string.Empty;
        }

        ResultCatch = model;
        DialogResult = DialogResult.OK;
        Close();
    }

    private void ShowError(string message)
    {
        lblError.Text = message;
        lblError.Visible = true;
    }
}
