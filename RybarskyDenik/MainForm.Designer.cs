namespace RybarskyDenik;

partial class MainForm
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
        this.components = new System.ComponentModel.Container();
        this.toolTipWeather = new System.Windows.Forms.ToolTip(this.components);
        this.pnlContent = new System.Windows.Forms.Panel();
        this.tblContent = new System.Windows.Forms.TableLayoutPanel();
        this.pnlCatches = new System.Windows.Forms.Panel();
        this.flowCatches = new System.Windows.Forms.FlowLayoutPanel();
        this.lblEmpty = new System.Windows.Forms.Label();
        this.pnlToolbar = new System.Windows.Forms.Panel();
        this.lblCatchesTitle = new System.Windows.Forms.Label();
        this.lblCatchesSummary = new System.Windows.Forms.Label();
        this.chkFavoritesOnly = new System.Windows.Forms.CheckBox();
        this.btnAddCatch = new System.Windows.Forms.Button();
        this.pnlSidebar = new System.Windows.Forms.Panel();
        this.lblSidebarTitle = new System.Windows.Forms.Label();
        this.lblSidebarSubtitle = new System.Windows.Forms.Label();
        this.lblSpot = new System.Windows.Forms.Label();
        this.cboSpot = new System.Windows.Forms.ComboBox();
        this.btnAddSpot = new System.Windows.Forms.Button();
        this.btnEditSpot = new System.Windows.Forms.Button();
        this.btnRemoveSpot = new System.Windows.Forms.Button();
        this.pnlDivider1 = new System.Windows.Forms.Panel();
        this.lblWeatherStatus = new System.Windows.Forms.Label();
        this.lblWeatherTemp = new System.Windows.Forms.Label();
        this.lblWeatherDesc = new System.Windows.Forms.Label();
        this.pnlDivider2 = new System.Windows.Forms.Panel();
        this.lblPressureTitle = new System.Windows.Forms.Label();
        this.lblPressureValue = new System.Windows.Forms.Label();
        this.lblWindTitle = new System.Windows.Forms.Label();
        this.lblWindValue = new System.Windows.Forms.Label();
        this.lblSunriseTitle = new System.Windows.Forms.Label();
        this.lblSunriseValue = new System.Windows.Forms.Label();
        this.lblSunsetTitle = new System.Windows.Forms.Label();
        this.lblSunsetValue = new System.Windows.Forms.Label();
        this.lblWeatherUpdated = new System.Windows.Forms.Label();
        this.btnRefreshWeather = new System.Windows.Forms.Button();
        this.lblAutoRefresh = new System.Windows.Forms.Label();
        this.statusStrip = new System.Windows.Forms.StatusStrip();
        this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
        this.lblAutoInfo = new System.Windows.Forms.ToolStripStatusLabel();
        this.pnlHeader = new System.Windows.Forms.Panel();
        this.lblAppTitle = new System.Windows.Forms.Label();
        this.lblSubtitle = new System.Windows.Forms.Label();
        this.pnlHeaderRight = new System.Windows.Forms.Panel();
        this.lblGreeting = new System.Windows.Forms.Label();
        this.btnSettings = new System.Windows.Forms.Button();
        this.weatherTimer = new System.Windows.Forms.Timer(this.components);
        this.pnlContent.SuspendLayout();
        this.tblContent.SuspendLayout();
        this.pnlCatches.SuspendLayout();
        this.pnlToolbar.SuspendLayout();
        this.pnlSidebar.SuspendLayout();
        this.statusStrip.SuspendLayout();
        this.pnlHeader.SuspendLayout();
        this.pnlHeaderRight.SuspendLayout();
        this.SuspendLayout();
        //
        // pnlContent
        //
        this.pnlContent.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.pnlContent.Controls.Add(this.tblContent);
        this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlContent.Location = new System.Drawing.Point(0, 72);
        this.pnlContent.Name = "pnlContent";
        this.pnlContent.Padding = new System.Windows.Forms.Padding(20, 16, 20, 12);
        this.pnlContent.Size = new System.Drawing.Size(1180, 646);
        this.pnlContent.TabIndex = 1;
        //
        // tblContent
        //
        this.tblContent.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.tblContent.ColumnCount = 2;
        this.tblContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblContent.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 350F));
        this.tblContent.Controls.Add(this.pnlCatches, 0, 0);
        this.tblContent.Controls.Add(this.pnlSidebar, 1, 0);
        this.tblContent.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tblContent.Location = new System.Drawing.Point(20, 16);
        this.tblContent.Name = "tblContent";
        this.tblContent.RowCount = 1;
        this.tblContent.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tblContent.Size = new System.Drawing.Size(1140, 618);
        this.tblContent.TabIndex = 0;
        //
        // pnlCatches
        //
        this.pnlCatches.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.pnlCatches.Controls.Add(this.flowCatches);
        this.pnlCatches.Controls.Add(this.lblEmpty);
        this.pnlCatches.Controls.Add(this.pnlToolbar);
        this.pnlCatches.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlCatches.Location = new System.Drawing.Point(0, 0);
        this.pnlCatches.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
        this.pnlCatches.Name = "pnlCatches";
        this.pnlCatches.Size = new System.Drawing.Size(774, 618);
        this.pnlCatches.TabIndex = 0;
        //
        // flowCatches
        //
        this.flowCatches.AutoScroll = true;
        this.flowCatches.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.flowCatches.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flowCatches.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
        this.flowCatches.Location = new System.Drawing.Point(0, 64);
        this.flowCatches.Name = "flowCatches";
        this.flowCatches.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
        this.flowCatches.Size = new System.Drawing.Size(774, 554);
        this.flowCatches.TabIndex = 1;
        this.flowCatches.WrapContents = true;
        //
        // lblEmpty
        //
        this.lblEmpty.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.lblEmpty.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblEmpty.Font = new System.Drawing.Font("Segoe UI", 11F);
        this.lblEmpty.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblEmpty.Location = new System.Drawing.Point(0, 64);
        this.lblEmpty.Name = "lblEmpty";
        this.lblEmpty.Size = new System.Drawing.Size(774, 554);
        this.lblEmpty.TabIndex = 2;
        this.lblEmpty.Text = "Zatím tu nejsou žádné úlovky.";
        this.lblEmpty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        this.lblEmpty.Visible = false;
        //
        // pnlToolbar
        //
        this.pnlToolbar.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.pnlToolbar.Controls.Add(this.lblCatchesTitle);
        this.pnlToolbar.Controls.Add(this.lblCatchesSummary);
        this.pnlToolbar.Controls.Add(this.chkFavoritesOnly);
        this.pnlToolbar.Controls.Add(this.btnAddCatch);
        this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlToolbar.Location = new System.Drawing.Point(0, 0);
        this.pnlToolbar.Name = "pnlToolbar";
        this.pnlToolbar.Size = new System.Drawing.Size(774, 64);
        this.pnlToolbar.TabIndex = 0;
        //
        // lblCatchesTitle
        //
        this.lblCatchesTitle.AutoSize = true;
        this.lblCatchesTitle.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this.lblCatchesTitle.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.lblCatchesTitle.Location = new System.Drawing.Point(0, 0);
        this.lblCatchesTitle.Name = "lblCatchesTitle";
        this.lblCatchesTitle.Size = new System.Drawing.Size(135, 28);
        this.lblCatchesTitle.TabIndex = 0;
        this.lblCatchesTitle.Text = "Moje úlovky";
        //
        // lblCatchesSummary
        //
        this.lblCatchesSummary.AutoSize = true;
        this.lblCatchesSummary.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblCatchesSummary.Location = new System.Drawing.Point(2, 35);
        this.lblCatchesSummary.Name = "lblCatchesSummary";
        this.lblCatchesSummary.Size = new System.Drawing.Size(145, 15);
        this.lblCatchesSummary.TabIndex = 1;
        this.lblCatchesSummary.Text = "0 úlovků • 0 oblíbených";
        //
        // chkFavoritesOnly
        //
        this.chkFavoritesOnly.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.chkFavoritesOnly.AutoSize = true;
        this.chkFavoritesOnly.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.chkFavoritesOnly.Location = new System.Drawing.Point(652, 6);
        this.chkFavoritesOnly.Name = "chkFavoritesOnly";
        this.chkFavoritesOnly.Size = new System.Drawing.Size(94, 19);
        this.chkFavoritesOnly.TabIndex = 2;
        this.chkFavoritesOnly.Text = "Jen oblíbené";
        this.chkFavoritesOnly.UseVisualStyleBackColor = true;
        this.chkFavoritesOnly.CheckedChanged += new System.EventHandler(this.chkFavoritesOnly_CheckedChanged);
        //
        // btnAddCatch
        //
        this.btnAddCatch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
        this.btnAddCatch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.btnAddCatch.Location = new System.Drawing.Point(600, 26);
        this.btnAddCatch.Name = "btnAddCatch";
        this.btnAddCatch.Size = new System.Drawing.Size(162, 34);
        this.btnAddCatch.TabIndex = 3;
        this.btnAddCatch.Text = "+ Přidat úlovek";
        this.btnAddCatch.UseVisualStyleBackColor = false;
        this.btnAddCatch.Click += new System.EventHandler(this.btnAddCatch_Click);
        //
        // pnlSidebar
        //
        this.pnlSidebar.BackColor = System.Drawing.Color.White;
        this.pnlSidebar.Controls.Add(this.lblSidebarTitle);
        this.pnlSidebar.Controls.Add(this.lblSidebarSubtitle);
        this.pnlSidebar.Controls.Add(this.lblSpot);
        this.pnlSidebar.Controls.Add(this.cboSpot);
        this.pnlSidebar.Controls.Add(this.btnAddSpot);
        this.pnlSidebar.Controls.Add(this.btnEditSpot);
        this.pnlSidebar.Controls.Add(this.btnRemoveSpot);
        this.pnlSidebar.Controls.Add(this.pnlDivider1);
        this.pnlSidebar.Controls.Add(this.lblWeatherStatus);
        this.pnlSidebar.Controls.Add(this.lblWeatherTemp);
        this.pnlSidebar.Controls.Add(this.lblWeatherDesc);
        this.pnlSidebar.Controls.Add(this.pnlDivider2);
        this.pnlSidebar.Controls.Add(this.lblPressureTitle);
        this.pnlSidebar.Controls.Add(this.lblPressureValue);
        this.pnlSidebar.Controls.Add(this.lblWindTitle);
        this.pnlSidebar.Controls.Add(this.lblWindValue);
        this.pnlSidebar.Controls.Add(this.lblSunriseTitle);
        this.pnlSidebar.Controls.Add(this.lblSunriseValue);
        this.pnlSidebar.Controls.Add(this.lblSunsetTitle);
        this.pnlSidebar.Controls.Add(this.lblSunsetValue);
        this.pnlSidebar.Controls.Add(this.lblWeatherUpdated);
        this.pnlSidebar.Controls.Add(this.btnRefreshWeather);
        this.pnlSidebar.Controls.Add(this.lblAutoRefresh);
        this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlSidebar.Location = new System.Drawing.Point(790, 0);
        this.pnlSidebar.Margin = new System.Windows.Forms.Padding(0);
        this.pnlSidebar.Name = "pnlSidebar";
        this.pnlSidebar.Size = new System.Drawing.Size(350, 618);
        this.pnlSidebar.TabIndex = 1;
        //
        // lblSidebarTitle
        //
        this.lblSidebarTitle.AutoSize = true;
        this.lblSidebarTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        this.lblSidebarTitle.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.lblSidebarTitle.Location = new System.Drawing.Point(18, 12);
        this.lblSidebarTitle.Name = "lblSidebarTitle";
        this.lblSidebarTitle.Size = new System.Drawing.Size(140, 25);
        this.lblSidebarTitle.TabIndex = 0;
        this.lblSidebarTitle.Text = "Počasí u vody";
        //
        // lblSidebarSubtitle
        //
        this.lblSidebarSubtitle.AutoSize = true;
        this.lblSidebarSubtitle.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblSidebarSubtitle.Location = new System.Drawing.Point(20, 40);
        this.lblSidebarSubtitle.Name = "lblSidebarSubtitle";
        this.lblSidebarSubtitle.Size = new System.Drawing.Size(230, 15);
        this.lblSidebarSubtitle.TabIndex = 1;
        this.lblSidebarSubtitle.Text = "Aktuální podmínky pro vybrané místo";
        //
        // lblSpot
        //
        this.lblSpot.AutoSize = true;
        this.lblSpot.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblSpot.Location = new System.Drawing.Point(18, 66);
        this.lblSpot.Name = "lblSpot";
        this.lblSpot.Size = new System.Drawing.Size(100, 15);
        this.lblSpot.TabIndex = 2;
        this.lblSpot.Text = "Rybolovné místo";
        //
        // cboSpot
        //
        this.cboSpot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cboSpot.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.cboSpot.FormattingEnabled = true;
        this.cboSpot.IntegralHeight = false;
        this.cboSpot.Location = new System.Drawing.Point(18, 86);
        this.cboSpot.MaxDropDownItems = 10;
        this.cboSpot.Name = "cboSpot";
        this.cboSpot.Size = new System.Drawing.Size(314, 25);
        this.cboSpot.TabIndex = 3;
        this.cboSpot.SelectedIndexChanged += new System.EventHandler(this.cboSpot_SelectedIndexChanged);
        //
        // btnAddSpot
        //
        this.btnAddSpot.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnAddSpot.Location = new System.Drawing.Point(18, 119);
        this.btnAddSpot.Name = "btnAddSpot";
        this.btnAddSpot.Size = new System.Drawing.Size(98, 28);
        this.btnAddSpot.TabIndex = 4;
        this.btnAddSpot.Text = "+ Přidat";
        this.btnAddSpot.UseVisualStyleBackColor = false;
        this.btnAddSpot.Click += new System.EventHandler(this.btnAddSpot_Click);
        //
        // btnEditSpot
        //
        this.btnEditSpot.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnEditSpot.Location = new System.Drawing.Point(123, 119);
        this.btnEditSpot.Name = "btnEditSpot";
        this.btnEditSpot.Size = new System.Drawing.Size(98, 28);
        this.btnEditSpot.TabIndex = 5;
        this.btnEditSpot.Text = "Upravit";
        this.btnEditSpot.UseVisualStyleBackColor = false;
        this.btnEditSpot.Click += new System.EventHandler(this.btnEditSpot_Click);
        //
        // btnRemoveSpot
        //
        this.btnRemoveSpot.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.btnRemoveSpot.Location = new System.Drawing.Point(228, 119);
        this.btnRemoveSpot.Name = "btnRemoveSpot";
        this.btnRemoveSpot.Size = new System.Drawing.Size(104, 28);
        this.btnRemoveSpot.TabIndex = 6;
        this.btnRemoveSpot.Text = "Odebrat";
        this.btnRemoveSpot.UseVisualStyleBackColor = false;
        this.btnRemoveSpot.Click += new System.EventHandler(this.btnRemoveSpot_Click);
        //
        // pnlDivider1
        //
        this.pnlDivider1.BackColor = System.Drawing.Color.FromArgb(214, 208, 197);
        this.pnlDivider1.Location = new System.Drawing.Point(18, 159);
        this.pnlDivider1.Name = "pnlDivider1";
        this.pnlDivider1.Size = new System.Drawing.Size(314, 1);
        this.pnlDivider1.TabIndex = 7;
        //
        // lblWeatherStatus
        //
        this.lblWeatherStatus.AutoEllipsis = true;
        this.lblWeatherStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.lblWeatherStatus.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblWeatherStatus.Location = new System.Drawing.Point(18, 168);
        this.lblWeatherStatus.Name = "lblWeatherStatus";
        this.lblWeatherStatus.Size = new System.Drawing.Size(314, 40);
        this.lblWeatherStatus.TabIndex = 8;
        this.lblWeatherStatus.Text = "Vyber místo pro zobrazení počasí.";
        //
        // lblWeatherTemp
        //
        this.lblWeatherTemp.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
        this.lblWeatherTemp.ForeColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.lblWeatherTemp.Location = new System.Drawing.Point(16, 206);
        this.lblWeatherTemp.Name = "lblWeatherTemp";
        this.lblWeatherTemp.Size = new System.Drawing.Size(200, 46);
        this.lblWeatherTemp.TabIndex = 9;
        this.lblWeatherTemp.Text = "— °C";
        //
        // lblWeatherDesc
        //
        this.lblWeatherDesc.AutoEllipsis = true;
        this.lblWeatherDesc.Font = new System.Drawing.Font("Segoe UI", 11.5F);
        this.lblWeatherDesc.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblWeatherDesc.Location = new System.Drawing.Point(20, 250);
        this.lblWeatherDesc.Name = "lblWeatherDesc";
        this.lblWeatherDesc.Size = new System.Drawing.Size(312, 24);
        this.lblWeatherDesc.TabIndex = 10;
        this.lblWeatherDesc.Text = "—";
        //
        // pnlDivider2
        //
        this.pnlDivider2.BackColor = System.Drawing.Color.FromArgb(214, 208, 197);
        this.pnlDivider2.Location = new System.Drawing.Point(18, 280);
        this.pnlDivider2.Name = "pnlDivider2";
        this.pnlDivider2.Size = new System.Drawing.Size(314, 1);
        this.pnlDivider2.TabIndex = 11;
        //
        // lblPressureTitle
        //
        this.lblPressureTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblPressureTitle.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblPressureTitle.Location = new System.Drawing.Point(18, 290);
        this.lblPressureTitle.Name = "lblPressureTitle";
        this.lblPressureTitle.Size = new System.Drawing.Size(150, 20);
        this.lblPressureTitle.TabIndex = 12;
        this.lblPressureTitle.Text = "Tlak vzduchu";
        //
        // lblPressureValue
        //
        this.lblPressureValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblPressureValue.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblPressureValue.Location = new System.Drawing.Point(176, 290);
        this.lblPressureValue.Name = "lblPressureValue";
        this.lblPressureValue.Size = new System.Drawing.Size(156, 20);
        this.lblPressureValue.TabIndex = 13;
        this.lblPressureValue.Text = "— hPa";
        this.lblPressureValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblWindTitle
        //
        this.lblWindTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblWindTitle.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblWindTitle.Location = new System.Drawing.Point(18, 316);
        this.lblWindTitle.Name = "lblWindTitle";
        this.lblWindTitle.Size = new System.Drawing.Size(150, 20);
        this.lblWindTitle.TabIndex = 14;
        this.lblWindTitle.Text = "Rychlost větru";
        //
        // lblWindValue
        //
        this.lblWindValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblWindValue.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblWindValue.Location = new System.Drawing.Point(176, 316);
        this.lblWindValue.Name = "lblWindValue";
        this.lblWindValue.Size = new System.Drawing.Size(156, 20);
        this.lblWindValue.TabIndex = 15;
        this.lblWindValue.Text = "— km/h";
        this.lblWindValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblSunriseTitle
        //
        this.lblSunriseTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSunriseTitle.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblSunriseTitle.Location = new System.Drawing.Point(18, 342);
        this.lblSunriseTitle.Name = "lblSunriseTitle";
        this.lblSunriseTitle.Size = new System.Drawing.Size(150, 20);
        this.lblSunriseTitle.TabIndex = 16;
        this.lblSunriseTitle.Text = "Východ slunce";
        //
        // lblSunriseValue
        //
        this.lblSunriseValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblSunriseValue.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblSunriseValue.Location = new System.Drawing.Point(176, 342);
        this.lblSunriseValue.Name = "lblSunriseValue";
        this.lblSunriseValue.Size = new System.Drawing.Size(156, 20);
        this.lblSunriseValue.TabIndex = 17;
        this.lblSunriseValue.Text = "—";
        this.lblSunriseValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblSunsetTitle
        //
        this.lblSunsetTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSunsetTitle.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblSunsetTitle.Location = new System.Drawing.Point(18, 368);
        this.lblSunsetTitle.Name = "lblSunsetTitle";
        this.lblSunsetTitle.Size = new System.Drawing.Size(150, 20);
        this.lblSunsetTitle.TabIndex = 18;
        this.lblSunsetTitle.Text = "Západ slunce";
        //
        // lblSunsetValue
        //
        this.lblSunsetValue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        this.lblSunsetValue.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblSunsetValue.Location = new System.Drawing.Point(176, 368);
        this.lblSunsetValue.Name = "lblSunsetValue";
        this.lblSunsetValue.Size = new System.Drawing.Size(156, 20);
        this.lblSunsetValue.TabIndex = 19;
        this.lblSunsetValue.Text = "—";
        this.lblSunsetValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // lblWeatherUpdated
        //
        this.lblWeatherUpdated.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblWeatherUpdated.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblWeatherUpdated.Location = new System.Drawing.Point(18, 396);
        this.lblWeatherUpdated.Name = "lblWeatherUpdated";
        this.lblWeatherUpdated.Size = new System.Drawing.Size(314, 18);
        this.lblWeatherUpdated.TabIndex = 20;
        this.lblWeatherUpdated.Text = "Aktualizováno: —";
        //
        // btnRefreshWeather
        //
        this.btnRefreshWeather.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnRefreshWeather.Location = new System.Drawing.Point(18, 424);
        this.btnRefreshWeather.Name = "btnRefreshWeather";
        this.btnRefreshWeather.Size = new System.Drawing.Size(314, 34);
        this.btnRefreshWeather.TabIndex = 21;
        this.btnRefreshWeather.Text = "Obnovit počasí";
        this.btnRefreshWeather.UseVisualStyleBackColor = false;
        this.btnRefreshWeather.Click += new System.EventHandler(this.btnRefreshWeather_Click);
        //
        // lblAutoRefresh
        //
        this.lblAutoRefresh.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        this.lblAutoRefresh.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblAutoRefresh.Location = new System.Drawing.Point(18, 468);
        this.lblAutoRefresh.Name = "lblAutoRefresh";
        this.lblAutoRefresh.Size = new System.Drawing.Size(314, 32);
        this.lblAutoRefresh.TabIndex = 22;
        this.lblAutoRefresh.Text = "Automatická obnova počasí každých 5 min.";
        //
        // statusStrip
        //
        this.statusStrip.BackColor = System.Drawing.Color.White;
        this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus,
            this.lblAutoInfo});
        this.statusStrip.Location = new System.Drawing.Point(0, 718);
        this.statusStrip.Name = "statusStrip";
        this.statusStrip.SizingGrip = false;
        this.statusStrip.Size = new System.Drawing.Size(1180, 22);
        this.statusStrip.TabIndex = 2;
        //
        // lblStatus
        //
        this.lblStatus.AutoToolTip = true;
        this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(35, 47, 52);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(1080, 17);
        this.lblStatus.Spring = true;
        this.lblStatus.Text = "Připraveno";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        //
        // lblAutoInfo
        //
        this.lblAutoInfo.ForeColor = System.Drawing.Color.FromArgb(102, 112, 117);
        this.lblAutoInfo.Name = "lblAutoInfo";
        this.lblAutoInfo.Size = new System.Drawing.Size(85, 17);
        this.lblAutoInfo.Text = "Auto-obnova: 5 min";
        //
        // pnlHeader
        //
        this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.pnlHeader.Controls.Add(this.lblAppTitle);
        this.pnlHeader.Controls.Add(this.lblSubtitle);
        this.pnlHeader.Controls.Add(this.pnlHeaderRight);
        this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlHeader.Location = new System.Drawing.Point(0, 0);
        this.pnlHeader.Name = "pnlHeader";
        this.pnlHeader.Size = new System.Drawing.Size(1180, 72);
        this.pnlHeader.TabIndex = 0;
        //
        // lblAppTitle
        //
        this.lblAppTitle.AutoSize = true;
        this.lblAppTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblAppTitle.ForeColor = System.Drawing.Color.White;
        this.lblAppTitle.Location = new System.Drawing.Point(22, 8);
        this.lblAppTitle.Name = "lblAppTitle";
        this.lblAppTitle.Size = new System.Drawing.Size(200, 32);
        this.lblAppTitle.TabIndex = 0;
        this.lblAppTitle.Text = "Rybářský deník";
        //
        // lblSubtitle
        //
        this.lblSubtitle.AutoSize = true;
        this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(190, 224, 232);
        this.lblSubtitle.Location = new System.Drawing.Point(25, 44);
        this.lblSubtitle.Name = "lblSubtitle";
        this.lblSubtitle.Size = new System.Drawing.Size(225, 17);
        this.lblSubtitle.TabIndex = 1;
        this.lblSubtitle.Text = "Přehled úlovků a podmínek u vody";
        //
        // pnlHeaderRight
        //
        this.pnlHeaderRight.BackColor = System.Drawing.Color.FromArgb(15, 76, 92);
        this.pnlHeaderRight.Controls.Add(this.lblGreeting);
        this.pnlHeaderRight.Controls.Add(this.btnSettings);
        this.pnlHeaderRight.Dock = System.Windows.Forms.DockStyle.Right;
        this.pnlHeaderRight.Location = new System.Drawing.Point(860, 0);
        this.pnlHeaderRight.Name = "pnlHeaderRight";
        this.pnlHeaderRight.Size = new System.Drawing.Size(320, 72);
        this.pnlHeaderRight.TabIndex = 2;
        //
        // lblGreeting
        //
        this.lblGreeting.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        this.lblGreeting.ForeColor = System.Drawing.Color.White;
        this.lblGreeting.Location = new System.Drawing.Point(10, 12);
        this.lblGreeting.Name = "lblGreeting";
        this.lblGreeting.Size = new System.Drawing.Size(292, 24);
        this.lblGreeting.TabIndex = 0;
        this.lblGreeting.Text = "Ahoj, rybáři!";
        this.lblGreeting.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        //
        // btnSettings
        //
        this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.btnSettings.Location = new System.Drawing.Point(172, 36);
        this.btnSettings.Name = "btnSettings";
        this.btnSettings.Size = new System.Drawing.Size(130, 30);
        this.btnSettings.TabIndex = 1;
        this.btnSettings.Text = "Nastavení";
        this.btnSettings.UseVisualStyleBackColor = false;
        this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
        //
        // weatherTimer
        //
        this.weatherTimer.Interval = 300000;
        this.weatherTimer.Tick += new System.EventHandler(this.weatherTimer_Tick);
        //
        // MainForm
        //
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(244, 241, 234);
        this.ClientSize = new System.Drawing.Size(1180, 740);
        this.Controls.Add(this.pnlContent);
        this.Controls.Add(this.statusStrip);
        this.Controls.Add(this.pnlHeader);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(1020, 700);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Rybářský deník";
        this.pnlContent.ResumeLayout(false);
        this.tblContent.ResumeLayout(false);
        this.pnlCatches.ResumeLayout(false);
        this.pnlToolbar.ResumeLayout(false);
        this.pnlToolbar.PerformLayout();
        this.pnlSidebar.ResumeLayout(false);
        this.pnlSidebar.PerformLayout();
        this.statusStrip.ResumeLayout(false);
        this.statusStrip.PerformLayout();
        this.pnlHeader.ResumeLayout(false);
        this.pnlHeader.PerformLayout();
        this.pnlHeaderRight.ResumeLayout(false);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Panel pnlContent;
    private System.Windows.Forms.TableLayoutPanel tblContent;
    private System.Windows.Forms.Panel pnlCatches;
    private System.Windows.Forms.FlowLayoutPanel flowCatches;
    private System.Windows.Forms.Label lblEmpty;
    private System.Windows.Forms.Panel pnlToolbar;
    private System.Windows.Forms.Label lblCatchesTitle;
    private System.Windows.Forms.Label lblCatchesSummary;
    private System.Windows.Forms.CheckBox chkFavoritesOnly;
    private System.Windows.Forms.Button btnAddCatch;
    private System.Windows.Forms.Panel pnlSidebar;
    private System.Windows.Forms.Label lblSidebarTitle;
    private System.Windows.Forms.Label lblSidebarSubtitle;
    private System.Windows.Forms.Label lblSpot;
    private System.Windows.Forms.ComboBox cboSpot;
    private System.Windows.Forms.Button btnAddSpot;
    private System.Windows.Forms.Button btnEditSpot;
    private System.Windows.Forms.Button btnRemoveSpot;
    private System.Windows.Forms.Panel pnlDivider1;
    private System.Windows.Forms.Label lblWeatherStatus;
    private System.Windows.Forms.Label lblWeatherTemp;
    private System.Windows.Forms.Label lblWeatherDesc;
    private System.Windows.Forms.Panel pnlDivider2;
    private System.Windows.Forms.Label lblPressureTitle;
    private System.Windows.Forms.Label lblPressureValue;
    private System.Windows.Forms.Label lblWindTitle;
    private System.Windows.Forms.Label lblWindValue;
    private System.Windows.Forms.Label lblSunriseTitle;
    private System.Windows.Forms.Label lblSunriseValue;
    private System.Windows.Forms.Label lblSunsetTitle;
    private System.Windows.Forms.Label lblSunsetValue;
    private System.Windows.Forms.Label lblWeatherUpdated;
    private System.Windows.Forms.Button btnRefreshWeather;
    private System.Windows.Forms.Label lblAutoRefresh;
    private System.Windows.Forms.StatusStrip statusStrip;
    private System.Windows.Forms.ToolStripStatusLabel lblStatus;
    private System.Windows.Forms.ToolStripStatusLabel lblAutoInfo;
    private System.Windows.Forms.Panel pnlHeader;
    private System.Windows.Forms.Label lblAppTitle;
    private System.Windows.Forms.Label lblSubtitle;
    private System.Windows.Forms.Panel pnlHeaderRight;
    private System.Windows.Forms.Label lblGreeting;
    private System.Windows.Forms.Button btnSettings;
    private System.Windows.Forms.Timer weatherTimer;
    private System.Windows.Forms.ToolTip toolTipWeather;
}
