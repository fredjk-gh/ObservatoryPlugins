using com.github.fredjk_gh.PluginCommon.UI;
using com.github.fredjk_gh.PluginCommon.UI.Shared;
using com.github.fredjk_gh.PluginCommon.UI.Winforms.Controls;

namespace com.github.fredjk_gh.ObservatoryHelm.UI.Cards
{
    partial class StationContent
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            lblMarketId = new Label();
            label3 = new Label();
            lblStationType = new Label();
            lblStationLocation = new Label();
            lblDist = new Label();
            label10 = new Label();
            lblStationGov = new Label();
            label12 = new Label();
            lblStationPowerPlaySummary = new Label();
            label14 = new Label();
            lblStationControlFaction = new Label();
            label16 = new Label();
            lblStationEconomy = new Label();
            label18 = new Label();
            lblStationTechBrokerType = new Label();
            label20 = new Label();
            tlblLandingPads = new ThemeableImageLabel();
            chkShowDockingOverlay = new CheckBox();
            lbStationServices = new ListBox();
            lblStationMatTraderType = new Label();
            label22 = new Label();
            label23 = new Label();
            tlblCoordinates = new ThemeableImageLabel();
            cboStation = new ComboBox();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(3, 60);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 1;
            label1.Text = "Market ID:";
            // 
            // lblMarketId
            // 
            lblMarketId.Anchor = AnchorStyles.Left;
            lblMarketId.AutoSize = true;
            lblMarketId.Location = new Point(102, 60);
            lblMarketId.Name = "lblMarketId";
            lblMarketId.Size = new Size(67, 15);
            lblMarketId.TabIndex = 2;
            lblMarketId.Text = "3223343616";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Location = new Point(3, 35);
            label3.Name = "label3";
            label3.Size = new Size(74, 15);
            label3.TabIndex = 3;
            label3.Text = "Station Type:";
            // 
            // lblStationType
            // 
            lblStationType.Anchor = AnchorStyles.Left;
            lblStationType.AutoSize = true;
            lblStationType.Location = new Point(102, 35);
            lblStationType.Name = "lblStationType";
            lblStationType.Size = new Size(92, 15);
            lblStationType.TabIndex = 4;
            lblStationType.Text = "Coriolis Starport";
            // 
            // lblStationLocation
            // 
            lblStationLocation.Anchor = AnchorStyles.Left;
            lblStationLocation.AutoSize = true;
            lblStationLocation.Location = new Point(246, 35);
            lblStationLocation.Name = "lblStationLocation";
            lblStationLocation.Size = new Size(43, 15);
            lblStationLocation.TabIndex = 8;
            lblStationLocation.Text = "Orbital";
            // 
            // lblDist
            // 
            lblDist.Anchor = AnchorStyles.Right;
            lblDist.AutoSize = true;
            lblDist.Location = new Point(393, 35);
            lblDist.Name = "lblDist";
            lblDist.Size = new Size(54, 15);
            lblDist.TabIndex = 102;
            lblDist.Text = "491.87 Ls";
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Left;
            label10.AutoSize = true;
            label10.Location = new Point(3, 110);
            label10.Name = "label10";
            label10.Size = new Size(76, 15);
            label10.TabIndex = 103;
            label10.Text = "Government:";
            // 
            // lblStationGov
            // 
            lblStationGov.Anchor = AnchorStyles.Left;
            lblStationGov.AutoSize = true;
            lblStationGov.Location = new Point(102, 110);
            lblStationGov.Name = "lblStationGov";
            lblStationGov.Size = new Size(67, 15);
            lblStationGov.TabIndex = 104;
            lblStationGov.Text = "Democracy";
            // 
            // label12
            // 
            label12.Anchor = AnchorStyles.Left;
            label12.AutoSize = true;
            label12.Location = new Point(3, 85);
            label12.Name = "label12";
            label12.Size = new Size(68, 15);
            label12.TabIndex = 105;
            label12.Text = "Power Play:";
            // 
            // lblStationPowerPlaySummary
            // 
            lblStationPowerPlaySummary.Anchor = AnchorStyles.Left;
            lblStationPowerPlaySummary.AutoSize = true;
            tableLayoutPanel1.SetColumnSpan(lblStationPowerPlaySummary, 2);
            lblStationPowerPlaySummary.Location = new Point(102, 85);
            lblStationPowerPlaySummary.Name = "lblStationPowerPlaySummary";
            lblStationPowerPlaySummary.Size = new Size(138, 15);
            lblStationPowerPlaySummary.TabIndex = 106;
            lblStationPowerPlaySummary.Text = "Li Yong-Rui (Stronghold)";
            // 
            // label14
            // 
            label14.Anchor = AnchorStyles.Left;
            label14.AutoSize = true;
            label14.Location = new Point(3, 135);
            label14.Name = "label14";
            label14.Size = new Size(49, 15);
            label14.TabIndex = 107;
            label14.Text = "Faction:";
            // 
            // lblStationControlFaction
            // 
            lblStationControlFaction.Anchor = AnchorStyles.Left;
            lblStationControlFaction.AutoSize = true;
            lblStationControlFaction.Location = new Point(102, 135);
            lblStationControlFaction.Name = "lblStationControlFaction";
            lblStationControlFaction.Size = new Size(29, 15);
            lblStationControlFaction.TabIndex = 108;
            lblStationControlFaction.Text = "EXO";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(3, 160);
            label16.Margin = new Padding(3, 5, 3, 0);
            label16.Name = "label16";
            label16.Size = new Size(60, 15);
            label16.TabIndex = 109;
            label16.Text = "Economy:";
            // 
            // lblStationEconomy
            // 
            lblStationEconomy.AutoSize = true;
            lblStationEconomy.Location = new Point(102, 160);
            lblStationEconomy.Margin = new Padding(3, 5, 3, 0);
            lblStationEconomy.Name = "lblStationEconomy";
            lblStationEconomy.Size = new Size(93, 30);
            lblStationEconomy.TabIndex = 110;
            lblStationEconomy.Text = "High Tech (80%)\r\nRefinery (20%)";
            // 
            // label18
            // 
            label18.Anchor = AnchorStyles.Left;
            label18.AutoSize = true;
            label18.Location = new Point(3, 220);
            label18.Name = "label18";
            label18.Size = new Size(71, 15);
            label18.TabIndex = 111;
            label18.Text = "Tech Broker:";
            // 
            // lblStationTechBrokerType
            // 
            lblStationTechBrokerType.Anchor = AnchorStyles.Left;
            lblStationTechBrokerType.AutoSize = true;
            lblStationTechBrokerType.Location = new Point(102, 220);
            lblStationTechBrokerType.Name = "lblStationTechBrokerType";
            lblStationTechBrokerType.Size = new Size(55, 15);
            lblStationTechBrokerType.TabIndex = 112;
            lblStationTechBrokerType.Text = "Guardian";
            // 
            // label20
            // 
            label20.Anchor = AnchorStyles.Left;
            label20.AutoSize = true;
            label20.Location = new Point(3, 270);
            label20.Name = "label20";
            label20.Size = new Size(81, 15);
            label20.TabIndex = 113;
            label20.Text = "Landing Pads:";
            // 
            // tlblLandingPads
            // 
            tlblLandingPads.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlblLandingPads.AutoSize = true;
            tlblLandingPads.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlblLandingPads.BorderStyle = BorderStyle.FixedSingle;
            tlblLandingPads.ImageColor = Color.Transparent;
            tlblLandingPads.LabelPosition = LabelPositionType.Right;
            tlblLandingPads.Location = new Point(100, 276);
            tlblLandingPads.Margin = new Padding(1, 0, 1, 0);
            tlblLandingPads.Name = "tlblLandingPads";
            tlblLandingPads.Size = new Size(142, 2);
            tlblLandingPads.TabIndex = 114;
            // 
            // chkShowDockingOverlay
            // 
            chkShowDockingOverlay.Anchor = AnchorStyles.Left;
            chkShowDockingOverlay.AutoSize = true;
            chkShowDockingOverlay.Location = new Point(102, 297);
            chkShowDockingOverlay.Name = "chkShowDockingOverlay";
            chkShowDockingOverlay.Size = new Size(136, 19);
            chkShowDockingOverlay.TabIndex = 115;
            chkShowDockingOverlay.Text = "Show Docking Guide";
            chkShowDockingOverlay.UseVisualStyleBackColor = false;
            // 
            // lbStationServices
            // 
            lbStationServices.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.SetColumnSpan(lbStationServices, 3);
            lbStationServices.FormattingEnabled = true;
            lbStationServices.ItemHeight = 15;
            lbStationServices.Location = new Point(246, 133);
            lbStationServices.Name = "lbStationServices";
            tableLayoutPanel1.SetRowSpan(lbStationServices, 6);
            lbStationServices.Size = new Size(201, 184);
            lbStationServices.TabIndex = 116;
            // 
            // lblStationMatTraderType
            // 
            lblStationMatTraderType.Anchor = AnchorStyles.Left;
            lblStationMatTraderType.AutoSize = true;
            lblStationMatTraderType.Location = new Point(102, 245);
            lblStationMatTraderType.Name = "lblStationMatTraderType";
            lblStationMatTraderType.Size = new Size(53, 15);
            lblStationMatTraderType.TabIndex = 117;
            lblStationMatTraderType.Text = "Encoded";
            // 
            // label22
            // 
            label22.Anchor = AnchorStyles.Left;
            label22.AutoSize = true;
            label22.Location = new Point(3, 245);
            label22.Name = "label22";
            label22.Size = new Size(66, 15);
            label22.TabIndex = 118;
            label22.Text = "Mat Trader:";
            // 
            // label23
            // 
            label23.Anchor = AnchorStyles.Left;
            label23.AutoSize = true;
            label23.Location = new Point(246, 110);
            label23.Name = "label23";
            label23.Size = new Size(52, 15);
            label23.TabIndex = 119;
            label23.Text = "Services:";
            // 
            // tlblCoordinates
            // 
            tlblCoordinates.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tlblCoordinates.AutoSize = true;
            tlblCoordinates.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlblCoordinates.BorderStyle = BorderStyle.FixedSingle;
            tableLayoutPanel1.SetColumnSpan(tlblCoordinates, 3);
            tlblCoordinates.ImageColor = Color.Transparent;
            tlblCoordinates.LabelPosition = LabelPositionType.Right;
            tlblCoordinates.Location = new Point(246, 59);
            tlblCoordinates.Margin = new Padding(3, 0, 3, 0);
            tlblCoordinates.Name = "tlblCoordinates";
            tlblCoordinates.Size = new Size(201, 17);
            tlblCoordinates.TabIndex = 120;
            tlblCoordinates.Text = "-41.0625, -62.15625, -103.25";
            // 
            // cboStation
            // 
            cboStation.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.SetColumnSpan(cboStation, 3);
            cboStation.FlatStyle = FlatStyle.Flat;
            cboStation.FormattingEnabled = true;
            cboStation.Items.AddRange(new object[] { "Nnadi Agricultural Biome", "Heighton Manufacturing Facility", "Emeagwali's Rest", "Rothman Vista", "Inoue Industrial Site", "Clarke Botanical Habitat", "Yarovy Chemical Depot", "Cohen Cultivation Hub", "Bonfils Nutrition Collection", "Zadzisai Industrial Plant", "Suarez Agricultural Exchange", "Parekh Chemical Holdings", "Koo's Globe", "Garrido's Locus", "Pawlikowski Boarding Zone", "Endo Engineering Facility", "Gokhale Chemical Depot", "Brewer Manufacturing Forge", "Ray Gateway" });
            cboStation.Location = new Point(3, 3);
            cboStation.Name = "cboStation";
            cboStation.Size = new Size(327, 23);
            cboStation.TabIndex = 121;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 5;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 6F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.Controls.Add(cboStation, 0, 0);
            tableLayoutPanel1.Controls.Add(lbStationServices, 2, 5);
            tableLayoutPanel1.Controls.Add(lblStationMatTraderType, 1, 8);
            tableLayoutPanel1.Controls.Add(chkShowDockingOverlay, 1, 10);
            tableLayoutPanel1.Controls.Add(label22, 0, 8);
            tableLayoutPanel1.Controls.Add(tlblLandingPads, 1, 9);
            tableLayoutPanel1.Controls.Add(label23, 2, 4);
            tableLayoutPanel1.Controls.Add(label20, 0, 9);
            tableLayoutPanel1.Controls.Add(tlblCoordinates, 2, 2);
            tableLayoutPanel1.Controls.Add(label3, 0, 1);
            tableLayoutPanel1.Controls.Add(label1, 0, 2);
            tableLayoutPanel1.Controls.Add(label12, 0, 3);
            tableLayoutPanel1.Controls.Add(label10, 0, 4);
            tableLayoutPanel1.Controls.Add(lblStationTechBrokerType, 1, 7);
            tableLayoutPanel1.Controls.Add(lblStationType, 1, 1);
            tableLayoutPanel1.Controls.Add(label18, 0, 7);
            tableLayoutPanel1.Controls.Add(lblMarketId, 1, 2);
            tableLayoutPanel1.Controls.Add(lblStationEconomy, 1, 6);
            tableLayoutPanel1.Controls.Add(lblStationPowerPlaySummary, 1, 3);
            tableLayoutPanel1.Controls.Add(label16, 0, 6);
            tableLayoutPanel1.Controls.Add(lblStationGov, 1, 4);
            tableLayoutPanel1.Controls.Add(lblStationControlFaction, 1, 5);
            tableLayoutPanel1.Controls.Add(lblStationLocation, 2, 1);
            tableLayoutPanel1.Controls.Add(label14, 0, 5);
            tableLayoutPanel1.Controls.Add(lblDist, 4, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 11;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            tableLayoutPanel1.Size = new Size(450, 323);
            tableLayoutPanel1.TabIndex = 122;
            // 
            // StationContent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "StationContent";
            Size = new Size(450, 323);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label1;
        private Label lblMarketId;
        private Label label3;
        private Label lblStationType;
        private Label lblStationLocation;
        private Label lblDist;
        private Label label10;
        private Label lblStationGov;
        private Label label12;
        private Label lblStationPowerPlaySummary;
        private Label label14;
        private Label lblStationControlFaction;
        private Label label16;
        private Label lblStationEconomy;
        private Label label18;
        private Label lblStationTechBrokerType;
        private Label label20;
        private ThemeableImageLabel tlblLandingPads;
        private CheckBox chkShowDockingOverlay;
        private ListBox lbStationServices;
        private Label lblStationMatTraderType;
        private Label label22;
        private Label label23;
        private ThemeableImageLabel tlblCoordinates;
        private ComboBox cboStation;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
