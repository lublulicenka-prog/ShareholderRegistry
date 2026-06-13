using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace MyShareholderApp
{
    public partial class Form1 : Form
    {
        private List<Shareholder> shareholders = new List<Shareholder>();
        private List<Transaction> transactions = new List<Transaction>();
        private int nextId = 1;
        private int nextTransactionId = 1;
        private string dataFile = "data.json";
        private string transactionsFile = "transactions.json";

        public Form1()
        {
            InitializeComponent();
            LoadFromFile();

            if (shareholders.Count == 0)
            {
                shareholders.Add(new Shareholder { Id = nextId++, LastName = "Иванов", FirstName = "Иван", Passport = "1234 567890", Inn = "1234567890", Shares = 100 });
                shareholders.Add(new Shareholder { Id = nextId++, LastName = "Петров", FirstName = "Петр", Passport = "2345 678901", Inn = "2345678901", Shares = 50 });
                shareholders.Add(new Shareholder { Id = nextId++, LastName = "Сидорова", FirstName = "Мария", Passport = "3456 789012", Inn = "3456789012", Shares = 30 });
                SaveToFile();
            }

            RefreshTable();
        }

        private void RefreshTable()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = shareholders;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dataGridView1.Columns.Contains("Id"))
                dataGridView1.Columns["Id"].HeaderText = "№";
            if (dataGridView1.Columns.Contains("LastName"))
                dataGridView1.Columns["LastName"].HeaderText = "Фамилия";
            if (dataGridView1.Columns.Contains("FirstName"))
                dataGridView1.Columns["FirstName"].HeaderText = "Имя";
            if (dataGridView1.Columns.Contains("Passport"))
                dataGridView1.Columns["Passport"].HeaderText = "Паспорт";
            if (dataGridView1.Columns.Contains("Inn"))
                dataGridView1.Columns["Inn"].HeaderText = "ИНН";
            if (dataGridView1.Columns.Contains("Shares"))
                dataGridView1.Columns["Shares"].HeaderText = "Акции";
        }

        private void SaveToFile()
        {
            try
            {
                string json = JsonSerializer.Serialize(shareholders);
                File.WriteAllText(dataFile, json);

                string jsonTrans = JsonSerializer.Serialize(transactions);
                File.WriteAllText(transactionsFile, jsonTrans);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        private void LoadFromFile()
        {
            try
            {
                if (File.Exists(dataFile))
                {
                    string json = File.ReadAllText(dataFile);
                    shareholders = JsonSerializer.Deserialize<List<Shareholder>>(json);
                    if (shareholders != null && shareholders.Count > 0)
                    {
                        foreach (var s in shareholders)
                        {
                            if (s.Id >= nextId) nextId = s.Id + 1;
                        }
                    }
                    else
                    {
                        shareholders = new List<Shareholder>();
                    }
                }

                if (File.Exists(transactionsFile))
                {
                    string jsonTrans = File.ReadAllText(transactionsFile);
                    transactions = JsonSerializer.Deserialize<List<Transaction>>(jsonTrans);
                    if (transactions != null && transactions.Count > 0)
                    {
                        foreach (var t in transactions)
                        {
                            if (t.Id >= nextTransactionId) nextTransactionId = t.Id + 1;
                        }
                    }
                    else
                    {
                        transactions = new List<Transaction>();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
                shareholders = new List<Shareholder>();
                transactions = new List<Transaction>();
            }
        }

        // ДОБАВИТЬ
        private void AddButton_Click(object sender, EventArgs e)
        {
            Form inputForm = new Form();
            inputForm.Text = "Новый акционер";
            inputForm.Size = new System.Drawing.Size(350, 320);

            TextBox txtLastName = new TextBox() { PlaceholderText = "Фамилия", Top = 10, Left = 20, Width = 290 };
            TextBox txtFirstName = new TextBox() { PlaceholderText = "Имя", Top = 45, Left = 20, Width = 290 };
            TextBox txtPassport = new TextBox() { PlaceholderText = "Паспорт", Top = 80, Left = 20, Width = 290 };
            TextBox txtInn = new TextBox() { PlaceholderText = "ИНН", Top = 115, Left = 20, Width = 290 };
            TextBox txtShares = new TextBox() { PlaceholderText = "Кол-во акций", Top = 150, Left = 20, Width = 290 };
            Button btnSave = new Button() { Text = "Сохранить", Top = 195, Left = 20, Width = 290 };

            btnSave.Click += (obj, args) =>
            {
                if (string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Введите фамилию!");
                    return;
                }

                int shares = 0;
                int.TryParse(txtShares.Text, out shares);

                shareholders.Add(new Shareholder
                {
                    Id = nextId++,
                    LastName = txtLastName.Text,
                    FirstName = txtFirstName.Text,
                    Passport = txtPassport.Text,
                    Inn = txtInn.Text,
                    Shares = shares
                });

                RefreshTable();
                SaveToFile();
                inputForm.Close();
                MessageBox.Show("Акционер добавлен!", "Успех");
            };

            inputForm.Controls.Add(txtLastName);
            inputForm.Controls.Add(txtFirstName);
            inputForm.Controls.Add(txtPassport);
            inputForm.Controls.Add(txtInn);
            inputForm.Controls.Add(txtShares);
            inputForm.Controls.Add(btnSave);

            inputForm.ShowDialog();
        }

        // ПЕРЕВЕСТИ
        private void TransferButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count < 2)
            {
                MessageBox.Show("Выберите двух акционеров: первый - продавец, второй - покупатель (Ctrl + клик)");
                return;
            }

            int sellerId = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
            int buyerId = (int)dataGridView1.SelectedRows[1].Cells["Id"].Value;

            Shareholder seller = null, buyer = null;
            foreach (var s in shareholders)
            {
                if (s.Id == sellerId) seller = s;
                if (s.Id == buyerId) buyer = s;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"У {seller.LastName} {seller.FirstName} акций: {seller.Shares}\n\nСколько акций перевести {buyer.LastName} {buyer.FirstName}?",
                "Перевод акций",
                "0");

            if (int.TryParse(input, out int quantity) && quantity > 0)
            {
                if (seller.Shares >= quantity)
                {
                    seller.Shares -= quantity;
                    buyer.Shares += quantity;

                    // Запись операции в историю
                    transactions.Add(new Transaction
                    {
                        Id = nextTransactionId++,
                        Date = DateTime.Now,
                        FromName = $"{seller.LastName} {seller.FirstName}",
                        ToName = $"{buyer.LastName} {buyer.FirstName}",
                        Quantity = quantity
                    });

                    RefreshTable();
                    SaveToFile();
                    MessageBox.Show($"Переведено {quantity} акций!\n{seller.LastName} → {buyer.LastName}");
                }
                else
                {
                    MessageBox.Show($"Ошибка! У {seller.LastName} только {seller.Shares} акций.");
                }
            }
        }

        // УДАЛИТЬ
        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите акционера для удаления!");
                return;
            }

            int id = (int)dataGridView1.SelectedRows[0].Cells["Id"].Value;
            Shareholder toDelete = null;
            foreach (var s in shareholders)
            {
                if (s.Id == id) toDelete = s;
            }

            if (toDelete != null)
            {
                DialogResult result = MessageBox.Show($"Удалить акционера {toDelete.LastName} {toDelete.FirstName}?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    shareholders.Remove(toDelete);
                    RefreshTable();
                    SaveToFile();
                    MessageBox.Show("Акционер удалён!");
                }
            }
        }

        // ОТЧЁТ ПО АКЦИОНЕРАМ
        private void ReportSharesButton_Click(object sender, EventArgs e)
        {
            string report = "═══════════════════════════════════════\n";
            report += "         ОТЧЁТ ПО АКЦИОНЕРАМ\n";
            report += "═══════════════════════════════════════\n\n";

            foreach (var s in shareholders)
            {
                report += $"Акционер: {s.LastName} {s.FirstName}\n";
                report += $"Паспорт: {s.Passport}\n";
                report += $"ИНН: {s.Inn}\n";
                report += $"Количество акций: {s.Shares}\n";
                report += "───────────────────────────────────────\n";
            }

            report += $"\nВсего акционеров: {shareholders.Count}\n";
            report += $"Общее количество акций: {GetTotalShares()}\n";

            MessageBox.Show(report, "Отчёт по акционерам", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private int GetTotalShares()
        {
            int total = 0;
            foreach (var s in shareholders)
            {
                total += s.Shares;
            }
            return total;
        }

        // ОТЧЁТ ПО ПЕРЕВОДАМ (ИСТОРИЯ)
        private void ReportTransactionsButton_Click(object sender, EventArgs e)
        {
            if (transactions.Count == 0)
            {
                MessageBox.Show("История переводов пуста!", "История переводов", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string report = "═══════════════════════════════════════════════════════════\n";
            report += "                     ИСТОРИЯ ПЕРЕВОДОВ АКЦИЙ\n";
            report += "═══════════════════════════════════════════════════════════\n\n";

            foreach (var t in transactions)
            {
                report += $"Дата: {t.Date:dd.MM.yyyy HH:mm:ss}\n";
                report += $"От: {t.FromName}\n";
                report += $"Кому: {t.ToName}\n";
                report += $"Количество акций: {t.Quantity}\n";
                report += "───────────────────────────────────────────────────────────\n";
            }

            MessageBox.Show(report, "История переводов", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ОБНОВИТЬ
        private void RefreshButton_Click(object sender, EventArgs e)
        {
            RefreshTable();
        }

        // ПРИВЯЗКА КНОПОК
        private void button1_Click(object sender, EventArgs e) => AddButton_Click(sender, e);
        private void button2_Click(object sender, EventArgs e) => TransferButton_Click(sender, e);
        private void button3_Click(object sender, EventArgs e) => RefreshButton_Click(sender, e);
        private void button4_Click(object sender, EventArgs e) => DeleteButton_Click(sender, e);
        private void button5_Click(object sender, EventArgs e) => ReportSharesButton_Click(sender, e);
        private void button6_Click(object sender, EventArgs e) => ReportTransactionsButton_Click(sender, e);
    }

    // КЛАСС АКЦИОНЕР
    public class Shareholder
    {
        public int Id { get; set; }
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string Passport { get; set; } = "";
        public string Inn { get; set; } = "";
        public int Shares { get; set; }
    }

    // КЛАСС ОПЕРАЦИЯ (ДЛЯ ИСТОРИИ)
    public class Transaction
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string FromName { get; set; } = "";
        public string ToName { get; set; } = "";
        public int Quantity { get; set; }
    }
}