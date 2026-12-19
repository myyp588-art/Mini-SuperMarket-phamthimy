namespace MiniSupermarket.WinForms
{
    public partial class Form1 : Form
    {
        private FormCategoryManagement? _categoryForm;
        private FormCustomerManagement? _customerForm;

        public Form1()
        {
            InitializeComponent();
            BuildMenu();
        }

        private void BuildMenu()
        {
            Text = "Quản lý siêu thị mini";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(860, 450);
            BackColor = Color.FromArgb(245, 248, 252);

            var title = new Label
            {
                AutoSize = false,
                Text = "QUẢN LÝ SIÊU THỊ MINI",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(38, 83, 128),
                Location = new Point(190, 45),
                Size = new Size(480, 40)
            };

            var categoryButton = CreateMenuButton("Quản lý nhóm hàng", 110);
            categoryButton.Click += (_, _) => OpenCategoryManagement();

            var customerButton = CreateMenuButton("Quản lý khách hàng", 200);
            customerButton.Click += (_, _) => OpenCustomerManagement();

            var exitButton = CreateMenuButton("Thoát chương trình", 290);
            exitButton.Click += (_, _) => Close();

            Controls.Add(title);
            Controls.Add(categoryButton);
            Controls.Add(customerButton);
            Controls.Add(exitButton);
            FormClosed += CloseManagementForms;
        }

        private Button CreateMenuButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 11F),
                Location = new Point(170, top),
                Size = new Size(520, 68),
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderColor = Color.FromArgb(38, 119, 145), BorderSize = 1 }
            };
        }

        private void OpenCategoryManagement()
        {
            if (_categoryForm is null || _categoryForm.IsDisposed)
            {
                _categoryForm = new FormCategoryManagement
                {
                    StartPosition = FormStartPosition.CenterScreen
                };
                _categoryForm.FormClosed += (_, _) => _categoryForm = null;
            }

            _categoryForm.Show();
            _categoryForm.BringToFront();
        }

        private void OpenCustomerManagement()
        {
            if (_customerForm is null || _customerForm.IsDisposed)
            {
                _customerForm = new FormCustomerManagement
                {
                    StartPosition = FormStartPosition.CenterScreen
                };
                _customerForm.FormClosed += (_, _) => _customerForm = null;
            }

            _customerForm.Show();
            _customerForm.BringToFront();
        }

        private void CloseManagementForms(object? sender, FormClosedEventArgs e)
        {
            _categoryForm?.Close();
            _customerForm?.Close();
        }
    }
}
