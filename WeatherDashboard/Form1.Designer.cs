namespace WeatherDashboard
{
    partial class Form1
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            statusStripBottom = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusSpring = new ToolStripStatusLabel();
            statusUnitLabel = new ToolStripStatusLabel();
            statusDbLabel = new ToolStripStatusLabel();
            panelHeader = new Panel();
            panelUnit = new Panel();
            rbFahrenheit = new RadioButton();
            rbCelsius = new RadioButton();
            btnSearch = new Button();
            txtCitySearch = new TextBox();
            lblSubtitle = new Label();
            lblTitle = new Label();
            progressBarLoading = new ProgressBar();
            panelFeedback = new Panel();
            btnRetryFeedback = new Button();
            btnDismissFeedback = new Button();
            lblFeedback = new Label();
            panelMain = new Panel();
            panelCenter = new Panel();
            panelForecastContainer = new Panel();
            tableForecast = new TableLayoutPanel();
            panelDay1 = new Panel();
            lblDayRain1 = new Label();
            lblDayMinTemp1 = new Label();
            lblDayMaxTemp1 = new Label();
            lblDayCondition1 = new Label();
            lblDaySymbol1 = new Label();
            lblDayDate1 = new Label();
            lblDayTitle1 = new Label();
            panelDay2 = new Panel();
            lblDayRain2 = new Label();
            lblDayMinTemp2 = new Label();
            lblDayMaxTemp2 = new Label();
            lblDayCondition2 = new Label();
            lblDaySymbol2 = new Label();
            lblDayDate2 = new Label();
            lblDayTitle2 = new Label();
            panelDay3 = new Panel();
            lblDayRain3 = new Label();
            lblDayMinTemp3 = new Label();
            lblDayMaxTemp3 = new Label();
            lblDayCondition3 = new Label();
            lblDaySymbol3 = new Label();
            lblDayDate3 = new Label();
            lblDayTitle3 = new Label();
            panelDay4 = new Panel();
            lblDayRain4 = new Label();
            lblDayMinTemp4 = new Label();
            lblDayMaxTemp4 = new Label();
            lblDayCondition4 = new Label();
            lblDaySymbol4 = new Label();
            lblDayDate4 = new Label();
            lblDayTitle4 = new Label();
            panelDay5 = new Panel();
            lblDayRain5 = new Label();
            lblDayMinTemp5 = new Label();
            lblDayMaxTemp5 = new Label();
            lblDayCondition5 = new Label();
            lblDaySymbol5 = new Label();
            lblDayDate5 = new Label();
            lblDayTitle5 = new Label();
            panelDay6 = new Panel();
            lblDayRain6 = new Label();
            lblDayMinTemp6 = new Label();
            lblDayMaxTemp6 = new Label();
            lblDayCondition6 = new Label();
            lblDaySymbol6 = new Label();
            lblDayDate6 = new Label();
            lblDayTitle6 = new Label();
            panelDay7 = new Panel();
            lblDayRain7 = new Label();
            lblDayMinTemp7 = new Label();
            lblDayMaxTemp7 = new Label();
            lblDayCondition7 = new Label();
            lblDaySymbol7 = new Label();
            lblDayDate7 = new Label();
            lblDayTitle7 = new Label();
            lblForecastHeader = new Label();
            panelCurrentWeather = new Panel();
            panelTempShowcase = new Panel();
            panelConditionStack = new Panel();
            lblCondition = new Label();
            lblConditionHeader = new Label();
            lblTemperature = new Label();
            lblWeatherSymbol = new Label();
            panelMetrics = new TableLayoutPanel();
            panelMetricPrecip = new Panel();
            lblPrecipitation = new Label();
            lblMetricTitlePrecip = new Label();
            panelMetricWind = new Panel();
            lblWindSpeed = new Label();
            lblMetricTitleWind = new Label();
            panelMetricHumidity = new Panel();
            lblHumidity = new Label();
            lblMetricTitleHumidity = new Label();
            panelMetricFeelsLike = new Panel();
            lblFeelsLike = new Label();
            lblMetricTitleFeels = new Label();
            lblObservationTime = new Label();
            lblLocation = new Label();
            lblCurrentHeader = new Label();
            panelSidebar = new Panel();
            lstSearchHistory = new ListBox();
            panelSidebarBottom = new Panel();
            btnClearHistory = new Button();
            btnLoadHistory = new Button();
            panelSidebarHeader = new Panel();
            lblHistoryHint = new Label();
            lblHistoryTitle = new Label();
            toolTipHistory = new ToolTip(components);
            statusStripBottom.SuspendLayout();
            panelHeader.SuspendLayout();
            panelUnit.SuspendLayout();
            panelFeedback.SuspendLayout();
            panelMain.SuspendLayout();
            panelCenter.SuspendLayout();
            panelForecastContainer.SuspendLayout();
            tableForecast.SuspendLayout();
            panelDay1.SuspendLayout();
            panelDay2.SuspendLayout();
            panelDay3.SuspendLayout();
            panelDay4.SuspendLayout();
            panelDay5.SuspendLayout();
            panelDay6.SuspendLayout();
            panelDay7.SuspendLayout();
            panelCurrentWeather.SuspendLayout();
            panelTempShowcase.SuspendLayout();
            panelConditionStack.SuspendLayout();
            panelMetrics.SuspendLayout();
            panelMetricPrecip.SuspendLayout();
            panelMetricWind.SuspendLayout();
            panelMetricHumidity.SuspendLayout();
            panelMetricFeelsLike.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelSidebarBottom.SuspendLayout();
            panelSidebarHeader.SuspendLayout();
            SuspendLayout();
            //
            // statusStripBottom
            //
            statusStripBottom.BackColor = Color.FromArgb(15, 23, 42);
            statusStripBottom.ImageScalingSize = new Size(20, 20);
            statusStripBottom.Items.AddRange(new ToolStripItem[] { statusLabel, statusSpring, statusUnitLabel, statusDbLabel });
            statusStripBottom.Location = new Point(0, 694);
            statusStripBottom.Name = "statusStripBottom";
            statusStripBottom.Size = new Size(1114, 26);
            statusStripBottom.TabIndex = 0;
            //
            // statusLabel
            //
            statusLabel.ForeColor = Color.FromArgb(148, 163, 184);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(50, 20);
            statusLabel.Text = "Ready";
            //
            // statusSpring
            //
            statusSpring.Name = "statusSpring";
            statusSpring.Size = new Size(849, 20);
            statusSpring.Spring = true;
            //
            // statusUnitLabel
            //
            statusUnitLabel.ForeColor = Color.FromArgb(148, 163, 184);
            statusUnitLabel.Name = "statusUnitLabel";
            statusUnitLabel.Size = new Size(92, 20);
            statusUnitLabel.Text = "Unit: Celsius (°C)";
            //
            // statusDbLabel
            //
            statusDbLabel.ForeColor = Color.FromArgb(148, 163, 184);
            statusDbLabel.Name = "statusDbLabel";
            statusDbLabel.Size = new Size(108, 20);
            statusDbLabel.Text = "Database: Ready";
            //
            // panelHeader
            //
            panelHeader.BackColor = Color.FromArgb(30, 41, 59);
            panelHeader.Controls.Add(panelUnit);
            panelHeader.Controls.Add(btnSearch);
            panelHeader.Controls.Add(txtCitySearch);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(progressBarLoading);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1114, 75);
            panelHeader.TabIndex = 1;
            //
            // panelUnit
            //
            panelUnit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelUnit.Controls.Add(rbFahrenheit);
            panelUnit.Controls.Add(rbCelsius);
            panelUnit.Location = new Point(995, 18);
            panelUnit.Name = "panelUnit";
            panelUnit.Size = new Size(107, 36);
            panelUnit.TabIndex = 5;
            //
            // rbFahrenheit
            //
            rbFahrenheit.AutoSize = true;
            rbFahrenheit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rbFahrenheit.ForeColor = Color.FromArgb(248, 250, 252);
            rbFahrenheit.Location = new Point(57, 7);
            rbFahrenheit.Name = "rbFahrenheit";
            rbFahrenheit.Size = new Size(45, 24);
            rbFahrenheit.TabIndex = 1;
            rbFahrenheit.Text = "°F";
            rbFahrenheit.UseVisualStyleBackColor = true;
            rbFahrenheit.CheckedChanged += rbFahrenheit_CheckedChanged;
            //
            // rbCelsius
            //
            rbCelsius.AutoSize = true;
            rbCelsius.Checked = true;
            rbCelsius.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            rbCelsius.ForeColor = Color.FromArgb(56, 189, 248);
            rbCelsius.Location = new Point(6, 7);
            rbCelsius.Name = "rbCelsius";
            rbCelsius.Size = new Size(47, 24);
            rbCelsius.TabIndex = 0;
            rbCelsius.TabStop = true;
            rbCelsius.Text = "°C";
            rbCelsius.UseVisualStyleBackColor = true;
            rbCelsius.CheckedChanged += rbCelsius_CheckedChanged;
            //
            // btnSearch
            //
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.BackColor = Color.FromArgb(14, 116, 144);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(888, 19);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(95, 34);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            //
            // txtCitySearch
            //
            txtCitySearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCitySearch.BackColor = Color.FromArgb(15, 23, 42);
            txtCitySearch.BorderStyle = BorderStyle.FixedSingle;
            txtCitySearch.Font = new Font("Segoe UI", 11F);
            txtCitySearch.ForeColor = Color.White;
            txtCitySearch.Location = new Point(610, 20);
            txtCitySearch.Name = "txtCitySearch";
            txtCitySearch.PlaceholderText = "Enter city name (e.g. London, Tokyo)...";
            txtCitySearch.Size = new Size(268, 32);
            txtCitySearch.TabIndex = 3;
            txtCitySearch.KeyDown += txtCitySearch_KeyDown;
            //
            // lblSubtitle
            //
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.5F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(22, 45);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(267, 19);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Real-time weather observation & 7-day forecast";
            //
            // lblTitle
            //
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblTitle.Location = new Point(19, 7);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(281, 40);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Weather Dashboard";
            //
            // progressBarLoading
            //
            progressBarLoading.Dock = DockStyle.Bottom;
            progressBarLoading.Location = new Point(0, 70);
            progressBarLoading.MarqueeAnimationSpeed = 30;
            progressBarLoading.Name = "progressBarLoading";
            progressBarLoading.Size = new Size(1114, 5);
            progressBarLoading.Style = ProgressBarStyle.Marquee;
            progressBarLoading.TabIndex = 0;
            progressBarLoading.Visible = false;
            //
            // panelFeedback
            //
            panelFeedback.BackColor = Color.FromArgb(153, 27, 27);
            panelFeedback.Controls.Add(btnRetryFeedback);
            panelFeedback.Controls.Add(btnDismissFeedback);
            panelFeedback.Controls.Add(lblFeedback);
            panelFeedback.Dock = DockStyle.Top;
            panelFeedback.Location = new Point(0, 75);
            panelFeedback.Name = "panelFeedback";
            panelFeedback.Size = new Size(1114, 36);
            panelFeedback.TabIndex = 2;
            panelFeedback.Visible = false;
            //
            // btnRetryFeedback
            //
            btnRetryFeedback.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRetryFeedback.BackColor = Color.FromArgb(30, 41, 59);
            btnRetryFeedback.FlatAppearance.BorderSize = 0;
            btnRetryFeedback.FlatStyle = FlatStyle.Flat;
            btnRetryFeedback.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRetryFeedback.ForeColor = Color.White;
            btnRetryFeedback.Location = new Point(985, 4);
            btnRetryFeedback.Name = "btnRetryFeedback";
            btnRetryFeedback.Size = new Size(82, 28);
            btnRetryFeedback.TabIndex = 2;
            btnRetryFeedback.Text = "↻ Retry";
            btnRetryFeedback.UseVisualStyleBackColor = false;
            btnRetryFeedback.Visible = false;
            btnRetryFeedback.Click += btnRetryFeedback_Click;
            //
            // btnDismissFeedback
            //
            btnDismissFeedback.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDismissFeedback.FlatAppearance.BorderSize = 0;
            btnDismissFeedback.FlatStyle = FlatStyle.Flat;
            btnDismissFeedback.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDismissFeedback.ForeColor = Color.White;
            btnDismissFeedback.Location = new Point(1074, 3);
            btnDismissFeedback.Name = "btnDismissFeedback";
            btnDismissFeedback.Size = new Size(30, 28);
            btnDismissFeedback.TabIndex = 1;
            btnDismissFeedback.Text = "✕";
            btnDismissFeedback.UseVisualStyleBackColor = true;
            btnDismissFeedback.Click += btnDismissFeedback_Click;
            //
            // lblFeedback
            //
            lblFeedback.AutoSize = true;
            lblFeedback.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFeedback.ForeColor = Color.FromArgb(254, 226, 226);
            lblFeedback.Location = new Point(20, 8);
            lblFeedback.Name = "lblFeedback";
            lblFeedback.Size = new Size(157, 20);
            lblFeedback.TabIndex = 0;
            lblFeedback.Text = "Notification message";
            //
            // panelMain
            //
            panelMain.Controls.Add(panelCenter);
            panelMain.Controls.Add(panelSidebar);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 111);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(12);
            panelMain.Size = new Size(1114, 583);
            panelMain.TabIndex = 3;
            //
            // panelCenter
            //
            panelCenter.Controls.Add(panelForecastContainer);
            panelCenter.Controls.Add(panelCurrentWeather);
            panelCenter.Dock = DockStyle.Fill;
            panelCenter.Location = new Point(12, 12);
            panelCenter.Name = "panelCenter";
            panelCenter.Padding = new Padding(0, 0, 12, 0);
            panelCenter.Size = new Size(790, 559);
            panelCenter.TabIndex = 1;
            //
            // panelForecastContainer
            //
            panelForecastContainer.BackColor = Color.FromArgb(30, 41, 59);
            panelForecastContainer.Controls.Add(tableForecast);
            panelForecastContainer.Controls.Add(lblForecastHeader);
            panelForecastContainer.Dock = DockStyle.Fill;
            panelForecastContainer.Location = new Point(0, 260);
            panelForecastContainer.Name = "panelForecastContainer";
            panelForecastContainer.Padding = new Padding(14);
            panelForecastContainer.Size = new Size(778, 299);
            panelForecastContainer.TabIndex = 1;
            //
            // tableForecast
            //
            tableForecast.ColumnCount = 7;
            tableForecast.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            tableForecast.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            tableForecast.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            tableForecast.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            tableForecast.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            tableForecast.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            tableForecast.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14.28571F));
            tableForecast.Controls.Add(panelDay1, 0, 0);
            tableForecast.Controls.Add(panelDay2, 1, 0);
            tableForecast.Controls.Add(panelDay3, 2, 0);
            tableForecast.Controls.Add(panelDay4, 3, 0);
            tableForecast.Controls.Add(panelDay5, 4, 0);
            tableForecast.Controls.Add(panelDay6, 5, 0);
            tableForecast.Controls.Add(panelDay7, 6, 0);
            tableForecast.Dock = DockStyle.Fill;
            tableForecast.Location = new Point(14, 46);
            tableForecast.Name = "tableForecast";
            tableForecast.RowCount = 1;
            tableForecast.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableForecast.Size = new Size(750, 239);
            tableForecast.TabIndex = 1;
            //
            // panelDay1
            //
            panelDay1.BackColor = Color.FromArgb(15, 23, 42);
            panelDay1.Controls.Add(lblDayRain1);
            panelDay1.Controls.Add(lblDayMinTemp1);
            panelDay1.Controls.Add(lblDayMaxTemp1);
            panelDay1.Controls.Add(lblDayCondition1);
            panelDay1.Controls.Add(lblDaySymbol1);
            panelDay1.Controls.Add(lblDayDate1);
            panelDay1.Controls.Add(lblDayTitle1);
            panelDay1.Dock = DockStyle.Fill;
            panelDay1.Location = new Point(3, 3);
            panelDay1.Margin = new Padding(3, 3, 3, 3);
            panelDay1.Name = "panelDay1";
            panelDay1.Padding = new Padding(6);
            panelDay1.Size = new Size(101, 233);
            panelDay1.TabIndex = 0;
            //
            // lblDayRain1
            //
            lblDayRain1.Dock = DockStyle.Top;
            lblDayRain1.Font = new Font("Segoe UI", 7.8F);
            lblDayRain1.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayRain1.Location = new Point(6, 172);
            lblDayRain1.Name = "lblDayRain1";
            lblDayRain1.Size = new Size(89, 22);
            lblDayRain1.TabIndex = 6;
            lblDayRain1.Text = "Rain: --";
            lblDayRain1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMinTemp1
            //
            lblDayMinTemp1.Dock = DockStyle.Top;
            lblDayMinTemp1.Font = new Font("Segoe UI", 8.2F);
            lblDayMinTemp1.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayMinTemp1.Location = new Point(6, 150);
            lblDayMinTemp1.Name = "lblDayMinTemp1";
            lblDayMinTemp1.Size = new Size(89, 22);
            lblDayMinTemp1.TabIndex = 5;
            lblDayMinTemp1.Text = "Min: --°";
            lblDayMinTemp1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMaxTemp1
            //
            lblDayMaxTemp1.Dock = DockStyle.Top;
            lblDayMaxTemp1.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDayMaxTemp1.ForeColor = Color.FromArgb(56, 189, 248);
            lblDayMaxTemp1.Location = new Point(6, 124);
            lblDayMaxTemp1.Name = "lblDayMaxTemp1";
            lblDayMaxTemp1.Size = new Size(89, 26);
            lblDayMaxTemp1.TabIndex = 4;
            lblDayMaxTemp1.Text = "--°";
            lblDayMaxTemp1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayCondition1
            //
            lblDayCondition1.AutoEllipsis = true;
            lblDayCondition1.Dock = DockStyle.Top;
            lblDayCondition1.Font = new Font("Segoe UI", 7.8F);
            lblDayCondition1.ForeColor = Color.FromArgb(203, 213, 225);
            lblDayCondition1.Location = new Point(6, 82);
            lblDayCondition1.Name = "lblDayCondition1";
            lblDayCondition1.Size = new Size(89, 42);
            lblDayCondition1.TabIndex = 3;
            lblDayCondition1.Text = "--";
            lblDayCondition1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDaySymbol1
            //
            lblDaySymbol1.Dock = DockStyle.Top;
            lblDaySymbol1.Font = new Font("Segoe UI", 16F);
            lblDaySymbol1.ForeColor = Color.FromArgb(56, 189, 248);
            lblDaySymbol1.Location = new Point(6, 44);
            lblDaySymbol1.Name = "lblDaySymbol1";
            lblDaySymbol1.Size = new Size(89, 38);
            lblDaySymbol1.TabIndex = 2;
            lblDaySymbol1.Text = "☀️";
            lblDaySymbol1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayDate1
            //
            lblDayDate1.Dock = DockStyle.Top;
            lblDayDate1.Font = new Font("Segoe UI", 8F);
            lblDayDate1.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayDate1.Location = new Point(6, 26);
            lblDayDate1.Name = "lblDayDate1";
            lblDayDate1.Size = new Size(89, 18);
            lblDayDate1.TabIndex = 1;
            lblDayDate1.Text = "--/--";
            lblDayDate1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayTitle1
            //
            lblDayTitle1.Dock = DockStyle.Top;
            lblDayTitle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDayTitle1.ForeColor = Color.FromArgb(248, 250, 252);
            lblDayTitle1.Location = new Point(6, 6);
            lblDayTitle1.Name = "lblDayTitle1";
            lblDayTitle1.Size = new Size(89, 20);
            lblDayTitle1.TabIndex = 0;
            lblDayTitle1.Text = "Day 1";
            lblDayTitle1.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelDay2
            //
            panelDay2.BackColor = Color.FromArgb(15, 23, 42);
            panelDay2.Controls.Add(lblDayRain2);
            panelDay2.Controls.Add(lblDayMinTemp2);
            panelDay2.Controls.Add(lblDayMaxTemp2);
            panelDay2.Controls.Add(lblDayCondition2);
            panelDay2.Controls.Add(lblDaySymbol2);
            panelDay2.Controls.Add(lblDayDate2);
            panelDay2.Controls.Add(lblDayTitle2);
            panelDay2.Dock = DockStyle.Fill;
            panelDay2.Location = new Point(110, 3);
            panelDay2.Margin = new Padding(3, 3, 3, 3);
            panelDay2.Name = "panelDay2";
            panelDay2.Padding = new Padding(6);
            panelDay2.Size = new Size(101, 233);
            panelDay2.TabIndex = 1;
            //
            // lblDayRain2
            //
            lblDayRain2.Dock = DockStyle.Top;
            lblDayRain2.Font = new Font("Segoe UI", 7.8F);
            lblDayRain2.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayRain2.Location = new Point(6, 172);
            lblDayRain2.Name = "lblDayRain2";
            lblDayRain2.Size = new Size(89, 22);
            lblDayRain2.TabIndex = 6;
            lblDayRain2.Text = "Rain: --";
            lblDayRain2.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMinTemp2
            //
            lblDayMinTemp2.Dock = DockStyle.Top;
            lblDayMinTemp2.Font = new Font("Segoe UI", 8.2F);
            lblDayMinTemp2.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayMinTemp2.Location = new Point(6, 150);
            lblDayMinTemp2.Name = "lblDayMinTemp2";
            lblDayMinTemp2.Size = new Size(89, 22);
            lblDayMinTemp2.TabIndex = 5;
            lblDayMinTemp2.Text = "Min: --°";
            lblDayMinTemp2.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMaxTemp2
            //
            lblDayMaxTemp2.Dock = DockStyle.Top;
            lblDayMaxTemp2.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDayMaxTemp2.ForeColor = Color.FromArgb(56, 189, 248);
            lblDayMaxTemp2.Location = new Point(6, 124);
            lblDayMaxTemp2.Name = "lblDayMaxTemp2";
            lblDayMaxTemp2.Size = new Size(89, 26);
            lblDayMaxTemp2.TabIndex = 4;
            lblDayMaxTemp2.Text = "--°";
            lblDayMaxTemp2.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayCondition2
            //
            lblDayCondition2.AutoEllipsis = true;
            lblDayCondition2.Dock = DockStyle.Top;
            lblDayCondition2.Font = new Font("Segoe UI", 7.8F);
            lblDayCondition2.ForeColor = Color.FromArgb(203, 213, 225);
            lblDayCondition2.Location = new Point(6, 82);
            lblDayCondition2.Name = "lblDayCondition2";
            lblDayCondition2.Size = new Size(89, 42);
            lblDayCondition2.TabIndex = 3;
            lblDayCondition2.Text = "--";
            lblDayCondition2.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDaySymbol2
            //
            lblDaySymbol2.Dock = DockStyle.Top;
            lblDaySymbol2.Font = new Font("Segoe UI", 16F);
            lblDaySymbol2.ForeColor = Color.FromArgb(56, 189, 248);
            lblDaySymbol2.Location = new Point(6, 44);
            lblDaySymbol2.Name = "lblDaySymbol2";
            lblDaySymbol2.Size = new Size(89, 38);
            lblDaySymbol2.TabIndex = 2;
            lblDaySymbol2.Text = "☀️";
            lblDaySymbol2.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayDate2
            //
            lblDayDate2.Dock = DockStyle.Top;
            lblDayDate2.Font = new Font("Segoe UI", 8F);
            lblDayDate2.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayDate2.Location = new Point(6, 26);
            lblDayDate2.Name = "lblDayDate2";
            lblDayDate2.Size = new Size(89, 18);
            lblDayDate2.TabIndex = 1;
            lblDayDate2.Text = "--/--";
            lblDayDate2.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayTitle2
            //
            lblDayTitle2.Dock = DockStyle.Top;
            lblDayTitle2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDayTitle2.ForeColor = Color.FromArgb(248, 250, 252);
            lblDayTitle2.Location = new Point(6, 6);
            lblDayTitle2.Name = "lblDayTitle2";
            lblDayTitle2.Size = new Size(89, 20);
            lblDayTitle2.TabIndex = 0;
            lblDayTitle2.Text = "Day 2";
            lblDayTitle2.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelDay3
            //
            panelDay3.BackColor = Color.FromArgb(15, 23, 42);
            panelDay3.Controls.Add(lblDayRain3);
            panelDay3.Controls.Add(lblDayMinTemp3);
            panelDay3.Controls.Add(lblDayMaxTemp3);
            panelDay3.Controls.Add(lblDayCondition3);
            panelDay3.Controls.Add(lblDaySymbol3);
            panelDay3.Controls.Add(lblDayDate3);
            panelDay3.Controls.Add(lblDayTitle3);
            panelDay3.Dock = DockStyle.Fill;
            panelDay3.Location = new Point(217, 3);
            panelDay3.Margin = new Padding(3, 3, 3, 3);
            panelDay3.Name = "panelDay3";
            panelDay3.Padding = new Padding(6);
            panelDay3.Size = new Size(101, 233);
            panelDay3.TabIndex = 2;
            //
            // lblDayRain3
            //
            lblDayRain3.Dock = DockStyle.Top;
            lblDayRain3.Font = new Font("Segoe UI", 7.8F);
            lblDayRain3.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayRain3.Location = new Point(6, 172);
            lblDayRain3.Name = "lblDayRain3";
            lblDayRain3.Size = new Size(89, 22);
            lblDayRain3.TabIndex = 6;
            lblDayRain3.Text = "Rain: --";
            lblDayRain3.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMinTemp3
            //
            lblDayMinTemp3.Dock = DockStyle.Top;
            lblDayMinTemp3.Font = new Font("Segoe UI", 8.2F);
            lblDayMinTemp3.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayMinTemp3.Location = new Point(6, 150);
            lblDayMinTemp3.Name = "lblDayMinTemp3";
            lblDayMinTemp3.Size = new Size(89, 22);
            lblDayMinTemp3.TabIndex = 5;
            lblDayMinTemp3.Text = "Min: --°";
            lblDayMinTemp3.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMaxTemp3
            //
            lblDayMaxTemp3.Dock = DockStyle.Top;
            lblDayMaxTemp3.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDayMaxTemp3.ForeColor = Color.FromArgb(56, 189, 248);
            lblDayMaxTemp3.Location = new Point(6, 124);
            lblDayMaxTemp3.Name = "lblDayMaxTemp3";
            lblDayMaxTemp3.Size = new Size(89, 26);
            lblDayMaxTemp3.TabIndex = 4;
            lblDayMaxTemp3.Text = "--°";
            lblDayMaxTemp3.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayCondition3
            //
            lblDayCondition3.AutoEllipsis = true;
            lblDayCondition3.Dock = DockStyle.Top;
            lblDayCondition3.Font = new Font("Segoe UI", 7.8F);
            lblDayCondition3.ForeColor = Color.FromArgb(203, 213, 225);
            lblDayCondition3.Location = new Point(6, 82);
            lblDayCondition3.Name = "lblDayCondition3";
            lblDayCondition3.Size = new Size(89, 42);
            lblDayCondition3.TabIndex = 3;
            lblDayCondition3.Text = "--";
            lblDayCondition3.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDaySymbol3
            //
            lblDaySymbol3.Dock = DockStyle.Top;
            lblDaySymbol3.Font = new Font("Segoe UI", 16F);
            lblDaySymbol3.ForeColor = Color.FromArgb(56, 189, 248);
            lblDaySymbol3.Location = new Point(6, 44);
            lblDaySymbol3.Name = "lblDaySymbol3";
            lblDaySymbol3.Size = new Size(89, 38);
            lblDaySymbol3.TabIndex = 2;
            lblDaySymbol3.Text = "☀️";
            lblDaySymbol3.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayDate3
            //
            lblDayDate3.Dock = DockStyle.Top;
            lblDayDate3.Font = new Font("Segoe UI", 8F);
            lblDayDate3.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayDate3.Location = new Point(6, 26);
            lblDayDate3.Name = "lblDayDate3";
            lblDayDate3.Size = new Size(89, 18);
            lblDayDate3.TabIndex = 1;
            lblDayDate3.Text = "--/--";
            lblDayDate3.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayTitle3
            //
            lblDayTitle3.Dock = DockStyle.Top;
            lblDayTitle3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDayTitle3.ForeColor = Color.FromArgb(248, 250, 252);
            lblDayTitle3.Location = new Point(6, 6);
            lblDayTitle3.Name = "lblDayTitle3";
            lblDayTitle3.Size = new Size(89, 20);
            lblDayTitle3.TabIndex = 0;
            lblDayTitle3.Text = "Day 3";
            lblDayTitle3.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelDay4
            //
            panelDay4.BackColor = Color.FromArgb(15, 23, 42);
            panelDay4.Controls.Add(lblDayRain4);
            panelDay4.Controls.Add(lblDayMinTemp4);
            panelDay4.Controls.Add(lblDayMaxTemp4);
            panelDay4.Controls.Add(lblDayCondition4);
            panelDay4.Controls.Add(lblDaySymbol4);
            panelDay4.Controls.Add(lblDayDate4);
            panelDay4.Controls.Add(lblDayTitle4);
            panelDay4.Dock = DockStyle.Fill;
            panelDay4.Location = new Point(324, 3);
            panelDay4.Margin = new Padding(3, 3, 3, 3);
            panelDay4.Name = "panelDay4";
            panelDay4.Padding = new Padding(6);
            panelDay4.Size = new Size(101, 233);
            panelDay4.TabIndex = 3;
            //
            // lblDayRain4
            //
            lblDayRain4.Dock = DockStyle.Top;
            lblDayRain4.Font = new Font("Segoe UI", 7.8F);
            lblDayRain4.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayRain4.Location = new Point(6, 172);
            lblDayRain4.Name = "lblDayRain4";
            lblDayRain4.Size = new Size(89, 22);
            lblDayRain4.TabIndex = 6;
            lblDayRain4.Text = "Rain: --";
            lblDayRain4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMinTemp4
            //
            lblDayMinTemp4.Dock = DockStyle.Top;
            lblDayMinTemp4.Font = new Font("Segoe UI", 8.2F);
            lblDayMinTemp4.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayMinTemp4.Location = new Point(6, 150);
            lblDayMinTemp4.Name = "lblDayMinTemp4";
            lblDayMinTemp4.Size = new Size(89, 22);
            lblDayMinTemp4.TabIndex = 5;
            lblDayMinTemp4.Text = "Min: --°";
            lblDayMinTemp4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMaxTemp4
            //
            lblDayMaxTemp4.Dock = DockStyle.Top;
            lblDayMaxTemp4.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDayMaxTemp4.ForeColor = Color.FromArgb(56, 189, 248);
            lblDayMaxTemp4.Location = new Point(6, 124);
            lblDayMaxTemp4.Name = "lblDayMaxTemp4";
            lblDayMaxTemp4.Size = new Size(89, 26);
            lblDayMaxTemp4.TabIndex = 4;
            lblDayMaxTemp4.Text = "--°";
            lblDayMaxTemp4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayCondition4
            //
            lblDayCondition4.AutoEllipsis = true;
            lblDayCondition4.Dock = DockStyle.Top;
            lblDayCondition4.Font = new Font("Segoe UI", 7.8F);
            lblDayCondition4.ForeColor = Color.FromArgb(203, 213, 225);
            lblDayCondition4.Location = new Point(6, 82);
            lblDayCondition4.Name = "lblDayCondition4";
            lblDayCondition4.Size = new Size(89, 42);
            lblDayCondition4.TabIndex = 3;
            lblDayCondition4.Text = "--";
            lblDayCondition4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDaySymbol4
            //
            lblDaySymbol4.Dock = DockStyle.Top;
            lblDaySymbol4.Font = new Font("Segoe UI", 16F);
            lblDaySymbol4.ForeColor = Color.FromArgb(56, 189, 248);
            lblDaySymbol4.Location = new Point(6, 44);
            lblDaySymbol4.Name = "lblDaySymbol4";
            lblDaySymbol4.Size = new Size(89, 38);
            lblDaySymbol4.TabIndex = 2;
            lblDaySymbol4.Text = "☀️";
            lblDaySymbol4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayDate4
            //
            lblDayDate4.Dock = DockStyle.Top;
            lblDayDate4.Font = new Font("Segoe UI", 8F);
            lblDayDate4.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayDate4.Location = new Point(6, 26);
            lblDayDate4.Name = "lblDayDate4";
            lblDayDate4.Size = new Size(89, 18);
            lblDayDate4.TabIndex = 1;
            lblDayDate4.Text = "--/--";
            lblDayDate4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayTitle4
            //
            lblDayTitle4.Dock = DockStyle.Top;
            lblDayTitle4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDayTitle4.ForeColor = Color.FromArgb(248, 250, 252);
            lblDayTitle4.Location = new Point(6, 6);
            lblDayTitle4.Name = "lblDayTitle4";
            lblDayTitle4.Size = new Size(89, 20);
            lblDayTitle4.TabIndex = 0;
            lblDayTitle4.Text = "Day 4";
            lblDayTitle4.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelDay5
            //
            panelDay5.BackColor = Color.FromArgb(15, 23, 42);
            panelDay5.Controls.Add(lblDayRain5);
            panelDay5.Controls.Add(lblDayMinTemp5);
            panelDay5.Controls.Add(lblDayMaxTemp5);
            panelDay5.Controls.Add(lblDayCondition5);
            panelDay5.Controls.Add(lblDaySymbol5);
            panelDay5.Controls.Add(lblDayDate5);
            panelDay5.Controls.Add(lblDayTitle5);
            panelDay5.Dock = DockStyle.Fill;
            panelDay5.Location = new Point(431, 3);
            panelDay5.Margin = new Padding(3, 3, 3, 3);
            panelDay5.Name = "panelDay5";
            panelDay5.Padding = new Padding(6);
            panelDay5.Size = new Size(101, 233);
            panelDay5.TabIndex = 4;
            //
            // lblDayRain5
            //
            lblDayRain5.Dock = DockStyle.Top;
            lblDayRain5.Font = new Font("Segoe UI", 7.8F);
            lblDayRain5.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayRain5.Location = new Point(6, 172);
            lblDayRain5.Name = "lblDayRain5";
            lblDayRain5.Size = new Size(89, 22);
            lblDayRain5.TabIndex = 6;
            lblDayRain5.Text = "Rain: --";
            lblDayRain5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMinTemp5
            //
            lblDayMinTemp5.Dock = DockStyle.Top;
            lblDayMinTemp5.Font = new Font("Segoe UI", 8.2F);
            lblDayMinTemp5.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayMinTemp5.Location = new Point(6, 150);
            lblDayMinTemp5.Name = "lblDayMinTemp5";
            lblDayMinTemp5.Size = new Size(89, 22);
            lblDayMinTemp5.TabIndex = 5;
            lblDayMinTemp5.Text = "Min: --°";
            lblDayMinTemp5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMaxTemp5
            //
            lblDayMaxTemp5.Dock = DockStyle.Top;
            lblDayMaxTemp5.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDayMaxTemp5.ForeColor = Color.FromArgb(56, 189, 248);
            lblDayMaxTemp5.Location = new Point(6, 124);
            lblDayMaxTemp5.Name = "lblDayMaxTemp5";
            lblDayMaxTemp5.Size = new Size(89, 26);
            lblDayMaxTemp5.TabIndex = 4;
            lblDayMaxTemp5.Text = "--°";
            lblDayMaxTemp5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayCondition5
            //
            lblDayCondition5.AutoEllipsis = true;
            lblDayCondition5.Dock = DockStyle.Top;
            lblDayCondition5.Font = new Font("Segoe UI", 7.8F);
            lblDayCondition5.ForeColor = Color.FromArgb(203, 213, 225);
            lblDayCondition5.Location = new Point(6, 82);
            lblDayCondition5.Name = "lblDayCondition5";
            lblDayCondition5.Size = new Size(89, 42);
            lblDayCondition5.TabIndex = 3;
            lblDayCondition5.Text = "--";
            lblDayCondition5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDaySymbol5
            //
            lblDaySymbol5.Dock = DockStyle.Top;
            lblDaySymbol5.Font = new Font("Segoe UI", 16F);
            lblDaySymbol5.ForeColor = Color.FromArgb(56, 189, 248);
            lblDaySymbol5.Location = new Point(6, 44);
            lblDaySymbol5.Name = "lblDaySymbol5";
            lblDaySymbol5.Size = new Size(89, 38);
            lblDaySymbol5.TabIndex = 2;
            lblDaySymbol5.Text = "☀️";
            lblDaySymbol5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayDate5
            //
            lblDayDate5.Dock = DockStyle.Top;
            lblDayDate5.Font = new Font("Segoe UI", 8F);
            lblDayDate5.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayDate5.Location = new Point(6, 26);
            lblDayDate5.Name = "lblDayDate5";
            lblDayDate5.Size = new Size(89, 18);
            lblDayDate5.TabIndex = 1;
            lblDayDate5.Text = "--/--";
            lblDayDate5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayTitle5
            //
            lblDayTitle5.Dock = DockStyle.Top;
            lblDayTitle5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDayTitle5.ForeColor = Color.FromArgb(248, 250, 252);
            lblDayTitle5.Location = new Point(6, 6);
            lblDayTitle5.Name = "lblDayTitle5";
            lblDayTitle5.Size = new Size(89, 20);
            lblDayTitle5.TabIndex = 0;
            lblDayTitle5.Text = "Day 5";
            lblDayTitle5.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelDay6
            //
            panelDay6.BackColor = Color.FromArgb(15, 23, 42);
            panelDay6.Controls.Add(lblDayRain6);
            panelDay6.Controls.Add(lblDayMinTemp6);
            panelDay6.Controls.Add(lblDayMaxTemp6);
            panelDay6.Controls.Add(lblDayCondition6);
            panelDay6.Controls.Add(lblDaySymbol6);
            panelDay6.Controls.Add(lblDayDate6);
            panelDay6.Controls.Add(lblDayTitle6);
            panelDay6.Dock = DockStyle.Fill;
            panelDay6.Location = new Point(538, 3);
            panelDay6.Margin = new Padding(3, 3, 3, 3);
            panelDay6.Name = "panelDay6";
            panelDay6.Padding = new Padding(6);
            panelDay6.Size = new Size(101, 233);
            panelDay6.TabIndex = 5;
            //
            // lblDayRain6
            //
            lblDayRain6.Dock = DockStyle.Top;
            lblDayRain6.Font = new Font("Segoe UI", 7.8F);
            lblDayRain6.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayRain6.Location = new Point(6, 172);
            lblDayRain6.Name = "lblDayRain6";
            lblDayRain6.Size = new Size(89, 22);
            lblDayRain6.TabIndex = 6;
            lblDayRain6.Text = "Rain: --";
            lblDayRain6.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMinTemp6
            //
            lblDayMinTemp6.Dock = DockStyle.Top;
            lblDayMinTemp6.Font = new Font("Segoe UI", 8.2F);
            lblDayMinTemp6.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayMinTemp6.Location = new Point(6, 150);
            lblDayMinTemp6.Name = "lblDayMinTemp6";
            lblDayMinTemp6.Size = new Size(89, 22);
            lblDayMinTemp6.TabIndex = 5;
            lblDayMinTemp6.Text = "Min: --°";
            lblDayMinTemp6.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMaxTemp6
            //
            lblDayMaxTemp6.Dock = DockStyle.Top;
            lblDayMaxTemp6.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDayMaxTemp6.ForeColor = Color.FromArgb(56, 189, 248);
            lblDayMaxTemp6.Location = new Point(6, 124);
            lblDayMaxTemp6.Name = "lblDayMaxTemp6";
            lblDayMaxTemp6.Size = new Size(89, 26);
            lblDayMaxTemp6.TabIndex = 4;
            lblDayMaxTemp6.Text = "--°";
            lblDayMaxTemp6.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayCondition6
            //
            lblDayCondition6.AutoEllipsis = true;
            lblDayCondition6.Dock = DockStyle.Top;
            lblDayCondition6.Font = new Font("Segoe UI", 7.8F);
            lblDayCondition6.ForeColor = Color.FromArgb(203, 213, 225);
            lblDayCondition6.Location = new Point(6, 82);
            lblDayCondition6.Name = "lblDayCondition6";
            lblDayCondition6.Size = new Size(89, 42);
            lblDayCondition6.TabIndex = 3;
            lblDayCondition6.Text = "--";
            lblDayCondition6.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDaySymbol6
            //
            lblDaySymbol6.Dock = DockStyle.Top;
            lblDaySymbol6.Font = new Font("Segoe UI", 16F);
            lblDaySymbol6.ForeColor = Color.FromArgb(56, 189, 248);
            lblDaySymbol6.Location = new Point(6, 44);
            lblDaySymbol6.Name = "lblDaySymbol6";
            lblDaySymbol6.Size = new Size(89, 38);
            lblDaySymbol6.TabIndex = 2;
            lblDaySymbol6.Text = "☀️";
            lblDaySymbol6.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayDate6
            //
            lblDayDate6.Dock = DockStyle.Top;
            lblDayDate6.Font = new Font("Segoe UI", 8F);
            lblDayDate6.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayDate6.Location = new Point(6, 26);
            lblDayDate6.Name = "lblDayDate6";
            lblDayDate6.Size = new Size(89, 18);
            lblDayDate6.TabIndex = 1;
            lblDayDate6.Text = "--/--";
            lblDayDate6.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayTitle6
            //
            lblDayTitle6.Dock = DockStyle.Top;
            lblDayTitle6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDayTitle6.ForeColor = Color.FromArgb(248, 250, 252);
            lblDayTitle6.Location = new Point(6, 6);
            lblDayTitle6.Name = "lblDayTitle6";
            lblDayTitle6.Size = new Size(89, 20);
            lblDayTitle6.TabIndex = 0;
            lblDayTitle6.Text = "Day 6";
            lblDayTitle6.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelDay7
            //
            panelDay7.BackColor = Color.FromArgb(15, 23, 42);
            panelDay7.Controls.Add(lblDayRain7);
            panelDay7.Controls.Add(lblDayMinTemp7);
            panelDay7.Controls.Add(lblDayMaxTemp7);
            panelDay7.Controls.Add(lblDayCondition7);
            panelDay7.Controls.Add(lblDaySymbol7);
            panelDay7.Controls.Add(lblDayDate7);
            panelDay7.Controls.Add(lblDayTitle7);
            panelDay7.Dock = DockStyle.Fill;
            panelDay7.Location = new Point(645, 3);
            panelDay7.Margin = new Padding(3, 3, 3, 3);
            panelDay7.Name = "panelDay7";
            panelDay7.Padding = new Padding(6);
            panelDay7.Size = new Size(102, 233);
            panelDay7.TabIndex = 6;
            //
            // lblDayRain7
            //
            lblDayRain7.Dock = DockStyle.Top;
            lblDayRain7.Font = new Font("Segoe UI", 7.8F);
            lblDayRain7.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayRain7.Location = new Point(6, 172);
            lblDayRain7.Name = "lblDayRain7";
            lblDayRain7.Size = new Size(90, 22);
            lblDayRain7.TabIndex = 6;
            lblDayRain7.Text = "Rain: --";
            lblDayRain7.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMinTemp7
            //
            lblDayMinTemp7.Dock = DockStyle.Top;
            lblDayMinTemp7.Font = new Font("Segoe UI", 8.2F);
            lblDayMinTemp7.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayMinTemp7.Location = new Point(6, 150);
            lblDayMinTemp7.Name = "lblDayMinTemp7";
            lblDayMinTemp7.Size = new Size(90, 22);
            lblDayMinTemp7.TabIndex = 5;
            lblDayMinTemp7.Text = "Min: --°";
            lblDayMinTemp7.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayMaxTemp7
            //
            lblDayMaxTemp7.Dock = DockStyle.Top;
            lblDayMaxTemp7.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDayMaxTemp7.ForeColor = Color.FromArgb(56, 189, 248);
            lblDayMaxTemp7.Location = new Point(6, 124);
            lblDayMaxTemp7.Name = "lblDayMaxTemp7";
            lblDayMaxTemp7.Size = new Size(90, 26);
            lblDayMaxTemp7.TabIndex = 4;
            lblDayMaxTemp7.Text = "--°";
            lblDayMaxTemp7.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayCondition7
            //
            lblDayCondition7.AutoEllipsis = true;
            lblDayCondition7.Dock = DockStyle.Top;
            lblDayCondition7.Font = new Font("Segoe UI", 7.8F);
            lblDayCondition7.ForeColor = Color.FromArgb(203, 213, 225);
            lblDayCondition7.Location = new Point(6, 82);
            lblDayCondition7.Name = "lblDayCondition7";
            lblDayCondition7.Size = new Size(90, 42);
            lblDayCondition7.TabIndex = 3;
            lblDayCondition7.Text = "--";
            lblDayCondition7.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDaySymbol7
            //
            lblDaySymbol7.Dock = DockStyle.Top;
            lblDaySymbol7.Font = new Font("Segoe UI", 16F);
            lblDaySymbol7.ForeColor = Color.FromArgb(56, 189, 248);
            lblDaySymbol7.Location = new Point(6, 44);
            lblDaySymbol7.Name = "lblDaySymbol7";
            lblDaySymbol7.Size = new Size(90, 38);
            lblDaySymbol7.TabIndex = 2;
            lblDaySymbol7.Text = "☀️";
            lblDaySymbol7.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayDate7
            //
            lblDayDate7.Dock = DockStyle.Top;
            lblDayDate7.Font = new Font("Segoe UI", 8F);
            lblDayDate7.ForeColor = Color.FromArgb(148, 163, 184);
            lblDayDate7.Location = new Point(6, 26);
            lblDayDate7.Name = "lblDayDate7";
            lblDayDate7.Size = new Size(90, 18);
            lblDayDate7.TabIndex = 1;
            lblDayDate7.Text = "--/--";
            lblDayDate7.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDayTitle7
            //
            lblDayTitle7.Dock = DockStyle.Top;
            lblDayTitle7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDayTitle7.ForeColor = Color.FromArgb(248, 250, 252);
            lblDayTitle7.Location = new Point(6, 6);
            lblDayTitle7.Name = "lblDayTitle7";
            lblDayTitle7.Size = new Size(90, 20);
            lblDayTitle7.TabIndex = 0;
            lblDayTitle7.Text = "Day 7";
            lblDayTitle7.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblForecastHeader
            //
            lblForecastHeader.Dock = DockStyle.Top;
            lblForecastHeader.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblForecastHeader.ForeColor = Color.FromArgb(248, 250, 252);
            lblForecastHeader.Location = new Point(14, 14);
            lblForecastHeader.Name = "lblForecastHeader";
            lblForecastHeader.Size = new Size(750, 32);
            lblForecastHeader.TabIndex = 0;
            lblForecastHeader.Text = "7-DAY EXTENDED FORECAST";
            //
            // panelCurrentWeather
            //
            panelCurrentWeather.BackColor = Color.FromArgb(30, 41, 59);
            panelCurrentWeather.Controls.Add(panelTempShowcase);
            panelCurrentWeather.Controls.Add(panelMetrics);
            panelCurrentWeather.Controls.Add(lblObservationTime);
            panelCurrentWeather.Controls.Add(lblLocation);
            panelCurrentWeather.Controls.Add(lblCurrentHeader);
            panelCurrentWeather.Dock = DockStyle.Top;
            panelCurrentWeather.Location = new Point(0, 0);
            panelCurrentWeather.Name = "panelCurrentWeather";
            panelCurrentWeather.Padding = new Padding(16, 12, 16, 12);
            panelCurrentWeather.Size = new Size(778, 260);
            panelCurrentWeather.TabIndex = 0;
            //
            // panelTempShowcase
            //
            panelTempShowcase.Controls.Add(panelConditionStack);
            panelTempShowcase.Controls.Add(lblTemperature);
            panelTempShowcase.Controls.Add(lblWeatherSymbol);
            panelTempShowcase.Location = new Point(16, 85);
            panelTempShowcase.Name = "panelTempShowcase";
            panelTempShowcase.Size = new Size(540, 84);
            panelTempShowcase.TabIndex = 6;
            //
            // panelConditionStack
            //
            panelConditionStack.Controls.Add(lblCondition);
            panelConditionStack.Controls.Add(lblConditionHeader);
            panelConditionStack.Location = new Point(285, 12);
            panelConditionStack.Name = "panelConditionStack";
            panelConditionStack.Size = new Size(245, 62);
            panelConditionStack.TabIndex = 2;
            //
            // lblCondition
            //
            lblCondition.AutoEllipsis = true;
            lblCondition.Dock = DockStyle.Fill;
            lblCondition.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblCondition.ForeColor = Color.FromArgb(56, 189, 248);
            lblCondition.Location = new Point(0, 18);
            lblCondition.Name = "lblCondition";
            lblCondition.Size = new Size(245, 44);
            lblCondition.TabIndex = 1;
            lblCondition.Text = "No data yet";
            //
            // lblConditionHeader
            //
            lblConditionHeader.Dock = DockStyle.Top;
            lblConditionHeader.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            lblConditionHeader.ForeColor = Color.FromArgb(148, 163, 184);
            lblConditionHeader.Location = new Point(0, 0);
            lblConditionHeader.Name = "lblConditionHeader";
            lblConditionHeader.Size = new Size(245, 18);
            lblConditionHeader.TabIndex = 0;
            lblConditionHeader.Text = "WEATHER CONDITION";
            //
            // lblTemperature
            //
            lblTemperature.AutoSize = true;
            lblTemperature.Font = new Font("Segoe UI", 38F, FontStyle.Bold);
            lblTemperature.ForeColor = Color.FromArgb(248, 250, 252);
            lblTemperature.Location = new Point(78, -3);
            lblTemperature.Name = "lblTemperature";
            lblTemperature.Size = new Size(165, 86);
            lblTemperature.TabIndex = 1;
            lblTemperature.Text = "--°";
            //
            // lblWeatherSymbol
            //
            lblWeatherSymbol.Font = new Font("Segoe UI", 34F);
            lblWeatherSymbol.ForeColor = Color.FromArgb(56, 189, 248);
            lblWeatherSymbol.Location = new Point(4, 3);
            lblWeatherSymbol.Name = "lblWeatherSymbol";
            lblWeatherSymbol.Size = new Size(70, 75);
            lblWeatherSymbol.TabIndex = 0;
            lblWeatherSymbol.Text = "☀️";
            lblWeatherSymbol.TextAlign = ContentAlignment.MiddleCenter;
            //
            // panelMetrics
            //
            panelMetrics.ColumnCount = 4;
            panelMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            panelMetrics.Controls.Add(panelMetricPrecip, 3, 0);
            panelMetrics.Controls.Add(panelMetricWind, 2, 0);
            panelMetrics.Controls.Add(panelMetricHumidity, 1, 0);
            panelMetrics.Controls.Add(panelMetricFeelsLike, 0, 0);
            panelMetrics.Dock = DockStyle.Bottom;
            panelMetrics.Location = new Point(16, 176);
            panelMetrics.Name = "panelMetrics";
            panelMetrics.RowCount = 1;
            panelMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            panelMetrics.Size = new Size(746, 72);
            panelMetrics.TabIndex = 5;
            //
            // panelMetricPrecip
            //
            panelMetricPrecip.BackColor = Color.FromArgb(15, 23, 42);
            panelMetricPrecip.Controls.Add(lblPrecipitation);
            panelMetricPrecip.Controls.Add(lblMetricTitlePrecip);
            panelMetricPrecip.Dock = DockStyle.Fill;
            panelMetricPrecip.Location = new Point(561, 3);
            panelMetricPrecip.Name = "panelMetricPrecip";
            panelMetricPrecip.Padding = new Padding(8, 6, 8, 6);
            panelMetricPrecip.Size = new Size(182, 66);
            panelMetricPrecip.TabIndex = 3;
            //
            // lblPrecipitation
            //
            lblPrecipitation.Dock = DockStyle.Fill;
            lblPrecipitation.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPrecipitation.ForeColor = Color.FromArgb(248, 250, 252);
            lblPrecipitation.Location = new Point(8, 26);
            lblPrecipitation.Name = "lblPrecipitation";
            lblPrecipitation.Size = new Size(166, 34);
            lblPrecipitation.TabIndex = 1;
            lblPrecipitation.Text = "-- mm";
            lblPrecipitation.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMetricTitlePrecip
            //
            lblMetricTitlePrecip.Dock = DockStyle.Top;
            lblMetricTitlePrecip.Font = new Font("Segoe UI", 7.8F);
            lblMetricTitlePrecip.ForeColor = Color.FromArgb(148, 163, 184);
            lblMetricTitlePrecip.Location = new Point(8, 6);
            lblMetricTitlePrecip.Name = "lblMetricTitlePrecip";
            lblMetricTitlePrecip.Size = new Size(166, 20);
            lblMetricTitlePrecip.TabIndex = 0;
            lblMetricTitlePrecip.Text = "PRECIPITATION";
            //
            // panelMetricWind
            //
            panelMetricWind.BackColor = Color.FromArgb(15, 23, 42);
            panelMetricWind.Controls.Add(lblWindSpeed);
            panelMetricWind.Controls.Add(lblMetricTitleWind);
            panelMetricWind.Dock = DockStyle.Fill;
            panelMetricWind.Location = new Point(375, 3);
            panelMetricWind.Name = "panelMetricWind";
            panelMetricWind.Padding = new Padding(8, 6, 8, 6);
            panelMetricWind.Size = new Size(180, 66);
            panelMetricWind.TabIndex = 2;
            //
            // lblWindSpeed
            //
            lblWindSpeed.Dock = DockStyle.Fill;
            lblWindSpeed.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblWindSpeed.ForeColor = Color.FromArgb(248, 250, 252);
            lblWindSpeed.Location = new Point(8, 26);
            lblWindSpeed.Name = "lblWindSpeed";
            lblWindSpeed.Size = new Size(164, 34);
            lblWindSpeed.TabIndex = 1;
            lblWindSpeed.Text = "-- km/h";
            lblWindSpeed.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMetricTitleWind
            //
            lblMetricTitleWind.Dock = DockStyle.Top;
            lblMetricTitleWind.Font = new Font("Segoe UI", 7.8F);
            lblMetricTitleWind.ForeColor = Color.FromArgb(148, 163, 184);
            lblMetricTitleWind.Location = new Point(8, 6);
            lblMetricTitleWind.Name = "lblMetricTitleWind";
            lblMetricTitleWind.Size = new Size(164, 20);
            lblMetricTitleWind.TabIndex = 0;
            lblMetricTitleWind.Text = "WIND SPEED";
            //
            // panelMetricHumidity
            //
            panelMetricHumidity.BackColor = Color.FromArgb(15, 23, 42);
            panelMetricHumidity.Controls.Add(lblHumidity);
            panelMetricHumidity.Controls.Add(lblMetricTitleHumidity);
            panelMetricHumidity.Dock = DockStyle.Fill;
            panelMetricHumidity.Location = new Point(189, 3);
            panelMetricHumidity.Name = "panelMetricHumidity";
            panelMetricHumidity.Padding = new Padding(8, 6, 8, 6);
            panelMetricHumidity.Size = new Size(180, 66);
            panelMetricHumidity.TabIndex = 1;
            //
            // lblHumidity
            //
            lblHumidity.Dock = DockStyle.Fill;
            lblHumidity.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHumidity.ForeColor = Color.FromArgb(248, 250, 252);
            lblHumidity.Location = new Point(8, 26);
            lblHumidity.Name = "lblHumidity";
            lblHumidity.Size = new Size(164, 34);
            lblHumidity.TabIndex = 1;
            lblHumidity.Text = "--%";
            lblHumidity.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMetricTitleHumidity
            //
            lblMetricTitleHumidity.Dock = DockStyle.Top;
            lblMetricTitleHumidity.Font = new Font("Segoe UI", 7.8F);
            lblMetricTitleHumidity.ForeColor = Color.FromArgb(148, 163, 184);
            lblMetricTitleHumidity.Location = new Point(8, 6);
            lblMetricTitleHumidity.Name = "lblMetricTitleHumidity";
            lblMetricTitleHumidity.Size = new Size(164, 20);
            lblMetricTitleHumidity.TabIndex = 0;
            lblMetricTitleHumidity.Text = "HUMIDITY";
            //
            // panelMetricFeelsLike
            //
            panelMetricFeelsLike.BackColor = Color.FromArgb(15, 23, 42);
            panelMetricFeelsLike.Controls.Add(lblFeelsLike);
            panelMetricFeelsLike.Controls.Add(lblMetricTitleFeels);
            panelMetricFeelsLike.Dock = DockStyle.Fill;
            panelMetricFeelsLike.Location = new Point(3, 3);
            panelMetricFeelsLike.Name = "panelMetricFeelsLike";
            panelMetricFeelsLike.Padding = new Padding(8, 6, 8, 6);
            panelMetricFeelsLike.Size = new Size(180, 66);
            panelMetricFeelsLike.TabIndex = 0;
            //
            // lblFeelsLike
            //
            lblFeelsLike.Dock = DockStyle.Fill;
            lblFeelsLike.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFeelsLike.ForeColor = Color.FromArgb(248, 250, 252);
            lblFeelsLike.Location = new Point(8, 26);
            lblFeelsLike.Name = "lblFeelsLike";
            lblFeelsLike.Size = new Size(164, 34);
            lblFeelsLike.TabIndex = 1;
            lblFeelsLike.Text = "--°";
            lblFeelsLike.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblMetricTitleFeels
            //
            lblMetricTitleFeels.Dock = DockStyle.Top;
            lblMetricTitleFeels.Font = new Font("Segoe UI", 7.8F);
            lblMetricTitleFeels.ForeColor = Color.FromArgb(148, 163, 184);
            lblMetricTitleFeels.Location = new Point(8, 6);
            lblMetricTitleFeels.Name = "lblMetricTitleFeels";
            lblMetricTitleFeels.Size = new Size(164, 20);
            lblMetricTitleFeels.TabIndex = 0;
            lblMetricTitleFeels.Text = "FEELS LIKE";
            //
            // lblObservationTime
            //
            lblObservationTime.AutoSize = true;
            lblObservationTime.Font = new Font("Segoe UI", 8.5F);
            lblObservationTime.ForeColor = Color.FromArgb(148, 163, 184);
            lblObservationTime.Location = new Point(18, 59);
            lblObservationTime.Name = "lblObservationTime";
            lblObservationTime.Size = new Size(106, 19);
            lblObservationTime.TabIndex = 2;
            lblObservationTime.Text = "Last updated: --";
            //
            // lblLocation
            //
            lblLocation.AutoEllipsis = true;
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLocation.ForeColor = Color.FromArgb(248, 250, 252);
            lblLocation.Location = new Point(16, 26);
            lblLocation.MaximumSize = new Size(540, 35);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(405, 37);
            lblLocation.TabIndex = 1;
            lblLocation.Text = "Enter a city to display weather";
            //
            // lblCurrentHeader
            //
            lblCurrentHeader.AutoSize = true;
            lblCurrentHeader.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblCurrentHeader.ForeColor = Color.FromArgb(148, 163, 184);
            lblCurrentHeader.Location = new Point(18, 8);
            lblCurrentHeader.Name = "lblCurrentHeader";
            lblCurrentHeader.Size = new Size(160, 19);
            lblCurrentHeader.TabIndex = 0;
            lblCurrentHeader.Text = "CURRENT CONDITIONS";
            //
            // panelSidebar
            //
            panelSidebar.BackColor = Color.FromArgb(30, 41, 59);
            panelSidebar.Controls.Add(lstSearchHistory);
            panelSidebar.Controls.Add(panelSidebarBottom);
            panelSidebar.Controls.Add(panelSidebarHeader);
            panelSidebar.Dock = DockStyle.Right;
            panelSidebar.Location = new Point(802, 12);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Padding = new Padding(12);
            panelSidebar.Size = new Size(300, 559);
            panelSidebar.TabIndex = 0;
            //
            // lstSearchHistory
            //
            lstSearchHistory.BackColor = Color.FromArgb(15, 23, 42);
            lstSearchHistory.BorderStyle = BorderStyle.None;
            lstSearchHistory.Dock = DockStyle.Fill;
            lstSearchHistory.Font = new Font("Segoe UI", 10F);
            lstSearchHistory.ForeColor = Color.FromArgb(248, 250, 252);
            lstSearchHistory.FormattingEnabled = true;
            lstSearchHistory.HorizontalScrollbar = true;
            lstSearchHistory.ItemHeight = 23;
            lstSearchHistory.Location = new Point(12, 62);
            lstSearchHistory.Name = "lstSearchHistory";
            lstSearchHistory.Size = new Size(276, 409);
            lstSearchHistory.TabIndex = 2;
            lstSearchHistory.SelectedIndexChanged += lstSearchHistory_SelectedIndexChanged;
            lstSearchHistory.DoubleClick += lstSearchHistory_DoubleClick;
            lstSearchHistory.MouseMove += lstSearchHistory_MouseMove;
            //
            // panelSidebarBottom
            //
            panelSidebarBottom.Controls.Add(btnClearHistory);
            panelSidebarBottom.Controls.Add(btnLoadHistory);
            panelSidebarBottom.Dock = DockStyle.Bottom;
            panelSidebarBottom.Location = new Point(12, 471);
            panelSidebarBottom.Name = "panelSidebarBottom";
            panelSidebarBottom.Padding = new Padding(0, 8, 0, 0);
            panelSidebarBottom.Size = new Size(276, 76);
            panelSidebarBottom.TabIndex = 1;
            //
            // btnClearHistory
            //
            btnClearHistory.BackColor = Color.FromArgb(51, 65, 85);
            btnClearHistory.Dock = DockStyle.Bottom;
            btnClearHistory.FlatAppearance.BorderSize = 0;
            btnClearHistory.FlatStyle = FlatStyle.Flat;
            btnClearHistory.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClearHistory.ForeColor = Color.FromArgb(248, 250, 252);
            btnClearHistory.Location = new Point(0, 44);
            btnClearHistory.Name = "btnClearHistory";
            btnClearHistory.Size = new Size(276, 32);
            btnClearHistory.TabIndex = 1;
            btnClearHistory.Text = "Clear History";
            btnClearHistory.UseVisualStyleBackColor = false;
            btnClearHistory.Click += btnClearHistory_Click;
            //
            // btnLoadHistory
            //
            btnLoadHistory.BackColor = Color.FromArgb(14, 116, 144);
            btnLoadHistory.Dock = DockStyle.Top;
            btnLoadHistory.FlatAppearance.BorderSize = 0;
            btnLoadHistory.FlatStyle = FlatStyle.Flat;
            btnLoadHistory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoadHistory.ForeColor = Color.White;
            btnLoadHistory.Location = new Point(0, 8);
            btnLoadHistory.Name = "btnLoadHistory";
            btnLoadHistory.Size = new Size(276, 32);
            btnLoadHistory.TabIndex = 0;
            btnLoadHistory.Text = "Load Selected";
            btnLoadHistory.UseVisualStyleBackColor = false;
            btnLoadHistory.Click += btnLoadHistory_Click;
            //
            // panelSidebarHeader
            //
            panelSidebarHeader.Controls.Add(lblHistoryHint);
            panelSidebarHeader.Controls.Add(lblHistoryTitle);
            panelSidebarHeader.Dock = DockStyle.Top;
            panelSidebarHeader.Location = new Point(12, 12);
            panelSidebarHeader.Name = "panelSidebarHeader";
            panelSidebarHeader.Size = new Size(276, 50);
            panelSidebarHeader.TabIndex = 0;
            //
            // lblHistoryHint
            //
            lblHistoryHint.AutoSize = true;
            lblHistoryHint.Font = new Font("Segoe UI", 8F);
            lblHistoryHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblHistoryHint.Location = new Point(2, 28);
            lblHistoryHint.Name = "lblHistoryHint";
            lblHistoryHint.Size = new Size(153, 19);
            lblHistoryHint.TabIndex = 1;
            lblHistoryHint.Text = "Click or double-click city:";
            //
            // lblHistoryTitle
            //
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHistoryTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblHistoryTitle.Location = new Point(0, 2);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(141, 25);
            lblHistoryTitle.TabIndex = 0;
            lblHistoryTitle.Text = "Search History";
            //
            // Form1
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1114, 720);
            Controls.Add(panelMain);
            Controls.Add(panelFeedback);
            Controls.Add(panelHeader);
            Controls.Add(statusStripBottom);
            MinimumSize = new Size(1040, 680);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Weather Dashboard";
            Load += Form1_Load;
            FormClosing += Form1_FormClosing;
            statusStripBottom.ResumeLayout(false);
            statusStripBottom.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelUnit.ResumeLayout(false);
            panelUnit.PerformLayout();
            panelFeedback.ResumeLayout(false);
            panelFeedback.PerformLayout();
            panelMain.ResumeLayout(false);
            panelCenter.ResumeLayout(false);
            panelForecastContainer.ResumeLayout(false);
            tableForecast.ResumeLayout(false);
            panelDay1.ResumeLayout(false);
            panelDay2.ResumeLayout(false);
            panelDay3.ResumeLayout(false);
            panelDay4.ResumeLayout(false);
            panelDay5.ResumeLayout(false);
            panelDay6.ResumeLayout(false);
            panelDay7.ResumeLayout(false);
            panelCurrentWeather.ResumeLayout(false);
            panelCurrentWeather.PerformLayout();
            panelTempShowcase.ResumeLayout(false);
            panelTempShowcase.PerformLayout();
            panelConditionStack.ResumeLayout(false);
            panelMetrics.ResumeLayout(false);
            panelMetricPrecip.ResumeLayout(false);
            panelMetricWind.ResumeLayout(false);
            panelMetricHumidity.ResumeLayout(false);
            panelMetricFeelsLike.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            panelSidebarBottom.ResumeLayout(false);
            panelSidebarHeader.ResumeLayout(false);
            panelSidebarHeader.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private StatusStrip statusStripBottom;
        private ToolStripStatusLabel statusLabel;
        private ToolStripStatusLabel statusSpring;
        private ToolStripStatusLabel statusUnitLabel;
        private ToolStripStatusLabel statusDbLabel;
        private Panel panelHeader;
        private Label lblTitle;
        private Label lblSubtitle;
        private TextBox txtCitySearch;
        private Button btnSearch;
        private Panel panelUnit;
        private RadioButton rbCelsius;
        private RadioButton rbFahrenheit;
        private ProgressBar progressBarLoading;
        private Panel panelFeedback;
        private Label lblFeedback;
        private Button btnDismissFeedback;
        private Panel panelMain;
        private Panel panelSidebar;
        private Panel panelSidebarHeader;
        private Label lblHistoryTitle;
        private Label lblHistoryHint;
        private ListBox lstSearchHistory;
        private Panel panelSidebarBottom;
        private Button btnLoadHistory;
        private Button btnClearHistory;
        private Panel panelCenter;
        private Panel panelCurrentWeather;
        private Label lblCurrentHeader;
        private Label lblLocation;
        private Label lblObservationTime;
        private Panel panelTempShowcase;
        private Label lblWeatherSymbol;
        private Label lblTemperature;
        private Panel panelConditionStack;
        private Label lblConditionHeader;
        private Label lblCondition;
        private TableLayoutPanel panelMetrics;
        private Panel panelMetricFeelsLike;
        private Label lblMetricTitleFeels;
        private Label lblFeelsLike;
        private Panel panelMetricHumidity;
        private Label lblMetricTitleHumidity;
        private Label lblHumidity;
        private Panel panelMetricWind;
        private Label lblMetricTitleWind;
        private Label lblWindSpeed;
        private Panel panelMetricPrecip;
        private Label lblMetricTitlePrecip;
        private Label lblPrecipitation;
        private Panel panelForecastContainer;
        private Label lblForecastHeader;
        private TableLayoutPanel tableForecast;
        private Panel panelDay1;
        private Label lblDayTitle1;
        private Label lblDayDate1;
        private Label lblDaySymbol1;
        private Label lblDayCondition1;
        private Label lblDayMaxTemp1;
        private Label lblDayMinTemp1;
        private Label lblDayRain1;
        private Panel panelDay2;
        private Label lblDayTitle2;
        private Label lblDayDate2;
        private Label lblDaySymbol2;
        private Label lblDayCondition2;
        private Label lblDayMaxTemp2;
        private Label lblDayMinTemp2;
        private Label lblDayRain2;
        private Panel panelDay3;
        private Label lblDayTitle3;
        private Label lblDayDate3;
        private Label lblDaySymbol3;
        private Label lblDayCondition3;
        private Label lblDayMaxTemp3;
        private Label lblDayMinTemp3;
        private Label lblDayRain3;
        private Panel panelDay4;
        private Label lblDayTitle4;
        private Label lblDayDate4;
        private Label lblDaySymbol4;
        private Label lblDayCondition4;
        private Label lblDayMaxTemp4;
        private Label lblDayMinTemp4;
        private Label lblDayRain4;
        private Panel panelDay5;
        private Label lblDayTitle5;
        private Label lblDayDate5;
        private Label lblDaySymbol5;
        private Label lblDayCondition5;
        private Label lblDayMaxTemp5;
        private Label lblDayMinTemp5;
        private Label lblDayRain5;
        private Panel panelDay6;
        private Label lblDayTitle6;
        private Label lblDayDate6;
        private Label lblDaySymbol6;
        private Label lblDayCondition6;
        private Label lblDayMaxTemp6;
        private Label lblDayMinTemp6;
        private Label lblDayRain6;
        private Panel panelDay7;
        private Label lblDayTitle7;
        private Label lblDayDate7;
        private Label lblDaySymbol7;
        private Label lblDayCondition7;
        private Label lblDayMaxTemp7;
        private Label lblDayMinTemp7;
        private Label lblDayRain7;
        private ToolTip toolTipHistory;
        private Button btnRetryFeedback;
    }
}
