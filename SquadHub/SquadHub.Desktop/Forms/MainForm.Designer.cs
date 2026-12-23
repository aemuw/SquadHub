#nullable disable

namespace SquadHub.Desktop.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            rootLayout = new TableLayoutPanel();
            sidebarPanel = new Panel();
            sidebarLayout = new TableLayoutPanel();
            brandPanel = new Panel();
            logoPanel = new Panel();
            lblLogoMark = new Label();
            lblBrandName = new Label();
            lblBrandSubtitle = new Label();

            navigationPanel = new FlowLayoutPanel();
            lblMainSection = new Label();
            btnOverview = new Button();
            btnPlayers = new Button();
            btnTeams = new Button();
            lblManagementSection = new Label();
            btnSports = new Button();
            btnMedical = new Button();
            btnContracts = new Button();
            btnReports = new Button();

            sidebarFooterPanel = new Panel();
            btnSettings = new Button();
            lblVersion = new Label();

            workspacePanel = new Panel();
            workspaceLayout = new TableLayoutPanel();
            topBarPanel = new Panel();
            topBarLayout = new TableLayoutPanel();
            topBarTitlePanel = new Panel();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();
            lblEnvironmentBadge = new Label();

            contentPanel = new Panel();
            dashboardPanel = new Panel();
            dashboardLayout = new TableLayoutPanel();
            dashboardIntroPanel = new Panel();
            lblDashboardSectionTitle = new Label();
            lblDashboardSectionSubtitle = new Label();

            statsLayout = new TableLayoutPanel();

            cardPlayers = new Panel();
            lblPlayersCaption = new Label();
            lblPlayersValue = new Label();
            lblPlayersHint = new Label();

            cardContracts = new Panel();
            lblContractsCaption = new Label();
            lblContractsValue = new Label();
            lblContractsHint = new Label();

            cardAvailability = new Panel();
            lblAvailabilityCaption = new Label();
            lblAvailabilityValue = new Label();
            lblAvailabilityHint = new Label();

            cardEvents = new Panel();
            lblEventsCaption = new Label();
            lblEventsValue = new Label();
            lblEventsHint = new Label();

            lowerCardsLayout = new TableLayoutPanel();

            cardActivity = new Panel();
            lblActivityTitle = new Label();
            lblActivitySubtitle = new Label();
            lblActivityEmptyTitle = new Label();
            lblActivityEmptyDescription = new Label();

            cardUpcoming = new Panel();
            lblUpcomingTitle = new Label();
            lblUpcomingSubtitle = new Label();
            lblUpcomingEmptyTitle = new Label();
            lblUpcomingEmptyDescription = new Label();

            placeholderPanel = new Panel();
            lblPlaceholderTitle = new Label();
            lblPlaceholderDescription = new Label();

            rootLayout.SuspendLayout();
            sidebarPanel.SuspendLayout();
            sidebarLayout.SuspendLayout();
            brandPanel.SuspendLayout();
            logoPanel.SuspendLayout();
            navigationPanel.SuspendLayout();
            sidebarFooterPanel.SuspendLayout();

            workspacePanel.SuspendLayout();
            workspaceLayout.SuspendLayout();
            topBarPanel.SuspendLayout();
            topBarLayout.SuspendLayout();
            topBarTitlePanel.SuspendLayout();

            contentPanel.SuspendLayout();
            dashboardPanel.SuspendLayout();
            dashboardLayout.SuspendLayout();
            dashboardIntroPanel.SuspendLayout();
            statsLayout.SuspendLayout();
            lowerCardsLayout.SuspendLayout();

            cardPlayers.SuspendLayout();
            cardContracts.SuspendLayout();
            cardAvailability.SuspendLayout();
            cardEvents.SuspendLayout();

            cardActivity.SuspendLayout();
            cardUpcoming.SuspendLayout();

            placeholderPanel.SuspendLayout();

            SuspendLayout();

            // MainForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1440, 900);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            Text = "SquadHub — Управління футбольним клубом";
            Name = "MainForm";

            // rootLayout
            rootLayout.ColumnCount = 2;
            rootLayout.RowCount = 1;
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Margin = new Padding(0);
            rootLayout.Padding = new Padding(0);
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(sidebarPanel, 0, 0);
            rootLayout.Controls.Add(workspacePanel, 1, 0);

            // sidebarPanel
            sidebarPanel.Dock = DockStyle.Fill;
            sidebarPanel.BackColor = Color.White;
            sidebarPanel.Margin = new Padding(0);
            sidebarPanel.Padding = new Padding(0);
            sidebarPanel.Controls.Add(sidebarLayout);

            // sidebarLayout
            sidebarLayout.ColumnCount = 1;
            sidebarLayout.RowCount = 3;
            sidebarLayout.Dock = DockStyle.Fill;
            sidebarLayout.Margin = new Padding(0);
            sidebarLayout.Padding = new Padding(0);
            sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            sidebarLayout.Controls.Add(brandPanel, 0, 0);
            sidebarLayout.Controls.Add(navigationPanel, 0, 1);
            sidebarLayout.Controls.Add(sidebarFooterPanel, 0, 2);

            // brandPanel
            brandPanel.Dock = DockStyle.Fill;
            brandPanel.BackColor = Color.White;
            brandPanel.Padding = new Padding(20, 20, 10, 10);

            // logoPanel
            logoPanel.Location = new Point(20, 23);
            logoPanel.Size = new Size(42, 42);
            logoPanel.BackColor = Color.FromArgb(41, 75, 112);
            logoPanel.Controls.Add(lblLogoMark);

            // lblLogoMark
            lblLogoMark.Dock = DockStyle.Fill;
            lblLogoMark.Text = "SH";
            lblLogoMark.TextAlign = ContentAlignment.MiddleCenter;
            lblLogoMark.ForeColor = Color.White;
            lblLogoMark.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // lblBrandName
            lblBrandName.Location = new Point(74, 22);
            lblBrandName.Size = new Size(145, 27);
            lblBrandName.Text = "SquadHub";
            lblBrandName.ForeColor = Color.FromArgb(38, 52, 69);
            lblBrandName.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBrandName.TextAlign = ContentAlignment.MiddleLeft;

            // lblBrandSubtitle
            lblBrandSubtitle.Location = new Point(75, 49);
            lblBrandSubtitle.Size = new Size(150, 18);
            lblBrandSubtitle.Text = "FOOTBALL CLUB SYSTEM";
            lblBrandSubtitle.ForeColor = Color.FromArgb(113, 128, 150);
            lblBrandSubtitle.Font = new Font("Segoe UI", 7F, FontStyle.Regular);

            brandPanel.Controls.Add(lblBrandSubtitle);
            brandPanel.Controls.Add(lblBrandName);
            brandPanel.Controls.Add(logoPanel);

            // navigationPanel
            navigationPanel.Dock = DockStyle.Fill;
            navigationPanel.FlowDirection = FlowDirection.TopDown;
            navigationPanel.WrapContents = false;
            navigationPanel.AutoScroll = true;
            navigationPanel.BackColor = Color.White;
            navigationPanel.Padding = new Padding(16, 10, 16, 10);

            // Navigation section labels
            lblMainSection.Text = "ГОЛОВНЕ";
            lblMainSection.Size = new Size(212, 28);
            lblMainSection.Margin = new Padding(0, 0, 0, 3);
            lblMainSection.ForeColor = Color.FromArgb(139, 151, 166);
            lblMainSection.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblMainSection.TextAlign = ContentAlignment.MiddleLeft;

            lblManagementSection.Text = "УПРАВЛІННЯ";
            lblManagementSection.Size = new Size(212, 28);
            lblManagementSection.Margin = new Padding(0, 12, 0, 3);
            lblManagementSection.ForeColor = Color.FromArgb(139, 151, 166);
            lblManagementSection.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblManagementSection.TextAlign = ContentAlignment.MiddleLeft;

            // Navigation buttons
            ConfigureNavigationButton(btnOverview, "Огляд");
            ConfigureNavigationButton(btnPlayers, "Гравці");
            ConfigureNavigationButton(btnTeams, "Команди та сезони");
            ConfigureNavigationButton(btnSports, "Спортивна діяльність");
            ConfigureNavigationButton(btnMedical, "Медицина");
            ConfigureNavigationButton(btnContracts, "Контракти");
            ConfigureNavigationButton(btnReports, "Звіти");

            navigationPanel.Controls.Add(lblMainSection);
            navigationPanel.Controls.Add(btnOverview);
            navigationPanel.Controls.Add(btnPlayers);
            navigationPanel.Controls.Add(btnTeams);
            navigationPanel.Controls.Add(lblManagementSection);
            navigationPanel.Controls.Add(btnSports);
            navigationPanel.Controls.Add(btnMedical);
            navigationPanel.Controls.Add(btnContracts);
            navigationPanel.Controls.Add(btnReports);

            // sidebarFooterPanel
            sidebarFooterPanel.Dock = DockStyle.Fill;
            sidebarFooterPanel.BackColor = Color.White;
            sidebarFooterPanel.Padding = new Padding(16, 5, 16, 8);

            ConfigureNavigationButton(btnSettings, "Налаштування");
            btnSettings.Location = new Point(16, 5);
            btnSettings.Margin = new Padding(0);
            btnSettings.Width = 212;

            // lblVersion
            lblVersion.Location = new Point(18, 49);
            lblVersion.Size = new Size(205, 18);
            lblVersion.Text = "SquadHub • Development version";
            lblVersion.ForeColor = Color.FromArgb(154, 165, 177);
            lblVersion.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular);
            lblVersion.TextAlign = ContentAlignment.MiddleLeft;

            sidebarFooterPanel.Controls.Add(btnSettings);
            sidebarFooterPanel.Controls.Add(lblVersion);

            // workspacePanel
            workspacePanel.Dock = DockStyle.Fill;
            workspacePanel.BackColor = Color.FromArgb(245, 247, 250);
            workspacePanel.Margin = new Padding(0);
            workspacePanel.Controls.Add(workspaceLayout);

            // workspaceLayout
            workspaceLayout.ColumnCount = 1;
            workspaceLayout.RowCount = 2;
            workspaceLayout.Dock = DockStyle.Fill;
            workspaceLayout.Margin = new Padding(0);
            workspaceLayout.Padding = new Padding(0);
            workspaceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            workspaceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            workspaceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            workspaceLayout.Controls.Add(topBarPanel, 0, 0);
            workspaceLayout.Controls.Add(contentPanel, 0, 1);

            // topBarPanel
            topBarPanel.Dock = DockStyle.Fill;
            topBarPanel.BackColor = Color.White;
            topBarPanel.Padding = new Padding(28, 10, 28, 10);

            // topBarLayout
            topBarLayout.ColumnCount = 2;
            topBarLayout.RowCount = 1;
            topBarLayout.Dock = DockStyle.Fill;
            topBarLayout.Margin = new Padding(0);
            topBarLayout.Padding = new Padding(0);
            topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            topBarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            topBarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            topBarLayout.Controls.Add(topBarTitlePanel, 0, 0);
            topBarLayout.Controls.Add(lblEnvironmentBadge, 1, 0);

            // topBarTitlePanel
            topBarTitlePanel.Dock = DockStyle.Fill;
            topBarTitlePanel.BackColor = Color.White;

            // lblPageTitle
            lblPageTitle.Location = new Point(0, 7);
            lblPageTitle.Size = new Size(500, 29);
            lblPageTitle.Text = "Огляд";
            lblPageTitle.ForeColor = Color.FromArgb(38, 52, 69);
            lblPageTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);

            // lblPageSubtitle
            lblPageSubtitle.Location = new Point(1, 39);
            lblPageSubtitle.Size = new Size(600, 20);
            lblPageSubtitle.Text = "Загальна інформація про футбольний клуб";
            lblPageSubtitle.ForeColor = Color.FromArgb(113, 128, 150);
            lblPageSubtitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);

            topBarTitlePanel.Controls.Add(lblPageTitle);
            topBarTitlePanel.Controls.Add(lblPageSubtitle);

            // lblEnvironmentBadge
            lblEnvironmentBadge.Dock = DockStyle.Fill;
            lblEnvironmentBadge.Text = "DESKTOP APP";
            lblEnvironmentBadge.TextAlign = ContentAlignment.MiddleCenter;
            lblEnvironmentBadge.ForeColor = Color.FromArgb(41, 75, 112);
            lblEnvironmentBadge.BackColor = Color.FromArgb(235, 241, 247);
            lblEnvironmentBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblEnvironmentBadge.Margin = new Padding(8, 10, 0, 10);

            topBarPanel.Controls.Add(topBarLayout);

            // contentPanel
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Color.FromArgb(245, 247, 250);
            contentPanel.Padding = new Padding(28, 24, 28, 24);
            contentPanel.Controls.Add(placeholderPanel);
            contentPanel.Controls.Add(dashboardPanel);

            // dashboardPanel
            dashboardPanel.Dock = DockStyle.Fill;
            dashboardPanel.BackColor = Color.FromArgb(245, 247, 250);
            dashboardPanel.Controls.Add(dashboardLayout);

            // dashboardLayout
            dashboardLayout.ColumnCount = 1;
            dashboardLayout.RowCount = 3;
            dashboardLayout.Dock = DockStyle.Fill;
            dashboardLayout.Margin = new Padding(0);
            dashboardLayout.Padding = new Padding(0);
            dashboardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 142F));
            dashboardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            dashboardLayout.Controls.Add(dashboardIntroPanel, 0, 0);
            dashboardLayout.Controls.Add(statsLayout, 0, 1);
            dashboardLayout.Controls.Add(lowerCardsLayout, 0, 2);

            // dashboardIntroPanel
            dashboardIntroPanel.Dock = DockStyle.Fill;
            dashboardIntroPanel.BackColor = Color.FromArgb(245, 247, 250);

            // lblDashboardSectionTitle
            lblDashboardSectionTitle.Location = new Point(0, 0);
            lblDashboardSectionTitle.Size = new Size(500, 28);
            lblDashboardSectionTitle.Text = "Показники клубу";
            lblDashboardSectionTitle.ForeColor = Color.FromArgb(38, 52, 69);
            lblDashboardSectionTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // lblDashboardSectionSubtitle
            lblDashboardSectionSubtitle.Location = new Point(1, 31);
            lblDashboardSectionSubtitle.Size = new Size(600, 22);
            lblDashboardSectionSubtitle.Text = "Короткий огляд основних процесів та стану клубу";
            lblDashboardSectionSubtitle.ForeColor = Color.FromArgb(113, 128, 150);
            lblDashboardSectionSubtitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);

            dashboardIntroPanel.Controls.Add(lblDashboardSectionTitle);
            dashboardIntroPanel.Controls.Add(lblDashboardSectionSubtitle);

            // statsLayout
            statsLayout.ColumnCount = 4;
            statsLayout.RowCount = 1;
            statsLayout.Dock = DockStyle.Fill;
            statsLayout.Margin = new Padding(0);
            statsLayout.Padding = new Padding(0);
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Metric cards
            ConfigureMetricCard(cardPlayers, lblPlayersCaption,
                lblPlayersValue, lblPlayersHint,
                "Гравці", "—", "Загальна кількість у клубі");

            ConfigureMetricCard(cardContracts, lblContractsCaption,
                lblContractsValue, lblContractsHint,
                "Активні контракти", "—", "Чинні угоди з гравцями");

            ConfigureMetricCard(cardAvailability, lblAvailabilityCaption,
                lblAvailabilityValue, lblAvailabilityHint,
                "Доступність складу", "—", "Медичний статус гравців");

            ConfigureMetricCard(cardEvents, lblEventsCaption,
                lblEventsValue, lblEventsHint,
                "Найближчі події", "—", "Тренування та матчі");

            statsLayout.Controls.Add(cardPlayers, 0, 0);
            statsLayout.Controls.Add(cardContracts, 1, 0);
            statsLayout.Controls.Add(cardAvailability, 2, 0);
            statsLayout.Controls.Add(cardEvents, 3, 0);

            // lowerCardsLayout
            lowerCardsLayout.ColumnCount = 2;
            lowerCardsLayout.RowCount = 1;
            lowerCardsLayout.Dock = DockStyle.Fill;
            lowerCardsLayout.Margin = new Padding(0);
            lowerCardsLayout.Padding = new Padding(0, 16, 0, 0);
            lowerCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            lowerCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            lowerCardsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // cardActivity
            ConfigureInformationCard(
                cardActivity,
                lblActivityTitle,
                lblActivitySubtitle,
                lblActivityEmptyTitle,
                lblActivityEmptyDescription,
                "Останні події",
                "Історія змін та дій у клубі",
                "Подій поки немає",
                "Коли система почне зберігати дані, тут відображатиметься історія активності.");

            // cardUpcoming
            ConfigureInformationCard(
                cardUpcoming,
                lblUpcomingTitle,
                lblUpcomingSubtitle,
                lblUpcomingEmptyTitle,
                lblUpcomingEmptyDescription,
                "Найближчі події",
                "Тренування та матчі за розкладом",
                "Розклад поки порожній",
                "Тут відображатимуться заплановані тренування та майбутні матчі.");

            lowerCardsLayout.Controls.Add(cardActivity, 0, 0);
            lowerCardsLayout.Controls.Add(cardUpcoming, 1, 0);

            // placeholderPanel
            placeholderPanel.Dock = DockStyle.Fill;
            placeholderPanel.BackColor = Color.FromArgb(245, 247, 250);
            placeholderPanel.Padding = new Padding(10, 70, 10, 10);
            placeholderPanel.Visible = false;

            // lblPlaceholderTitle
            lblPlaceholderTitle.Dock = DockStyle.Top;
            lblPlaceholderTitle.Height = 42;
            lblPlaceholderTitle.Text = "Розділ";
            lblPlaceholderTitle.ForeColor = Color.FromArgb(38, 52, 69);
            lblPlaceholderTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblPlaceholderTitle.TextAlign = ContentAlignment.MiddleCenter;

            // lblPlaceholderDescription
            lblPlaceholderDescription.Dock = DockStyle.Top;
            lblPlaceholderDescription.Height = 65;
            lblPlaceholderDescription.Text =
                "Цей модуль буде реалізовано на наступних етапах розробки SquadHub.";
            lblPlaceholderDescription.ForeColor = Color.FromArgb(113, 128, 150);
            lblPlaceholderDescription.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPlaceholderDescription.TextAlign = ContentAlignment.TopCenter;

            placeholderPanel.Controls.Add(lblPlaceholderDescription);
            placeholderPanel.Controls.Add(lblPlaceholderTitle);

            // Add root layout
            Controls.Add(rootLayout);

            // Resume layouts
            placeholderPanel.ResumeLayout(false);

            cardUpcoming.ResumeLayout(false);
            cardActivity.ResumeLayout(false);

            cardEvents.ResumeLayout(false);
            cardAvailability.ResumeLayout(false);
            cardContracts.ResumeLayout(false);
            cardPlayers.ResumeLayout(false);

            lowerCardsLayout.ResumeLayout(false);
            statsLayout.ResumeLayout(false);
            dashboardIntroPanel.ResumeLayout(false);
            dashboardLayout.ResumeLayout(false);
            dashboardPanel.ResumeLayout(false);

            contentPanel.ResumeLayout(false);
            topBarTitlePanel.ResumeLayout(false);
            topBarLayout.ResumeLayout(false);
            topBarPanel.ResumeLayout(false);
            workspaceLayout.ResumeLayout(false);
            workspacePanel.ResumeLayout(false);

            sidebarFooterPanel.ResumeLayout(false);
            navigationPanel.ResumeLayout(false);
            navigationPanel.PerformLayout();
            logoPanel.ResumeLayout(false);
            brandPanel.ResumeLayout(false);
            sidebarLayout.ResumeLayout(false);
            sidebarPanel.ResumeLayout(false);
            rootLayout.ResumeLayout(false);

            ResumeLayout(false);
        }

        private void ConfigureNavigationButton(Button button, string text)
        {
            button.Text = text;
            button.Size = new Size(212, 42);
            button.Height = 42;
            button.Margin = new Padding(0, 0, 0, 4);
            button.Padding = new Padding(12, 0, 5, 0);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = Color.FromArgb(244, 247, 250);
            button.FlatAppearance.MouseDownBackColor = Color.FromArgb(232, 238, 245);
            button.BackColor = Color.White;
            button.ForeColor = Color.FromArgb(66, 84, 102);
            button.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
        }

        private void ConfigureMetricCard(
            Panel card,
            Label caption,
            Label value,
            Label hint,
            string captionText,
            string valueText,
            string hintText)
        {
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(0, 0, 12, 0);
            card.Padding = new Padding(14, 10, 14, 8);

            caption.Dock = DockStyle.Top;
            caption.Height = 24;
            caption.Text = captionText;
            caption.ForeColor = Color.FromArgb(113, 128, 150);
            caption.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            caption.TextAlign = ContentAlignment.MiddleLeft;

            value.Dock = DockStyle.Top;
            value.Height = 39;
            value.Text = valueText;
            value.ForeColor = Color.FromArgb(38, 52, 69);
            value.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            value.TextAlign = ContentAlignment.MiddleLeft;

            hint.Dock = DockStyle.Fill;
            hint.Text = hintText;
            hint.ForeColor = Color.FromArgb(139, 151, 166);
            hint.Font = new Font("Segoe UI", 7.5F, FontStyle.Regular);
            hint.TextAlign = ContentAlignment.MiddleLeft;

            card.Controls.Add(hint);
            card.Controls.Add(value);
            card.Controls.Add(caption);
        }

        private void ConfigureInformationCard(
            Panel card,
            Label title,
            Label subtitle,
            Label emptyTitle,
            Label emptyDescription,
            string titleText,
            string subtitleText,
            string emptyTitleText,
            string emptyDescriptionText)
        {
            card.Dock = DockStyle.Fill;
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(0, 0, 12, 0);
            card.Padding = new Padding(18, 14, 18, 14);

            title.Location = new Point(18, 14);
            title.Size = new Size(400, 26);
            title.Text = titleText;
            title.ForeColor = Color.FromArgb(38, 52, 69);
            title.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            subtitle.Location = new Point(19, 42);
            subtitle.Size = new Size(420, 22);
            subtitle.Text = subtitleText;
            subtitle.ForeColor = Color.FromArgb(139, 151, 166);
            subtitle.Font = new Font("Segoe UI", 8F, FontStyle.Regular);

            emptyTitle.Location = new Point(20, 105);
            emptyTitle.Size = new Size(420, 27);
            emptyTitle.Text = emptyTitleText;
            emptyTitle.ForeColor = Color.FromArgb(66, 84, 102);
            emptyTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            emptyTitle.TextAlign = ContentAlignment.MiddleCenter;

            emptyDescription.Location = new Point(25, 136);
            emptyDescription.Size = new Size(410, 55);
            emptyDescription.Text = emptyDescriptionText;
            emptyDescription.ForeColor = Color.FromArgb(139, 151, 166);
            emptyDescription.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            emptyDescription.TextAlign = ContentAlignment.TopCenter;

            card.Controls.Add(title);
            card.Controls.Add(subtitle);
            card.Controls.Add(emptyTitle);
            card.Controls.Add(emptyDescription);
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private Panel sidebarPanel;
        private TableLayoutPanel sidebarLayout;
        private Panel brandPanel;
        private Panel logoPanel;
        private Label lblLogoMark;
        private Label lblBrandName;
        private Label lblBrandSubtitle;

        private FlowLayoutPanel navigationPanel;
        private Label lblMainSection;
        private Button btnOverview;
        private Button btnPlayers;
        private Button btnTeams;
        private Label lblManagementSection;
        private Button btnSports;
        private Button btnMedical;
        private Button btnContracts;
        private Button btnReports;

        private Panel sidebarFooterPanel;
        private Button btnSettings;
        private Label lblVersion;

        private Panel workspacePanel;
        private TableLayoutPanel workspaceLayout;
        private Panel topBarPanel;
        private TableLayoutPanel topBarLayout;
        private Panel topBarTitlePanel;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblEnvironmentBadge;

        private Panel contentPanel;
        private Panel dashboardPanel;
        private TableLayoutPanel dashboardLayout;
        private Panel dashboardIntroPanel;
        private Label lblDashboardSectionTitle;
        private Label lblDashboardSectionSubtitle;

        private TableLayoutPanel statsLayout;

        private Panel cardPlayers;
        private Label lblPlayersCaption;
        private Label lblPlayersValue;
        private Label lblPlayersHint;

        private Panel cardContracts;
        private Label lblContractsCaption;
        private Label lblContractsValue;
        private Label lblContractsHint;

        private Panel cardAvailability;
        private Label lblAvailabilityCaption;
        private Label lblAvailabilityValue;
        private Label lblAvailabilityHint;

        private Panel cardEvents;
        private Label lblEventsCaption;
        private Label lblEventsValue;
        private Label lblEventsHint;

        private TableLayoutPanel lowerCardsLayout;

        private Panel cardActivity;
        private Label lblActivityTitle;
        private Label lblActivitySubtitle;
        private Label lblActivityEmptyTitle;
        private Label lblActivityEmptyDescription;

        private Panel cardUpcoming;
        private Label lblUpcomingTitle;
        private Label lblUpcomingSubtitle;
        private Label lblUpcomingEmptyTitle;
        private Label lblUpcomingEmptyDescription;

        private Panel placeholderPanel;
        private Label lblPlaceholderTitle;
        private Label lblPlaceholderDescription;
    }
}