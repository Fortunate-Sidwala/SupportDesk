namespace SupportDesk
{
    partial class ReportsForm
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
            lblReportsHeading = new Label();
            pnlResolutionRate = new Panel();
            lblResolutionRate = new Label();
            lblResolutionRateTitle = new Label();
            lblStatusReport = new Label();
            lblPriorityReport = new Label();
            dgvStatusReport = new DataGridView();
            Status = new DataGridViewTextBoxColumn();
            TicketCount = new DataGridViewTextBoxColumn();
            dgvPriorityReport = new DataGridView();
            Priority = new DataGridViewTextBoxColumn();
            PriorityTicketCount = new DataGridViewTextBoxColumn();
            pnlResolutionRate.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatusReport).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPriorityReport).BeginInit();
            SuspendLayout();
            // 
            // lblReportsHeading
            // 
            lblReportsHeading.AutoSize = true;
            lblReportsHeading.BackColor = Color.Transparent;
            lblReportsHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReportsHeading.ForeColor = Color.DarkSlateGray;
            lblReportsHeading.Location = new Point(3, 9);
            lblReportsHeading.Name = "lblReportsHeading";
            lblReportsHeading.Size = new Size(434, 54);
            lblReportsHeading.TabIndex = 0;
            lblReportsHeading.Text = "Reports and Analytics";
            // 
            // pnlResolutionRate
            // 
            pnlResolutionRate.BackColor = Color.White;
            pnlResolutionRate.BorderStyle = BorderStyle.FixedSingle;
            pnlResolutionRate.Controls.Add(lblResolutionRate);
            pnlResolutionRate.Controls.Add(lblResolutionRateTitle);
            pnlResolutionRate.Location = new Point(20, 90);
            pnlResolutionRate.Name = "pnlResolutionRate";
            pnlResolutionRate.Size = new Size(920, 100);
            pnlResolutionRate.TabIndex = 1;
            // 
            // lblResolutionRate
            // 
            lblResolutionRate.AutoSize = true;
            lblResolutionRate.BackColor = Color.Transparent;
            lblResolutionRate.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResolutionRate.ForeColor = Color.SeaGreen;
            lblResolutionRate.Location = new Point(3, 32);
            lblResolutionRate.Name = "lblResolutionRate";
            lblResolutionRate.Size = new Size(98, 65);
            lblResolutionRate.TabIndex = 1;
            lblResolutionRate.Text = "0%";
            // 
            // lblResolutionRateTitle
            // 
            lblResolutionRateTitle.AutoSize = true;
            lblResolutionRateTitle.BackColor = Color.Transparent;
            lblResolutionRateTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResolutionRateTitle.ForeColor = Color.DarkSlateGray;
            lblResolutionRateTitle.Location = new Point(3, 0);
            lblResolutionRateTitle.Name = "lblResolutionRateTitle";
            lblResolutionRateTitle.Size = new Size(357, 32);
            lblResolutionRateTitle.TabIndex = 0;
            lblResolutionRateTitle.Text = "Overall Ticket Resolution Rate";
            // 
            // lblStatusReport
            // 
            lblStatusReport.AutoSize = true;
            lblStatusReport.BackColor = Color.Transparent;
            lblStatusReport.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatusReport.ForeColor = Color.DarkSlateGray;
            lblStatusReport.Location = new Point(20, 210);
            lblStatusReport.Name = "lblStatusReport";
            lblStatusReport.Size = new Size(237, 38);
            lblStatusReport.TabIndex = 2;
            lblStatusReport.Text = "Tickets by Status";
            // 
            // lblPriorityReport
            // 
            lblPriorityReport.AutoSize = true;
            lblPriorityReport.BackColor = Color.Transparent;
            lblPriorityReport.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriorityReport.ForeColor = Color.DarkSlateGray;
            lblPriorityReport.Location = new Point(500, 210);
            lblPriorityReport.Name = "lblPriorityReport";
            lblPriorityReport.Size = new Size(254, 38);
            lblPriorityReport.TabIndex = 3;
            lblPriorityReport.Text = "Tickets by Priority";
            // 
            // dgvStatusReport
            // 
            dgvStatusReport.AllowUserToAddRows = false;
            dgvStatusReport.AllowUserToDeleteRows = false;
            dgvStatusReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStatusReport.BackgroundColor = Color.White;
            dgvStatusReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStatusReport.Columns.AddRange(new DataGridViewColumn[] { Status, TicketCount });
            dgvStatusReport.Location = new Point(20, 250);
            dgvStatusReport.MultiSelect = false;
            dgvStatusReport.Name = "dgvStatusReport";
            dgvStatusReport.ReadOnly = true;
            dgvStatusReport.RowHeadersVisible = false;
            dgvStatusReport.RowHeadersWidth = 62;
            dgvStatusReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStatusReport.Size = new Size(440, 280);
            dgvStatusReport.TabIndex = 4;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // TicketCount
            // 
            TicketCount.HeaderText = "Ticket Count";
            TicketCount.MinimumWidth = 8;
            TicketCount.Name = "TicketCount";
            TicketCount.ReadOnly = true;
            // 
            // dgvPriorityReport
            // 
            dgvPriorityReport.AllowUserToAddRows = false;
            dgvPriorityReport.AllowUserToDeleteRows = false;
            dgvPriorityReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPriorityReport.BackgroundColor = Color.White;
            dgvPriorityReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPriorityReport.Columns.AddRange(new DataGridViewColumn[] { Priority, PriorityTicketCount });
            dgvPriorityReport.Location = new Point(500, 250);
            dgvPriorityReport.MultiSelect = false;
            dgvPriorityReport.Name = "dgvPriorityReport";
            dgvPriorityReport.ReadOnly = true;
            dgvPriorityReport.RowHeadersVisible = false;
            dgvPriorityReport.RowHeadersWidth = 62;
            dgvPriorityReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPriorityReport.Size = new Size(440, 280);
            dgvPriorityReport.TabIndex = 5;
            // 
            // Priority
            // 
            Priority.HeaderText = "Priority";
            Priority.MinimumWidth = 8;
            Priority.Name = "Priority";
            Priority.ReadOnly = true;
            // 
            // PriorityTicketCount
            // 
            PriorityTicketCount.HeaderText = "Ticket Count";
            PriorityTicketCount.MinimumWidth = 8;
            PriorityTicketCount.Name = "PriorityTicketCount";
            PriorityTicketCount.ReadOnly = true;
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(978, 594);
            Controls.Add(dgvPriorityReport);
            Controls.Add(dgvStatusReport);
            Controls.Add(lblPriorityReport);
            Controls.Add(lblStatusReport);
            Controls.Add(pnlResolutionRate);
            Controls.Add(lblReportsHeading);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MaximizeBox = false;
            Name = "ReportsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SupportDesk | Reports";
            pnlResolutionRate.ResumeLayout(false);
            pnlResolutionRate.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStatusReport).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPriorityReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblReportsHeading;
        private Panel pnlResolutionRate;
        private Label lblResolutionRateTitle;
        private Label lblResolutionRate;
        private Label lblStatusReport;
        private Label lblPriorityReport;
        private DataGridView dgvStatusReport;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn TicketCount;
        private DataGridView dgvPriorityReport;
        private DataGridViewTextBoxColumn Priority;
        private DataGridViewTextBoxColumn PriorityTicketCount;
    }
}