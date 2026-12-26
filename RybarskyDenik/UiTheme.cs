using System.Drawing;
using System.Windows.Forms;

namespace RybarskyDenik;

/// <summary>Shared colours and button styles for the whole application.</summary>
internal static class UiTheme
{
    public static readonly Color Primary = Color.FromArgb(15, 76, 92);
    public static readonly Color PrimaryDark = Color.FromArgb(10, 56, 68);
    public static readonly Color PrimaryLight = Color.FromArgb(224, 236, 239);
    public static readonly Color Accent = Color.FromArgb(227, 100, 20);
    public static readonly Color Background = Color.FromArgb(244, 241, 234);
    public static readonly Color Surface = Color.White;
    public static readonly Color TextPrimary = Color.FromArgb(35, 47, 52);
    public static readonly Color TextMuted = Color.FromArgb(102, 112, 117);
    public static readonly Color Border = Color.FromArgb(214, 208, 197);
    public static readonly Color Danger = Color.FromArgb(180, 48, 48);

    public static void StylePrimaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 86, 15);
        button.BackColor = Accent;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    public static void StyleSecondaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Border;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(237, 233, 225);
        button.BackColor = Surface;
        button.ForeColor = TextPrimary;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    public static void StyleHeaderButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = Color.FromArgb(82, 140, 154);
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(32, 112, 132);
        button.BackColor = Color.FromArgb(27, 99, 118);
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    public static void StyleSmallLinkButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = PrimaryLight;
        button.BackColor = Surface;
        button.ForeColor = Primary;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }

    public static void StyleDangerLinkButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 232, 232);
        button.BackColor = Surface;
        button.ForeColor = Danger;
        button.Cursor = Cursors.Hand;
        button.UseVisualStyleBackColor = false;
    }
}
