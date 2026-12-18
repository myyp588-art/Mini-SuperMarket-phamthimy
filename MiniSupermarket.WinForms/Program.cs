namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var loginForm = new FormLogin())
            {
                if (loginForm.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            using var categoryForm = new FormCategoryManagement();
            using var customerForm = new FormCustomerManagement();
            ArrangeManagementForms(categoryForm, customerForm);

            bool closingForms = false;
            void CloseOtherForm(object? sender, FormClosedEventArgs e)
            {
                if (closingForms)
                {
                    return;
                }

                closingForms = true;
                Form otherForm = ReferenceEquals(sender, categoryForm) ? customerForm : categoryForm;
                if (!otherForm.IsDisposed)
                {
                    otherForm.Close();
                }
            }

            categoryForm.FormClosed += CloseOtherForm;
            customerForm.FormClosed += CloseOtherForm;

            try
            {
                categoryForm.Show();
                Application.Run(customerForm);
            }
            finally
            {
                if (!categoryForm.IsDisposed)
                {
                    categoryForm.Close();
                }

                SessionManager.ClearSession();
            }
        }

        private static void ArrangeManagementForms(Form categoryForm, Form customerForm)
        {
            Rectangle workingArea = Screen.PrimaryScreen?.WorkingArea
                ?? throw new InvalidOperationException("Không tìm thấy màn hình để hiển thị ứng dụng.");
            const int gap = 12;
            int horizontalFrame = SystemInformation.FrameBorderSize.Width * 4;
            int availableClientWidth = workingArea.Width - gap - horizontalFrame;
            int originalCombinedWidth = categoryForm.ClientSize.Width + customerForm.ClientSize.Width;
            int categoryWidth = availableClientWidth * categoryForm.ClientSize.Width / originalCombinedWidth;
            int customerWidth = availableClientWidth - categoryWidth;
            int verticalFrame = SystemInformation.CaptionHeight + SystemInformation.FrameBorderSize.Height * 2;
            int availableClientHeight = workingArea.Height - verticalFrame - 8;
            int categoryHeight = Math.Min(categoryForm.ClientSize.Height, availableClientHeight);
            int customerHeight = Math.Min(customerForm.ClientSize.Height, availableClientHeight);

            categoryForm.StartPosition = FormStartPosition.Manual;
            categoryForm.AutoScroll = true;
            categoryForm.AutoScrollMinSize = categoryForm.ClientSize;
            categoryForm.ClientSize = new Size(categoryWidth, categoryHeight);

            customerForm.StartPosition = FormStartPosition.Manual;
            customerForm.AutoScroll = true;
            customerForm.AutoScrollMinSize = customerForm.ClientSize;
            customerForm.ClientSize = new Size(customerWidth, customerHeight);

            int totalWindowWidth = categoryForm.Width + gap + customerForm.Width;
            int left = workingArea.Left + Math.Max(0, (workingArea.Width - totalWindowWidth) / 2);
            int categoryTop = workingArea.Top + Math.Max(0, (workingArea.Height - categoryForm.Height) / 2);
            int customerTop = workingArea.Top + Math.Max(0, (workingArea.Height - customerForm.Height) / 2);
            categoryForm.Location = new Point(left, categoryTop);
            customerForm.Location = new Point(left + categoryForm.Width + gap, customerTop);
        }
    }
}
