namespace RybarskyDenik.Controls;

partial class CatchCard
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

    #region Component Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.toolTip = new System.Windows.Forms.ToolTip(this.components);
        this.pnlStripe = new System.Windows.Forms.Panel();
        this.lblSpecies = new System.Windows.Forms.Label();
        this.btnFavorite = new System.Windows.Forms.Button();
        this.lblMeta = new System.Windows.Forms.Label();
        this.lblSpot = new System.Windows.Forms.Label();
        this.lblDate = new System.Windows.Forms.Label();
        this.lblNote = new System.Windows.Forms.Label();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.SuspendLayout();
        //
        // pnlStripe
        //
        this.pnlStripe.BackColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.pnlStripe.Dock = System.Windows.Forms.DockStyle.Left;
        this.pnlStripe.Location = new System.Drawing.Point(0, 0);
        this.pnlStripe.Name = "pnlStripe";
        this.pnlStripe.Size = new System.Drawing.Size(6, 170);
        this.pnlStripe.TabIndex = 0;
        //
        // lblSpecies
        //
        this.lblSpecies.AutoEllipsis = true;
        this.lblSpecies.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
        this.lblSpecies.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblSpecies.Location = new System.Drawing.Point(20, 9);
        this.lblSpecies.Name = "lblSpecies";
        this.lblSpecies.Size = new System.Drawing.Size(246, 28);
        this.lblSpecies.TabIndex = 1;
        this.lblSpecies.Text = "Druh ryby";
        //
        // btnFavorite
        //
        this.btnFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnFavorite.FlatAppearance.BorderSize = 0;
        this.btnFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnFavorite.Font = new System.Drawing.Font("Segoe UI", 14F);
        this.btnFavorite.ForeColor = System.Drawing.Color.FromArgb(227, 100, 20);
        this.btnFavorite.Location = new System.Drawing.Point(272, 6);
        this.btnFavorite.Name = "btnFavorite";
        this.btnFavorite.Size = new System.Drawing.Size(40, 34);
        this.btnFavorite.TabIndex = 2;
        this.btnFavorite.TabStop = false;
        this.btnFavorite.Text = "☆";
        this.btnFavorite.UseVisualStyleBackColor = false;
        this.btnFavorite.Click += new System.EventHandler(this.btnFavorite_Click);
        //
        // lblMeta
        //
        this.lblMeta.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.lblMeta.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.lblMeta.Location = new System.Drawing.Point(20, 39);
        this.lblMeta.Name = "lblMeta";
        this.lblMeta.Size = new System.Drawing.Size(292, 20);
        this.lblMeta.TabIndex = 3;
        this.lblMeta.Text = "0,00 kg  •  0 cm";
        //
        // lblSpot
        //
        this.lblSpot.AutoEllipsis = true;
        this.lblSpot.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSpot.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblSpot.Location = new System.Drawing.Point(20, 62);
        this.lblSpot.Name = "lblSpot";
        this.lblSpot.Size = new System.Drawing.Size(292, 20);
        this.lblSpot.TabIndex = 4;
        this.lblSpot.Text = "Místo: —";
        //
        // lblDate
        //
        this.lblDate.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblDate.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblDate.Location = new System.Drawing.Point(20, 82);
        this.lblDate.Name = "lblDate";
        this.lblDate.Size = new System.Drawing.Size(292, 20);
        this.lblDate.TabIndex = 5;
        this.lblDate.Text = "Dne: —";
        //
        // lblNote
        //
        this.lblNote.AutoEllipsis = true;
        this.lblNote.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
        this.lblNote.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblNote.Location = new System.Drawing.Point(20, 105);
        this.lblNote.Name = "lblNote";
        this.lblNote.Size = new System.Drawing.Size(292, 20);
        this.lblNote.TabIndex = 6;
        this.lblNote.Text = "Bez poznámky";
        //
        // btnEdit
        //
        this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnEdit.Location = new System.Drawing.Point(178, 132);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(68, 28);
        this.btnEdit.TabIndex = 7;
        this.btnEdit.Text = "Upravit";
        this.btnEdit.UseVisualStyleBackColor = false;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
        //
        // btnDelete
        //
        this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnDelete.Location = new System.Drawing.Point(252, 132);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(68, 28);
        this.btnDelete.TabIndex = 8;
        this.btnDelete.Text = "Smazat";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
        //
        // CatchCard
        //
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.Controls.Add(this.btnDelete);
        this.Controls.Add(this.btnEdit);
        this.Controls.Add(this.lblNote);
        this.Controls.Add(this.lblDate);
        this.Controls.Add(this.lblSpot);
        this.Controls.Add(this.lblMeta);
        this.Controls.Add(this.btnFavorite);
        this.Controls.Add(this.lblSpecies);
        this.Controls.Add(this.pnlStripe);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.Name = "CatchCard";
        this.Size = new System.Drawing.Size(330, 170);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.ToolTip toolTip;
    private System.Windows.Forms.Panel pnlStripe;
    private System.Windows.Forms.Label lblSpecies;
    private System.Windows.Forms.Button btnFavorite;
    private System.Windows.Forms.Label lblMeta;
    private System.Windows.Forms.Label lblSpot;
    private System.Windows.Forms.Label lblDate;
    private System.Windows.Forms.Label lblNote;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
}
