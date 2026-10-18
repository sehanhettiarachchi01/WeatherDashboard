namespace WeatherDashboard
{
    partial class LocationSelectionDialog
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            lstLocations = new ListBox();
            btnSelect = new Button();
            btnCancel = new Button();
            panelButtons = new Panel();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblTitle.Location = new Point(18, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(244, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Multiple Locations Found";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9F);
            lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubtitle.Location = new Point(19, 48);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(318, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Please select your intended location to proceed:";
            // 
            // lstLocations
            // 
            lstLocations.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstLocations.BackColor = Color.FromArgb(30, 41, 59);
            lstLocations.BorderStyle = BorderStyle.FixedSingle;
            lstLocations.Font = new Font("Segoe UI", 10F);
            lstLocations.ForeColor = Color.FromArgb(248, 250, 252);
            lstLocations.FormattingEnabled = true;
            lstLocations.ItemHeight = 23;
            lstLocations.Location = new Point(22, 82);
            lstLocations.Name = "lstLocations";
            lstLocations.Size = new Size(494, 186);
            lstLocations.TabIndex = 2;
            lstLocations.SelectedIndexChanged += lstLocations_SelectedIndexChanged;
            lstLocations.DoubleClick += lstLocations_DoubleClick;
            // 
            // btnSelect
            // 
            btnSelect.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSelect.BackColor = Color.FromArgb(14, 116, 144);
            btnSelect.DialogResult = DialogResult.OK;
            btnSelect.Enabled = false;
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.FlatStyle = FlatStyle.Flat;
            btnSelect.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSelect.ForeColor = Color.White;
            btnSelect.Location = new Point(272, 8);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(130, 36);
            btnSelect.TabIndex = 3;
            btnSelect.Text = "Select Location";
            btnSelect.UseVisualStyleBackColor = false;
            btnSelect.Click += btnSelect_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(51, 65, 85);
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F);
            btnCancel.ForeColor = Color.FromArgb(248, 250, 252);
            btnCancel.Location = new Point(410, 8);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(106, 36);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnSelect);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 280);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(538, 52);
            panelButtons.TabIndex = 5;
            // 
            // LocationSelectionDialog
            // 
            AcceptButton = btnSelect;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            CancelButton = btnCancel;
            ClientSize = new Size(538, 332);
            Controls.Add(panelButtons);
            Controls.Add(lstLocations);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LocationSelectionDialog";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Select Location";
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private ListBox lstLocations;
        private Button btnSelect;
        private Button btnCancel;
        private Panel panelButtons;
    }
}
