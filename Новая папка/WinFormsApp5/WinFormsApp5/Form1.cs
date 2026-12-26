using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        private int _userId = 0;
        private string _username = "admin";
        private string _role = "Admin";

        public Form1()
        {
            InitializeComponent();
            InitStaticUi();
            ApplyRole();
            LoadProducts();
        }

        public void SetUser(User user)
        {
            _userId = user.Id;
            _username = user.Username;
            _role = user.Role;
            ApplyRole();
            LoadProducts();
        }

        private void InitStaticUi()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new object[] { "Все", "Крепёж", "Строймат.", "Отделка", "Прочее" });
            cmbCategory.SelectedIndex = 0;
            cmbCategory.SelectedIndexChanged += (s, e) => LoadProducts();
            txtSearch.TextChanged += (s, e) => LoadProducts();

            dgv.Columns.Clear();
            dgv.Columns.Add("Id", "ID");
            dgv.Columns.Add("Name", "Название");
            dgv.Columns.Add("Category", "Категория");
            dgv.Columns.Add("Price", "Цена");
            dgv.Columns.Add("Quantity", "Кол-во");
            dgv.Columns.Add("Supplier", "Поставщик");
            dgv.Columns["Id"].Width = 50;
        }

        private void ApplyRole()
        {
            bool isAdmin = _role == "Admin";
            string roleRu = isAdmin ? "Администратор" : "Кладовщик";

            Text = $"Система учёта склада — {_username} ({roleRu})";
            lblUser.Text = $"Пользователь: {_username} ({roleRu})";

            menuStrip1.Items.Clear();
            var mFile = new ToolStripMenuItem("Файл");
            mFile.DropDownItems.Add("Сменить пользователя", null, (s, e) =>
            {
                Hide();
                var login = new LoginForm();
                login.FormClosed += (s2, a2) => Close();
                login.Show();
            });
            mFile.DropDownItems.Add("Выход", null, (s, e) => Close());

            var mProducts = new ToolStripMenuItem("Товары");
            mProducts.DropDownItems.Add("Добавить", null, (s, e) => AddProduct());
            mProducts.DropDownItems.Add("Изменить", null, (s, e) => EditProduct());
            if (isAdmin)
                mProducts.DropDownItems.Add("Удалить", null, (s, e) => DeleteProduct());

            var mOps = new ToolStripMenuItem("Операции");
            mOps.DropDownItems.Add("Поступление (IN)", null, (s, e) => DoOperation(true));
            mOps.DropDownItems.Add("Списание (OUT)", null, (s, e) => DoOperation(false));

            var mLogs = new ToolStripMenuItem("Логи");
            mLogs.Click += (s, e) => ShowLogs();

            menuStrip1.Items.AddRange(new ToolStripItem[] { mFile, mProducts, mOps, mLogs });

            toolStrip1.Items.Clear();
            toolStrip1.Items.Add(new ToolStripButton("Добавить", null, (s, e) => AddProduct()));
            toolStrip1.Items.Add(new ToolStripButton("Изменить", null, (s, e) => EditProduct()));
            if (isAdmin)
                toolStrip1.Items.Add(new ToolStripButton("Удалить", null, (s, e) => DeleteProduct()));
            toolStrip1.Items.Add(new ToolStripSeparator());
            toolStrip1.Items.Add(new ToolStripButton("Поступление +", null, (s, e) => DoOperation(true)));
            toolStrip1.Items.Add(new ToolStripButton("Списание -", null, (s, e) => DoOperation(false)));
            toolStrip1.Items.Add(new ToolStripSeparator());
            toolStrip1.Items.Add(new ToolStripButton("Обновить", null, (s, e) => LoadProducts()));
        }

        private void LoadProducts()
        {
            try
            {
                var all = Db.GetProducts();
                string search = txtSearch.Text.Trim();
                string cat = cmbCategory.SelectedItem?.ToString() ?? "Все";

                dgv.Rows.Clear();
                int count = 0;

                foreach (var p in all)
                {
                    bool okSearch = string.IsNullOrEmpty(search) ||
                                    p.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
                    bool okCat = cat == "Все" || p.Category == cat;

                    if (okSearch && okCat)
                    {
                        dgv.Rows.Add(p.Id, p.Name, p.Category, p.Price, p.Quantity, p.Supplier);
                        count++;
                    }
                }
                lblCount.Text = $"Всего позиций: {count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров:\n" + ex.Message);
            }
        }

        private Product GetSelected()
        {
            if (dgv.CurrentRow == null) return null;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            return Db.GetProducts().Find(p => p.Id == id);
        }

        private void AddProduct()
        {
            var dlg = CreateProductDialog(null);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Db.WriteLog(_userId, _username, "INFO", "ADD_PRODUCT", "Добавлен товар");
                LoadProducts();
            }
        }

        private void EditProduct()
        {
            var p = GetSelected();
            if (p == null) { MessageBox.Show("Выберите товар"); return; }

            var dlg = CreateProductDialog(p);
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                Db.WriteLog(_userId, _username, "INFO", "EDIT_PRODUCT", p.Name);
                LoadProducts();
            }
        }

        private void DeleteProduct()
        {
            if (_role != "Admin") { MessageBox.Show("Нет прав на удаление"); return; }

            var p = GetSelected();
            if (p == null) { MessageBox.Show("Выберите товар"); return; }

            if (MessageBox.Show($"Удалить «{p.Name}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                Db.DeleteProduct(p.Id);
                Db.WriteLog(_userId, _username, "INFO", "DELETE_PRODUCT", p.Name);
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Нельзя удалить (есть операции):\n" + ex.Message);
            }
        }

        private void DoOperation(bool isIn)
        {
            var p = GetSelected();
            if (p == null) { MessageBox.Show("Выберите товар"); return; }

            using (var f = new Form())
            {
                f.Text = isIn ? "Поступление (IN)" : "Списание (OUT)";
                f.Width = 360; f.Height = 180;
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;

                Label l = new Label
                {
                    Text = isIn
                        ? $"Принять «{p.Name}». Кол-во:"
                        : $"Списать «{p.Name}» (на складе: {p.Quantity}). Кол-во:",
                    Left = 15,
                    Top = 15,
                    Width = 320
                };
                NumericUpDown num = new NumericUpDown { Left = 15, Top = 45, Width = 140, Minimum = 1, Maximum = 1000000 };
                Button ok = new Button { Text = "Провести", Left = 15, Top = 85, Width = 110, DialogResult = DialogResult.OK };
                Button cancel = new Button { Text = "Отмена", Left = 140, Top = 85, Width = 100, DialogResult = DialogResult.Cancel };

                f.Controls.AddRange(new Control[] { l, num, ok, cancel });

                if (f.ShowDialog() == DialogResult.OK)
                {
                    int qty = (int)num.Value;
                    if (!isIn && qty > p.Quantity)
                    {
                        MessageBox.Show("Недостаточно товара для списания");
                        return;
                    }

                    try
                    {
                        Db.DoOperation(p.Id, isIn ? "IN" : "OUT", qty, _userId);
                        Db.WriteLog(_userId, _username, "INFO", isIn ? "IN" : "OUT",
                            $"{p.Name}: {(isIn ? "+" : "-")}{qty}");
                        LoadProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка операции:\n" + ex.Message);
                    }
                }
            }
        }

        private Form CreateProductDialog(Product existing)
        {
            var f = new Form
            {
                Text = existing == null ? "Добавление товара" : "Редактирование товара",
                Width = 420, Height = 380,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            Label l1 = new Label { Text = "Название:", Left = 20, Top = 20, Width = 100 };
            TextBox txtName = new TextBox { Left = 130, Top = 17, Width = 240 };

            Label l2 = new Label { Text = "Категория:", Left = 20, Top = 55, Width = 100 };
            ComboBox cmbCat = new ComboBox { Left = 130, Top = 52, Width = 240 };
            cmbCat.Items.AddRange(new object[] { "Крепёж", "Строймат.", "Отделка", "Прочее" });

            Label l3 = new Label { Text = "Цена:", Left = 20, Top = 90, Width = 100 };
            NumericUpDown numPrice = new NumericUpDown { Left = 130, Top = 87, Width = 240, DecimalPlaces = 2, Maximum = 1000000 };

            Label l4 = new Label { Text = "Остаток:", Left = 20, Top = 125, Width = 100 };
            NumericUpDown numQty = new NumericUpDown { Left = 130, Top = 122, Width = 240, Maximum = 1000000 };

            Label l5 = new Label { Text = "Поставщик:", Left = 20, Top = 160, Width = 100 };
            TextBox txtSup = new TextBox { Left = 130, Top = 157, Width = 240 };

            Label l6 = new Label { Text = "Контакты:", Left = 20, Top = 195, Width = 100 };
            TextBox txtContacts = new TextBox { Left = 130, Top = 192, Width = 240 };

            Button btnSave = new Button { Text = "Сохранить", Left = 130, Top = 250, Width = 110 };
            Button btnCancel = new Button { Text = "Отмена", Left = 260, Top = 250, Width = 110, DialogResult = DialogResult.Cancel };

            if (existing != null)
            {
                txtName.Text = existing.Name;
                cmbCat.Text = existing.Category;
                numPrice.Value = existing.Price;
                numQty.Value = existing.Quantity;
                txtSup.Text = existing.Supplier;
                txtContacts.Text = existing.Contacts;
            }

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Введите название"); return; }
                if (numPrice.Value <= 0) { MessageBox.Show("Цена должна быть > 0"); return; }

                var p = new Product
                {
                    Name = txtName.Text.Trim(),
                    Category = cmbCat.Text,
                    Price = numPrice.Value,
                    Quantity = (int)numQty.Value,
                    Supplier = txtSup.Text.Trim(),
                    Contacts = txtContacts.Text.Trim()
                };

                try
                {
                    if (existing == null)
                        Db.AddProduct(p);
                    else
                    {
                        p.Id = existing.Id;
                        Db.UpdateProduct(p);
                    }

                    f.DialogResult = DialogResult.OK;
                    f.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения:\n" + ex.Message);
                }
            };

            f.Controls.AddRange(new Control[]
            {
                l1, txtName, l2, cmbCat, l3, numPrice, l4, numQty,
                l5, txtSup, l6, txtContacts, btnSave, btnCancel
            });

            return f;
        }

        private void ShowLogs()
        {
            using (var f = new Form())
            {
                f.Text = "Журнал действий";
                f.Width = 850; f.Height = 500;
                f.StartPosition = FormStartPosition.CenterParent;

                var grid = new DataGridView
                {
                    Left = 10,
                    Top = 10,
                    Width = 810,
                    Height = 430,
                    Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                    ReadOnly = true,
                    AllowUserToAddRows = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };

                grid.Columns.Add("Time", "Время");
                grid.Columns.Add("Username", "Пользователь");
                grid.Columns.Add("Level", "Уровень");
                grid.Columns.Add("Action", "Действие");
                grid.Columns.Add("Details", "Детали");

                try
                {
                    var logs = Db.GetLogs();
                    foreach (var l in logs)
                        grid.Rows.Add(l.Time, l.Username, l.Level, l.Action, l.Details);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки логов:\n" + ex.Message);
                }

                f.Controls.Add(grid);
                f.ShowDialog();
            }
        }
    }
}