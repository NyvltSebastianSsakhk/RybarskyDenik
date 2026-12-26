using System.ComponentModel;
using System.Diagnostics;
using RybarskyDenik.Models;
using RybarskyDenik.Services;

namespace RybarskyDenik.Forms;

/// <summary>Dialog for editing the user settings (saved into settings.json).</summary>
public partial class SettingsForm : Form
{
    private const string NoDefaultSpotText = "— žádné —";

    public AppSettings? ResultSettings { get; private set; }

    public SettingsForm(AppSettings current, IReadOnlyList<FishingSpot> spots)
    {
        InitializeComponent();
        UiTheme.StylePrimaryButton(btnSave);
        UiTheme.StyleSecondaryButton(btnCancel);
        UiTheme.StyleSecondaryButton(btnOpenData);

        txtAnglerName.Text = current.AnglerName;
        nudRefreshMinutes.Value = Math.Clamp(current.AutoRefreshMinutes, 1, 60);

        cboDefaultSpot.Items.Add(NoDefaultSpotText);
        foreach (var spot in spots)
        {
            cboDefaultSpot.Items.Add(spot);
        }

        cboDefaultSpot.SelectedIndex = 0;
        if (current.DefaultSpotId is not null)
        {
            for (var i = 1; i < cboDefaultSpot.Items.Count; i++)
            {
                if (cboDefaultSpot.Items[i] is FishingSpot spot && spot.Id == current.DefaultSpotId)
                {
                    cboDefaultSpot.SelectedIndex = i;
                    break;
                }
            }
        }
    }

    private void btnSave_Click(object? sender, EventArgs e)
    {
        ResultSettings = new AppSettings
        {
            AnglerName = txtAnglerName.Text.Trim(),
            AutoRefreshMinutes = (int)nudRefreshMinutes.Value,
            DefaultSpotId = (cboDefaultSpot.SelectedItem as FishingSpot)?.Id
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private void btnOpenData_Click(object? sender, EventArgs e)
    {
        try
        {
            DataPaths.EnsureDirectory();
            Process.Start(new ProcessStartInfo
            {
                FileName = DataPaths.DataDirectory,
                UseShellExecute = true
            });
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
        {
            MessageBox.Show(
                this,
                "Nepodařilo se otevřít složku s daty.\n" + ex.Message,
                "Chyba",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
