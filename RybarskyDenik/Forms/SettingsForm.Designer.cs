namespace RybarskyDenik.Forms;

partial class SettingsForm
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
        this.lblAnglerName = new System.Windows.Forms.Label();
        this.txtAnglerName = new System.Windows.Forms.TextBox();
        this.lblAnglerHint = new System.Windows.Forms.Label();
        this.lblRefresh = new System.Windows.Forms.Label();
        this.nudRefreshMinutes = new System.Windows.Forms.NumericUpDown();
        this.lblRefreshHint = new System.Windows.Forms.Label();
        this.lblDefaultSpot = new System.Windows.Forms.Label();
        this.cboDefaultSpot = new System.Windows.Forms.ComboBox();
        this.btnOpenData = new System.Windows.Forms.Button();
        this.lblDataHint = new System.Windows.Forms.Label();
        this.btnCancel = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudRefreshMinutes)).BeginInit();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.lblTitle.Location = new System.Drawing.Point(22, 16);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(210, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Nastavení aplikace";
        //
        // lblAnglerName
        //
        this.lblAnglerName.AutoSize = true;
        this.lblAnglerName.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblAnglerName.Location = new System.Drawing.Point(24, 62);
        this.lblAnglerName.Name = "lblAnglerName";
        this.lblAnglerName.Size = new System.Drawing.Size(79, 15);
        this.lblAnglerName.TabIndex = 1;
        this.lblAnglerName.Text = "Jméno rybáře";
        //
        // txtAnglerName
        //
        this.txtAnglerName.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtAnglerName.Location = new System.Drawing.Point(24, 82);
        this.txtAnglerName.MaxLength = 40;
        this.txtAnglerName.Name = "txtAnglerName";
        this.txtAnglerName.Size = new System.Drawing.Size(452, 25);
        this.txtAnglerName.TabIndex = 0;
        //
        // lblAnglerHint
        //
        this.lblAnglerHint.AutoSize = true;
        this.lblAnglerHint.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblAnglerHint.Location = new System.Drawing.Point(26, 112);
        this.lblAnglerHint.Name = "lblAnglerHint";
        this.lblAnglerHint.Size = new System.Drawing.Size(300, 15);
        this.lblAnglerHint.TabIndex = 2;
        this.lblAnglerHint.Text = "Zobrazí se v pozdravu v hlavním okně (nepovinné).";
        //
        // lblRefresh
        //
        this.lblRefresh.AutoSize = true;
        this.lblRefresh.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblRefresh.Location = new System.Drawing.Point(24, 142);
        this.lblRefresh.Name = "lblRefresh";
        this.lblRefresh.Size = new System.Drawing.Size(225, 15);
        this.lblRefresh.TabIndex = 3;
        this.lblRefresh.Text = "Automatická obnova počasí (minuty)";
        //
        // nudRefreshMinutes
        //
        this.nudRefreshMinutes.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudRefreshMinutes.Location = new System.Drawing.Point(24, 162);
        this.nudRefreshMinutes.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
        this.nudRefreshMinutes.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudRefreshMinutes.Name = "nudRefreshMinutes";
        this.nudRefreshMinutes.Size = new System.Drawing.Size(100, 25);
        this.nudRefreshMinutes.TabIndex = 1;
        this.nudRefreshMinutes.Value = new decimal(new int[] { 5, 0, 0, 0 });
        //
        // lblRefreshHint
        //
        this.lblRefreshHint.AutoSize = true;
        this.lblRefreshHint.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblRefreshHint.Location = new System.Drawing.Point(138, 167);
        this.lblRefreshHint.Name = "lblRefreshHint";
        this.lblRefreshHint.Size = new System.Drawing.Size(222, 15);
        this.lblRefreshHint.TabIndex = 5;
        this.lblRefreshHint.Text = "1–60 minut; po změně se časovač restartuje.";
        //
        // lblDefaultSpot
        //
        this.lblDefaultSpot.AutoSize = true;
        this.lblDefaultSpot.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblDefaultSpot.Location = new System.Drawing.Point(24, 200);
        this.lblDefaultSpot.Name = "lblDefaultSpot";
        this.lblDefaultSpot.Size = new System.Drawing.Size(160, 15);
        this.lblDefaultSpot.TabIndex = 6;
        this.lblDefaultSpot.Text = "Výchozí místo po spuštění";
        //
        // cboDefaultSpot
        //
        this.cboDefaultSpot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboDefaultSpot.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cboDefaultSpot.Location = new System.Drawing.Point(24, 220);
        this.cboDefaultSpot.Name = "cboDefaultSpot";
        this.cboDefaultSpot.Size = new System.Drawing.Size(452, 25);
        this.cboDefaultSpot.TabIndex = 2;
        //
        // btnOpenData
        //
        this.btnOpenData.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnOpenData.Location = new System.Drawing.Point(24, 270);
        this.btnOpenData.Name = "btnOpenData";
        this.btnOpenData.Size = new System.Drawing.Size(180, 34);
        this.btnOpenData.TabIndex = 3;
        this.btnOpenData.Text = "Otevřít složku s daty";
        this.btnOpenData.UseVisualStyleBackColor = false;
        this.btnOpenData.Click += new System.EventHandler(this.btnOpenData_Click);
        //
        // lblDataHint
        //
        this.lblDataHint.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblDataHint.Location = new System.Drawing.Point(216, 270);
        this.lblDataHint.Name = "lblDataHint";
        this.lblDataHint.Size = new System.Drawing.Size(260, 36);
        this.lblDataHint.TabIndex = 8;
        this.lblDataHint.Text = "JSON soubory: catches.json, spots.json, settings.json";
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnCancel.Location = new System.Drawing.Point(202, 324);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(112, 36);
        this.btnCancel.TabIndex = 4;
        this.btnCancel.Text = "Zrušit";
        this.btnCancel.UseVisualStyleBackColor = false;
        //
        // btnSave
        //
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnSave.Location = new System.Drawing.Point(326, 324);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(150, 36);
        this.btnSave.TabIndex = 5;
        this.btnSave.Text = "Uložit nastavení";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        //
        // SettingsForm
        //
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(500, 384);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.lblDataHint);
        this.Controls.Add(this.btnOpenData);
        this.Controls.Add(this.cboDefaultSpot);
        this.Controls.Add(this.lblDefaultSpot);
        this.Controls.Add(this.lblRefreshHint);
        this.Controls.Add(this.nudRefreshMinutes);
        this.Controls.Add(this.lblRefresh);
        this.Controls.Add(this.lblAnglerHint);
        this.Controls.Add(this.txtAnglerName);
        this.Controls.Add(this.lblAnglerName);
        this.Controls.Add(this.lblTitle);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "SettingsForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Nastavení";
        ((System.ComponentModel.ISupportInitialize)(this.nudRefreshMinutes)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblAnglerName;
    private System.Windows.Forms.TextBox txtAnglerName;
    private System.Windows.Forms.Label lblAnglerHint;
    private System.Windows.Forms.Label lblRefresh;
    private System.Windows.Forms.NumericUpDown nudRefreshMinutes;
    private System.Windows.Forms.Label lblRefreshHint;
    private System.Windows.Forms.Label lblDefaultSpot;
    private System.Windows.Forms.ComboBox cboDefaultSpot;
    private System.Windows.Forms.Button btnOpenData;
    private System.Windows.Forms.Label lblDataHint;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnSave;
}
