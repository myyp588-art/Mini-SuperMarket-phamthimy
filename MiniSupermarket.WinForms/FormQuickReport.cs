using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport() => InitializeComponent();

        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            try
            {
                string date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                QuickReportDto? report = await ApiClientService.GetFromJsonAsync<QuickReportDto>($"reports/quick?date={date}");
                if (report is null)
                {
                    MessageBox.Show("API không trả về dữ liệu báo cáo.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                lblBestSeller.Text = report.BestSeller;
            }
            catch (HttpRequestException ex) { ApiClientService.ShowRequestError(ex, "báo cáo"); }
            catch (TaskCanceledException ex) { ApiClientService.ShowTimeoutError("báo cáo", ex); }
            catch (JsonException ex) { MessageBox.Show($"Dữ liệu báo cáo không hợp lệ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private sealed record QuickReportDto(int TotalOrders, decimal TotalRevenue, string BestSeller);
    }
}
