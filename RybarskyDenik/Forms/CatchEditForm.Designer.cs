namespace RybarskyDenik.Forms;

partial class CatchEditForm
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
        this.lblSpecies = new System.Windows.Forms.Label();
        this.cboSpecies = new System.Windows.Forms.ComboBox();
        this.lblSpeciesInfo = new System.Windows.Forms.Label();
        this.lblWeight = new System.Windows.Forms.Label();
        this.nudWeight = new System.Windows.Forms.NumericUpDown();
        this.lblLength = new System.Windows.Forms.Label();
        this.nudLength = new System.Windows.Forms.NumericUpDown();
        this.lblCaughtAt = new System.Windows.Forms.Label();
        this.dtpCaughtAt = new System.Windows.Forms.DateTimePicker();
        this.lblSpot = new System.Windows.Forms.Label();
        this.cboSpot = new System.Windows.Forms.ComboBox();
        this.lblNote = new System.Windows.Forms.Label();
        this.txtNote = new System.Windows.Forms.TextBox();
        this.chkFavorite = new System.Windows.Forms.CheckBox();
        this.lblError = new System.Windows.Forms.Label();
        this.btnCancel = new System.Windows.Forms.Button();
        this.btnSave = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudWeight)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudLength)).BeginInit();
        this.SuspendLayout();
        //
        // lblTitle
        //
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.lblTitle.Location = new System.Drawing.Point(22, 16);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(150, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Nový úlovek";
        //
        // lblSpecies
        //
        this.lblSpecies.AutoSize = true;
        this.lblSpecies.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblSpecies.Location = new System.Drawing.Point(24, 62);
        this.lblSpecies.Name = "lblSpecies";
        this.lblSpecies.Size = new System.Drawing.Size(95, 15);
        this.lblSpecies.TabIndex = 1;
        this.lblSpecies.Text = "Druh ryby *";
        //
        // cboSpecies
        //
        this.cboSpecies.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
        this.cboSpecies.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
        this.cboSpecies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDown;
        this.cboSpecies.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cboSpecies.Location = new System.Drawing.Point(24, 82);
        this.cboSpecies.MaxLength = 60;
        this.cboSpecies.Name = "cboSpecies";
        this.cboSpecies.Size = new System.Drawing.Size(512, 25);
        this.cboSpecies.TabIndex = 0;
        this.cboSpecies.TextChanged += new System.EventHandler(this.cboSpecies_TextChanged);
        //
        // lblSpeciesInfo
        //
        this.lblSpeciesInfo.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblSpeciesInfo.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblSpeciesInfo.Location = new System.Drawing.Point(25, 112);
        this.lblSpeciesInfo.Name = "lblSpeciesInfo";
        this.lblSpeciesInfo.Size = new System.Drawing.Size(510, 36);
        this.lblSpeciesInfo.TabIndex = 2;
        this.lblSpeciesInfo.Text = "Vyber druh ze seznamu nebo napiš vlastní název ryby.";
        //
        // lblWeight
        //
        this.lblWeight.AutoSize = true;
        this.lblWeight.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblWeight.Location = new System.Drawing.Point(24, 160);
        this.lblWeight.Name = "lblWeight";
        this.lblWeight.Size = new System.Drawing.Size(85, 15);
        this.lblWeight.TabIndex = 3;
        this.lblWeight.Text = "Váha (kg) *";
        //
        // nudWeight
        //
        this.nudWeight.DecimalPlaces = 2;
        this.nudWeight.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudWeight.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
        this.nudWeight.Location = new System.Drawing.Point(24, 180);
        this.nudWeight.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
        this.nudWeight.Minimum = new decimal(new int[] { 1, 0, 0, 131072 });
        this.nudWeight.Name = "nudWeight";
        this.nudWeight.Size = new System.Drawing.Size(156, 25);
        this.nudWeight.TabIndex = 1;
        this.nudWeight.Value = new decimal(new int[] { 1, 0, 0, 0 });
        //
        // lblLength
        //
        this.lblLength.AutoSize = true;
        this.lblLength.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblLength.Location = new System.Drawing.Point(196, 160);
        this.lblLength.Name = "lblLength";
        this.lblLength.Size = new System.Drawing.Size(84, 15);
        this.lblLength.TabIndex = 5;
        this.lblLength.Text = "Délka (cm) *";
        //
        // nudLength
        //
        this.nudLength.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.nudLength.Location = new System.Drawing.Point(196, 180);
        this.nudLength.Maximum = new decimal(new int[] { 300, 0, 0, 0 });
        this.nudLength.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.nudLength.Name = "nudLength";
        this.nudLength.Size = new System.Drawing.Size(156, 25);
        this.nudLength.TabIndex = 2;
        this.nudLength.Value = new decimal(new int[] { 30, 0, 0, 0 });
        //
        // lblCaughtAt
        //
        this.lblCaughtAt.AutoSize = true;
        this.lblCaughtAt.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblCaughtAt.Location = new System.Drawing.Point(368, 160);
        this.lblCaughtAt.Name = "lblCaughtAt";
        this.lblCaughtAt.Size = new System.Drawing.Size(86, 15);
        this.lblCaughtAt.TabIndex = 7;
        this.lblCaughtAt.Text = "Datum a čas";
        //
        // dtpCaughtAt
        //
        this.dtpCaughtAt.CustomFormat = "dd.MM.yyyy HH:mm";
        this.dtpCaughtAt.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.dtpCaughtAt.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
        this.dtpCaughtAt.Location = new System.Drawing.Point(368, 180);
        this.dtpCaughtAt.Name = "dtpCaughtAt";
        this.dtpCaughtAt.Size = new System.Drawing.Size(168, 25);
        this.dtpCaughtAt.TabIndex = 3;
        //
        // lblSpot
        //
        this.lblSpot.AutoSize = true;
        this.lblSpot.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblSpot.Location = new System.Drawing.Point(24, 226);
        this.lblSpot.Name = "lblSpot";
        this.lblSpot.Size = new System.Drawing.Size(37, 15);
        this.lblSpot.TabIndex = 9;
        this.lblSpot.Text = "Místo";
        //
        // cboSpot
        //
        this.cboSpot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboSpot.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cboSpot.Location = new System.Drawing.Point(24, 246);
        this.cboSpot.Name = "cboSpot";
        this.cboSpot.Size = new System.Drawing.Size(512, 25);
        this.cboSpot.TabIndex = 4;
        //
        // lblNote
        //
        this.lblNote.AutoSize = true;
        this.lblNote.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblNote.Location = new System.Drawing.Point(24, 292);
        this.lblNote.Name = "lblNote";
        this.lblNote.Size = new System.Drawing.Size(60, 15);
        this.lblNote.TabIndex = 11;
        this.lblNote.Text = "Poznámka";
        //
        // txtNote
        //
        this.txtNote.AcceptsReturn = true;
        this.txtNote.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.txtNote.Location = new System.Drawing.Point(24, 312);
        this.txtNote.MaxLength = 500;
        this.txtNote.Multiline = true;
        this.txtNote.Name = "txtNote";
        this.txtNote.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtNote.Size = new System.Drawing.Size(512, 86);
        this.txtNote.TabIndex = 5;
        //
        // chkFavorite
        //
        this.chkFavorite.AutoSize = true;
        this.chkFavorite.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.chkFavorite.Location = new System.Drawing.Point(24, 416);
        this.chkFavorite.Name = "chkFavorite";
        this.chkFavorite.Size = new System.Drawing.Size(190, 19);
        this.chkFavorite.TabIndex = 6;
        this.chkFavorite.Text = "Označit jako oblíbený úlovek";
        this.chkFavorite.UseVisualStyleBackColor = true;
        //
        // lblError
        //
        this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblError.ForeColor = System.Drawing.Color.FromArgb(180, 48, 48);
        this.lblError.Location = new System.Drawing.Point(24, 448);
        this.lblError.Name = "lblError";
        this.lblError.Size = new System.Drawing.Size(512, 36);
        this.lblError.TabIndex = 15;
        this.lblError.Visible = false;
        //
        // btnCancel
        //
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnCancel.Location = new System.Drawing.Point(258, 500);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(112, 36);
        this.btnCancel.TabIndex = 7;
        this.btnCancel.Text = "Zrušit";
        this.btnCancel.UseVisualStyleBackColor = false;
        //
        // btnSave
        //
        this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnSave.Location = new System.Drawing.Point(382, 500);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(154, 36);
        this.btnSave.TabIndex = 8;
        this.btnSave.Text = "Uložit úlovek";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        //
        // CatchEditForm
        //
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(560, 560);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Controls.Add(this.lblError);
        this.Controls.Add(this.chkFavorite);
        this.Controls.Add(this.txtNote);
        this.Controls.Add(this.lblNote);
        this.Controls.Add(this.cboSpot);
        this.Controls.Add(this.lblSpot);
        this.Controls.Add(this.dtpCaughtAt);
        this.Controls.Add(this.lblCaughtAt);
        this.Controls.Add(this.nudLength);
        this.Controls.Add(this.lblLength);
        this.Controls.Add(this.nudWeight);
        this.Controls.Add(this.lblWeight);
        this.Controls.Add(this.lblSpeciesInfo);
        this.Controls.Add(this.cboSpecies);
        this.Controls.Add(this.lblSpecies);
        this.Controls.Add(this.lblTitle);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "CatchEditForm";
        this.ShowInTaskbar = false;
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Úlovek";
        ((System.ComponentModel.ISupportInitialize)(this.nudWeight)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudLength)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Label lblSpecies;
    private System.Windows.Forms.ComboBox cboSpecies;
    private System.Windows.Forms.Label lblSpeciesInfo;
    private System.Windows.Forms.Label lblWeight;
    private System.Windows.Forms.NumericUpDown nudWeight;
    private System.Windows.Forms.Label lblLength;
    private System.Windows.Forms.NumericUpDown nudLength;
    private System.Windows.Forms.Label lblCaughtAt;
    private System.Windows.Forms.DateTimePicker dtpCaughtAt;
    private System.Windows.Forms.Label lblSpot;
    private System.Windows.Forms.ComboBox cboSpot;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.TextBox txtNote;
    private System.Windows.Forms.CheckBox chkFavorite;
    private System.Windows.Forms.Label lblError;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Button btnSave;
}
