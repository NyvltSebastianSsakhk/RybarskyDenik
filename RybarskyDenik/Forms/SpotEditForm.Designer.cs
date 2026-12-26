namespace RybarskyDenik.Forms;

partial class SpotEditForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.lblTitle = new System.Windows.Forms.Label();
        this.lblName = new System.Windows.Forms.Label();
        this.txtName = new System.Windows.Forms.TextBox();
        this.lblNameHint = new System.Windows.Forms.Label();
        this.btnSearch = new System.Windows.Forms.Button();
        this.lblSearchStatus = new System.Windows.Forms.Label();
        this.lblResults = new System.Windows.Forms.Label();
        this.lstResults = new System.Windows.Forms.ListBox();
        this.lblLat = new System.Windows.Forms.Label();
        this.nudLat = new System.Windows.Forms.NumericUpDown();
        this.lblLon = new System.Windows.Forms.Label();
        this.nudLon = new System.Windows.Forms.NumericUpDown();
        this.lblCoordHint = new System.Windows.Forms.Label();
        this.lblNote = new System.Windows.Forms.Label();
        this.txtNote = new System.Windows.Forms.TextBox();
        this.lblError = new System.Windows.Forms.Label();
        this.btnCancel = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudLat)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudLon)).BeginInit();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.lblTitle.Location = new System.Drawing.Point(22, 16);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(180, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Rybolovné místo";
        //
        // lblName
        //
        this.lblName.AutoSize = true;
        this.lblName.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblName.Location = new System.Drawing.Point(24, 62);
        this.lblName.Name = "lblName";
        this.lblName.Size = new System.Drawing.Size(85, 15);
        this.lblName.TabIndex = 1;
        this.lblName.Text = "Název místa *";
        //
        // txtName
        //
        this.txtName.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtName.Location = new System.Drawing.Point(24, 82);
        this.txtName.MaxLength = 80;
        this.txtName.Name = "txtName";
        this.txtName.Size = new System.Drawing.Size(492, 25);
        this.txtName.TabIndex = 0;
        //
        // lblNameHint
        //
        this.lblNameHint.AutoSize = true;
        this.lblNameHint.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblNameHint.Location = new System.Drawing.Point(26, 112);
        this.lblNameHint.Name = "lblNameHint";
        this.lblNameHint.Size = new System.Drawing.Size(155, 15);
        this.lblNameHint.TabIndex = 2;
        this.lblNameHint.Text = "Např. Berounka – Beroun";
        //
        // btnSearch
        //
        this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnSearch.Location = new System.Drawing.Point(24, 142);
        this.btnSearch.Name = "btnSearch";
        this.btnSearch.Size = new System.Drawing.Size(190, 34);
        this.btnSearch.TabIndex = 1;
        this.btnSearch.Text = "Vyhledat podle názvu";
        this.btnSearch.UseVisualStyleBackColor = false;
        this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
        //
        // lblSearchStatus
        //
        this.lblSearchStatus.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblSearchStatus.Location = new System.Drawing.Point(228, 140);
        this.lblSearchStatus.Name = "lblSearchStatus";
        this.lblSearchStatus.Size = new System.Drawing.Size(288, 38);
        this.lblSearchStatus.TabIndex = 3;
        this.lblSearchStatus.Text = "Vyhledá souřadnice místa přes API Open-Meteo.";
        //
        // lblResults
        //
        this.lblResults.AutoSize = true;
        this.lblResults.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblResults.Location = new System.Drawing.Point(24, 190);
        this.lblResults.Name = "lblResults";
        this.lblResults.Size = new System.Drawing.Size(300, 15);
        this.lblResults.TabIndex = 4;
        this.lblResults.Text = "Nalezená místa (klikni na výsledek pro doplnění souřadnic)";
        //
        // lstResults
        //
        this.lstResults.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lstResults.FormattingEnabled = true;
        this.lstResults.IntegralHeight = false;
        this.lstResults.ItemHeight = 17;
        this.lstResults.Location = new System.Drawing.Point(24, 210);
        this.lstResults.Name = "lstResults";
        this.lstResults.Size = new System.Drawing.Size(492, 80);
        this.lstResults.TabIndex = 2;
        this.lstResults.SelectedIndexChanged += new System.EventHandler(this.lstResults_SelectedIndexChanged);
        //
        // lblLat
        //
        this.lblLat.AutoSize = true;
        this.lblLat.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblLat.Location = new System.Drawing.Point(24, 306);
        this.lblLat.Name = "lblLat";
        this.lblLat.Size = new System.Drawing.Size(100, 15);
        this.lblLat.TabIndex = 6;
        this.lblLat.Text = "Zeměpisná šířka";
        //
        // nudLat
        //
        this.nudLat.DecimalPlaces = 5;
        this.nudLat.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudLat.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
        this.nudLat.Location = new System.Drawing.Point(24, 326);
        this.nudLat.Maximum = new decimal(new int[] { 90, 0, 0, 0 });
        this.nudLat.Minimum = new decimal(new int[] { 90, 0, 0, -2147483648 });
        this.nudLat.Name = "nudLat";
        this.nudLat.Size = new System.Drawing.Size(238, 25);
        this.nudLat.TabIndex = 3;
        //
        // lblLon
        //
        this.lblLon.AutoSize = true;
        this.lblLon.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblLon.Location = new System.Drawing.Point(278, 306);
        this.lblLon.Name = "lblLon";
        this.lblLon.Size = new System.Drawing.Size(104, 15);
        this.lblLon.TabIndex = 8;
        this.lblLon.Text = "Zeměpisná délka";
        //
        // nudLon
        //
        this.nudLon.DecimalPlaces = 5;
        this.nudLon.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudLon.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
        this.nudLon.Location = new System.Drawing.Point(278, 326);
        this.nudLon.Maximum = new decimal(new int[] { 180, 0, 0, 0 });
        this.nudLon.Minimum = new decimal(new int[] { 180, 0, 0, -2147483648 });
        this.nudLon.Name = "nudLon";
        this.nudLon.Size = new System.Drawing.Size(238, 25);
        this.nudLon.TabIndex = 4;
        //
        // lblCoordHint
        //
        this.lblCoordHint.AutoSize = true;
        this.lblCoordHint.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblCoordHint.Location = new System.Drawing.Point(26, 358);
        this.lblCoordHint.Name = "lblCoordHint";
        this.lblCoordHint.Size = new System.Drawing.Size(270, 15);
        this.lblCoordHint.TabIndex = 10;
        this.lblCoordHint.Text = "Souřadnice můžeš po vyhledání i ručně upravit.";
        //
        // lblNote
        //
        this.lblNote.AutoSize = true;
        this.lblNote.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblNote.Location = new System.Drawing.Point(24, 386);
        this.lblNote.Name = "lblNote";
        this.lblNote.Size = new System.Drawing.Size(60, 15);
        this.lblNote.TabIndex = 11;
        this.lblNote.Text = "Poznámka";
        //
        // txtNote
        //
        this.txtNote.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtNote.Location = new System.Drawing.Point(24, 406);
        this.txtNote.MaxLength = 300;
        this.txtNote.Multiline = true;
        this.txtNote.Name = "txtNote";
        this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtNote.Size = new System.Drawing.Size(492, 62);
        this.txtNote.TabIndex = 5;
        //
        // lblError
        //
        this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblError.ForeColor = System.Drawing.Color.FromArgb(180, 48, 48);
        this.lblError.Location = new System.Drawing.Point(24, 474);
        this.lblError.Name = "lblError";
        this.lblError.Size = new System.Drawing.Size(492, 34);
        this.lblError.TabIndex = 14;
        this.lblError.Visible = false;
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnCancel.Location = new System.Drawing.Point(232, 512);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(112, 36);
        this.btnCancel.TabIndex = 6;
        this.btnCancel.Text = "Zrušit";
        this.btnCancel.UseVisualStyleBackColor = false;
        //
        // btnSave
        //
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnSave.Location = new System.Drawing.Point(356, 512);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(160, 36);
        this.btnSave.TabIndex = 7;
        this.btnSave.Text = "Uložit místo";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        //
        // SpotEditForm
        //
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(540, 570);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.lblError);
        this.Controls.Add(this.txtNote);
        this.Controls.Add(this.lblNote);
        this.Controls.Add(this.lblCoordHint);
        this.Controls.Add(this.nudLon);
        this.Controls.Add(this.lblLon);
        this.Controls.Add(this.nudLat);
        this.Controls.Add(this.lblLat);
        this.Controls.Add(this.lstResults);
        this.Controls.Add(this.lblResults);
        this.Controls.Add(this.lblSearchStatus);
        this.Controls.Add(this.btnSearch);
        this.Controls.Add(this.lblNameHint);
        this.Controls.Add(this.txtName);
        this.Controls.Add(this.lblName);
        this.Controls.Add(this.lblTitle);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "SpotEditForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Místo";
        ((System.ComponentModel.ISupportInitialize)(this.nudLat)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudLon)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblName;
    private System.Windows.Forms.TextBox txtName;
    private System.Windows.Forms.Label lblNameHint;
    private System.Windows.Forms.Button btnSearch;
    private System.Windows.Forms.Label lblSearchStatus;
    private System.Windows.Forms.Label lblResults;
    private System.Windows.Forms.ListBox lstResults;
    private System.Windows.Forms.Label lblLat;
    private System.Windows.Forms.NumericUpDown nudLat;
    private System.Windows.Forms.Label lblLon;
    private System.Windows.Forms.NumericUpDown nudLon;
    private System.Windows.Forms.Label lblCoordHint;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.TextBox txtNote;
    private System.Windows.Forms.Label lblError;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnSave;
}
