using RybarskyDenik.Models;

namespace RybarskyDenik.Controls;

/// <summary>
/// UserControl that takes one <see cref="Models.Catch"/> model object and shows
/// its data. The main form creates one card for every catch in the list.
/// </summary>
public partial class CatchCard : UserControl
{
    private Catch? _catch;

    /// <summary>Raised when the user clicks "Upravit".</summary>
    public event EventHandler? EditRequested;

    /// <summary>Raised when the user clicks "Smazat".</summary>
    public event EventHandler? DeleteRequested;

    /// <summary>Raised when the user clicks the favourite star.</summary>
    public event EventHandler? FavoriteToggleRequested;

    public CatchCard()
    {
        InitializeComponent();
        DoubleBuffered = true;
        UiTheme.StyleSmallLinkButton(btnEdit);
        UiTheme.StyleDangerLinkButton(btnDelete);
    }

    /// <summary>The model object displayed by this card.</summary>
    [System.ComponentModel.Browsable(false)]
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Catch? Catch
    {
        get => _catch;
        set
        {
            _catch = value;
            Render();
        }
    }

    private void Render()
    {
        if (_catch is null)
        {
            lblSpecies.Text = "—";
            lblMeta.Text = string.Empty;
            lblSpot.Text = string.Empty;
            lblDate.Text = string.Empty;
            lblNote.Text = string.Empty;
            btnFavorite.Text = "☆";
            btnFavorite.Enabled = false;
            return;
        }

        btnFavorite.Enabled = true;
        lblSpecies.Text = _catch.SpeciesName;
        lblMeta.Text = $"{_catch.WeightKg:0.00} kg  •  {_catch.LengthCm:0} cm" +
                       (_catch.IsSpecial ? "  •  Vzácný druh" : string.Empty);
        lblMeta.ForeColor = _catch.IsSpecial ? UiTheme.Accent : UiTheme.Primary;
        lblSpot.Text = $"Místo: {(string.IsNullOrWhiteSpace(_catch.SpotName) ? "neuvedeno" : _catch.SpotName)}";
        lblDate.Text = $"Dne: {_catch.CaughtAt:dd. M. yyyy HH:mm}";
        lblNote.Text = string.IsNullOrWhiteSpace(_catch.Note) ? "Bez poznámky" : $"Poznámka: {_catch.Note.Trim()}";

        btnFavorite.Text = _catch.IsFavorite ? "★" : "☆";
        btnFavorite.ForeColor = _catch.IsFavorite ? UiTheme.Accent : Color.FromArgb(165, 172, 175);
        toolTip.SetToolTip(btnFavorite, _catch.IsFavorite ? "Odebrat z oblíbených" : "Přidat do oblíbených");
        toolTip.SetToolTip(btnEdit, "Upravit úlovek");
        toolTip.SetToolTip(btnDelete, "Smazat úlovek");
        pnlStripe.BackColor = _catch.IsSpecial ? UiTheme.Accent : UiTheme.Primary;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var pen = new Pen(UiTheme.Border);
        e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
    }

    private void btnFavorite_Click(object? sender, EventArgs e) => FavoriteToggleRequested?.Invoke(this, EventArgs.Empty);

    private void btnEdit_Click(object? sender, EventArgs e) => EditRequested?.Invoke(this, EventArgs.Empty);

    private void btnDelete_Click(object? sender, EventArgs e) => DeleteRequested?.Invoke(this, EventArgs.Empty);
}
