namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private System.ComponentModel.IContainer components = null;
        private DateTimePicker dtpReportDate;
        private Button btnRunReport;
        private Label lblOrdersTitle;
        private Label lblRevenueTitle;
        private Label lblBestSellerTitle;
        private Label lblTotalOrders;
        private Label lblTotalRevenue;
        private Label lblBestSeller;
        private Panel cardOrders;
        private Panel cardRevenue;
        private Panel cardBestSeller;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components is not null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            lblOrdersTitle = new Label();
            lblRevenueTitle = new Label();
            lblBestSellerTitle = new Label();
            lblTotalOrders = new Label();
            lblTotalRevenue = new Label();
            lblBestSeller = new Label();
            cardOrders = new Panel();
            cardRevenue = new Panel();
            cardBestSeller = new Panel();
            cardOrders.SuspendLayout(); cardRevenue.SuspendLayout(); cardBestSeller.SuspendLayout();
            SuspendLayout();
            dtpReportDate.Format = DateTimePickerFormat.Custom; dtpReportDate.CustomFormat = "dd/MM/yyyy";
            dtpReportDate.Location = new Point(25, 28); dtpReportDate.Name = "dtpReportDate"; dtpReportDate.Size = new Size(180, 27);
            btnRunReport.BackColor = Color.FromArgb(41, 112, 173); btnRunReport.FlatStyle = FlatStyle.Flat; btnRunReport.ForeColor = Color.White;
            btnRunReport.Location = new Point(220, 25); btnRunReport.Name = "btnRunReport"; btnRunReport.Size = new Size(150, 35); btnRunReport.Text = "Xem báo cáo"; btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;
            cardOrders.BackColor = Color.White; cardOrders.Location = new Point(25, 100); cardOrders.Name = "cardOrders"; cardOrders.Size = new Size(280, 170);
            cardRevenue.BackColor = Color.White; cardRevenue.Location = new Point(330, 100); cardRevenue.Name = "cardRevenue"; cardRevenue.Size = new Size(310, 170);
            cardBestSeller.BackColor = Color.White; cardBestSeller.Location = new Point(665, 100); cardBestSeller.Name = "cardBestSeller"; cardBestSeller.Size = new Size(310, 170);
            lblOrdersTitle = new Label { AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(80, 89, 105), Location = new Point(22, 24), Text = "Tổng số đơn hàng" };
            lblTotalOrders = new Label { AutoSize = true, Font = new Font("Segoe UI", 28F, FontStyle.Bold), ForeColor = Color.FromArgb(45, 111, 168), Location = new Point(22, 72), Text = "-" };
            lblRevenueTitle = new Label { AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(80, 89, 105), Location = new Point(22, 24), Text = "Tổng doanh thu" };
            lblTotalRevenue = new Label { AutoSize = true, Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = Color.FromArgb(39, 151, 93), Location = new Point(22, 75), Text = "-" };
            lblBestSellerTitle = new Label { AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.FromArgb(80, 89, 105), Location = new Point(22, 24), Text = "Sản phẩm bán chạy" };
            lblBestSeller = new Label { AutoSize = false, Font = new Font("Segoe UI", 17F, FontStyle.Bold), ForeColor = Color.FromArgb(178, 115, 35), Location = new Point(22, 65), Size = new Size(270, 75), Text = "-" };
            cardOrders.Controls.Add(lblOrdersTitle); cardOrders.Controls.Add(lblTotalOrders);
            cardRevenue.Controls.Add(lblRevenueTitle); cardRevenue.Controls.Add(lblTotalRevenue);
            cardBestSeller.Controls.Add(lblBestSellerTitle); cardBestSeller.Controls.Add(lblBestSeller);
            AutoScaleDimensions = new SizeF(8F, 20F); AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247); ClientSize = new Size(1000, 600);
            Controls.Add(cardBestSeller); Controls.Add(cardRevenue); Controls.Add(cardOrders); Controls.Add(btnRunReport); Controls.Add(dtpReportDate);
            Font = new Font("Segoe UI", 9F); Name = "FormQuickReport"; Text = "Báo cáo nhanh";
            cardOrders.ResumeLayout(false); cardOrders.PerformLayout(); cardRevenue.ResumeLayout(false); cardRevenue.PerformLayout(); cardBestSeller.ResumeLayout(false); cardBestSeller.PerformLayout();
            ResumeLayout(false); PerformLayout();
        }
    }
}
