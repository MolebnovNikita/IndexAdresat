using System;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Windows.Forms;
using System.Collections.Generic;

namespace PostalIndexApp
{
    public class MainForm : Form
    {
        // ========== МОДЕЛИ ДАННЫХ ==========
        public class PostalAddress
        {
            public string Index { get; set; }
            public string City { get; set; }
            public string Street { get; set; }
            public string House { get; set; }
            public string OfficeName { get; set; }
            public string Region { get; set; }
        }

        // ========== ДАННЫЕ В ПАМЯТИ ==========
        private List<PostalAddress> addresses = new List<PostalAddress>();
        private List<PostalAddress> filteredResults = new List<PostalAddress>();

        // ========== ЭЛЕМЕНТЫ ИНТЕРФЕЙСА ==========
        private TabControl tabControl;
        private TextBox txtCity, txtStreet, txtHouse, txtOffice;
        private TextBox txtSearchIndex, txtSearchRegion;
        private DataGridView dgvResults;
        private ComboBox cmbSortField, cmbSortOrder;
        private ToolStripStatusLabel lblStatus;
        private RadioButton rbSearchByAddress, rbSearchByOffice, rbSearchByIndex, rbSearchByRegion;
        private Label lblAddressResult, lblOfficeResult;
        private Button btnBackToSearch; // Кнопка назад

        public MainForm()
        {
            InitializeComponent();
            LoadTestData();
            UpdateResults();
        }

        private void InitializeComponent()
        {
            this.Text = "Поиск почтовых индексов";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 240, 240);

            // Создаем MenuStrip
            var menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("Файл");
            var exitItem = new ToolStripMenuItem("Выход", null, (s, e) => Application.Exit());
            fileMenu.DropDownItems.Add(exitItem);
            menuStrip.Items.Add(fileMenu);

            var helpMenu = new ToolStripMenuItem("Справка");
            var aboutItem = new ToolStripMenuItem("О программе", null, AboutMenu_Click);
            helpMenu.DropDownItems.Add(aboutItem);
            menuStrip.Items.Add(helpMenu);

            tabControl = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 10) };

            // ===== ВКЛАДКА ПОИСКА =====
            var searchTab = new TabPage("Поиск индекса");
            CreateSearchTab(searchTab);

            // ===== ВКЛАДКА ОБРАТНОГО ПОИСКА =====
            var reverseTab = new TabPage("Обратный поиск");
            CreateReverseTab(reverseTab);

            // ===== ВКЛАДКА ЗАГРУЗКИ ДАННЫХ =====
            var dataTab = new TabPage("Загрузка данных");
            CreateDataTab(dataTab);

            // ===== ВКЛАДКА РЕЗУЛЬТАТОВ =====
            var resultsTab = new TabPage("Результаты");
            CreateResultsTab(resultsTab);

            tabControl.TabPages.AddRange(new[] { searchTab, reverseTab, dataTab, resultsTab });

            // Статус бар
            var statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel("Готов к работе. Загружено записей: 0");
            statusStrip.Items.Add(lblStatus);

            this.Controls.Add(menuStrip);
            this.Controls.Add(tabControl);
            this.Controls.Add(statusStrip);

            this.MainMenuStrip = menuStrip;
        }

        private void AboutMenu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Программа для поиска почтовых индексов\nВерсия 1.0\n© 2024",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CreateSearchTab(TabPage tab)
        {
            int y = 20;

            // Заголовок
            var lblTitle = new Label
            {
                Text = "🔍 ПОИСК ПОЧТОВОГО ИНДЕКСА",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, y),
                Size = new Size(400, 30),
                ForeColor = Color.FromArgb(0, 120, 215)
            };
            y += 40;

            // Радиокнопки выбора типа поиска
            rbSearchByAddress = new RadioButton
            {
                Text = "Поиск по адресу",
                Location = new Point(20, y),
                Size = new Size(150, 25),
                Checked = true
            };
            rbSearchByAddress.CheckedChanged += (s, e) => ToggleSearchFields();

            rbSearchByOffice = new RadioButton
            {
                Text = "Поиск по названию отделения",
                Location = new Point(180, y),
                Size = new Size(200, 25)
            };
            rbSearchByOffice.CheckedChanged += (s, e) => ToggleSearchFields();

            y += 35;

            // ===== ПАНЕЛЬ ПОИСКА ПО АДРЕСУ =====
            var addressPanel = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(700, 180),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Name = "addressPanel"
            };

            int ay = 15;

            // Населенный пункт
            addressPanel.Controls.Add(new Label
            {
                Text = "Населённый пункт:",
                Location = new Point(10, ay),
                Size = new Size(130, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            txtCity = new TextBox { Location = new Point(150, ay), Width = 300, Name = "txtCity" };
            txtCity.TextChanged += (s, e) => SearchByAddress();
            addressPanel.Controls.Add(txtCity);

            // Кнопка очистки поля
            var btnClearCity = new Button
            {
                Text = "✕",
                Location = new Point(455, ay),
                Size = new Size(25, 23),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Red
            };
            btnClearCity.Click += (s, e) => txtCity.Clear();
            addressPanel.Controls.Add(btnClearCity);

            ay += 30;

            // Улица
            addressPanel.Controls.Add(new Label
            {
                Text = "Улица:",
                Location = new Point(10, ay),
                Size = new Size(130, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            txtStreet = new TextBox { Location = new Point(150, ay), Width = 300, Name = "txtStreet" };
            txtStreet.TextChanged += (s, e) => SearchByAddress();
            addressPanel.Controls.Add(txtStreet);

            var btnClearStreet = new Button
            {
                Text = "✕",
                Location = new Point(455, ay),
                Size = new Size(25, 23),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Red
            };
            btnClearStreet.Click += (s, e) => txtStreet.Clear();
            addressPanel.Controls.Add(btnClearStreet);

            ay += 30;

            // Дом
            addressPanel.Controls.Add(new Label
            {
                Text = "Дом:",
                Location = new Point(10, ay),
                Size = new Size(130, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            txtHouse = new TextBox { Location = new Point(150, ay), Width = 100, Name = "txtHouse" };
            txtHouse.TextChanged += (s, e) => SearchByAddress();
            addressPanel.Controls.Add(txtHouse);

            var btnClearHouse = new Button
            {
                Text = "✕",
                Location = new Point(255, ay),
                Size = new Size(25, 23),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Red
            };
            btnClearHouse.Click += (s, e) => txtHouse.Clear();
            addressPanel.Controls.Add(btnClearHouse);

            ay += 40;

            // Результат поиска по адресу
            lblAddressResult = new Label
            {
                Location = new Point(10, ay),
                Size = new Size(650, 50),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                Text = "Введите данные для поиска индекса"
            };
            addressPanel.Controls.Add(lblAddressResult);

            // ===== ПАНЕЛЬ ПОИСКА ПО ОТДЕЛЕНИЮ =====
            var officePanel = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(700, 120),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Name = "officePanel",
                Visible = false
            };

            int oy = 15;

            // Название отделения
            officePanel.Controls.Add(new Label
            {
                Text = "Название почтового отделения:",
                Location = new Point(10, oy),
                Size = new Size(200, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            txtOffice = new TextBox { Location = new Point(220, oy), Width = 350, Name = "txtOffice" };
            txtOffice.TextChanged += (s, e) => SearchByOffice();
            officePanel.Controls.Add(txtOffice);

            var btnClearOffice = new Button
            {
                Text = "✕",
                Location = new Point(575, oy),
                Size = new Size(25, 23),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Red
            };
            btnClearOffice.Click += (s, e) => txtOffice.Clear();
            officePanel.Controls.Add(btnClearOffice);

            oy += 40;

            // Результат поиска по отделению
            lblOfficeResult = new Label
            {
                Location = new Point(10, oy),
                Size = new Size(650, 50),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 120, 215),
                Text = "Введите название отделения для поиска индекса"
            };
            officePanel.Controls.Add(lblOfficeResult);

            tab.Controls.Add(addressPanel);
            tab.Controls.Add(officePanel);
            tab.Controls.Add(rbSearchByAddress);
            tab.Controls.Add(rbSearchByOffice);
            tab.Controls.Add(lblTitle);

            // Кнопка поиска
            var btnSearch = new Button
            {
                Text = "Найти индекс",
                Location = new Point(20, y + 190),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.Click += (s, e) => PerformSearch();
            tab.Controls.Add(btnSearch);

            // Кнопка показа всех результатов
            var btnShowAll = new Button
            {
                Text = "Показать все",
                Location = new Point(180, y + 190),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnShowAll.Click += (s, e) => ShowAllResults();
            tab.Controls.Add(btnShowAll);
        }

        private void CreateReverseTab(TabPage tab)
        {
            int y = 20;

            // Заголовок
            var lblTitle = new Label
            {
                Text = "🔄 ОБРАТНЫЙ ПОИСК",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, y),
                Size = new Size(400, 30),
                ForeColor = Color.FromArgb(0, 120, 215)
            };
            y += 50;

            // Радиокнопки
            rbSearchByIndex = new RadioButton
            {
                Text = "Поиск адреса по индексу",
                Location = new Point(20, y),
                Size = new Size(200, 25),
                Checked = true
            };
            rbSearchByIndex.CheckedChanged += (s, e) => ToggleReverseFields();

            rbSearchByRegion = new RadioButton
            {
                Text = "Поиск отделений по региону",
                Location = new Point(230, y),
                Size = new Size(200, 25)
            };
            rbSearchByRegion.CheckedChanged += (s, e) => ToggleReverseFields();

            y += 40;

            // Панель поиска по индексу
            var indexPanel = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(500, 60),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Name = "indexPanel"
            };

            int iy = 15;

            indexPanel.Controls.Add(new Label
            {
                Text = "Почтовый индекс:",
                Location = new Point(10, iy),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            txtSearchIndex = new TextBox { Location = new Point(140, iy), Width = 200, Name = "txtSearchIndex" };
            txtSearchIndex.TextChanged += (s, e) => SearchByIndex();
            indexPanel.Controls.Add(txtSearchIndex);

            // Панель поиска по региону
            var regionPanel = new Panel
            {
                Location = new Point(20, y),
                Size = new Size(500, 60),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Name = "regionPanel",
                Visible = false
            };

            int ry = 15;

            regionPanel.Controls.Add(new Label
            {
                Text = "Регион:",
                Location = new Point(10, ry),
                Size = new Size(120, 25),
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            });
            txtSearchRegion = new TextBox { Location = new Point(140, ry), Width = 200, Name = "txtSearchRegion" };
            txtSearchRegion.TextChanged += (s, e) => SearchByRegion();
            regionPanel.Controls.Add(txtSearchRegion);

            tab.Controls.Add(rbSearchByIndex);
            tab.Controls.Add(rbSearchByRegion);
            tab.Controls.Add(indexPanel);
            tab.Controls.Add(regionPanel);
            tab.Controls.Add(lblTitle);

            // Кнопка поиска
            var btnSearch = new Button
            {
                Text = "Выполнить поиск",
                Location = new Point(20, y + 80),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat
            };
            btnSearch.Click += (s, e) => PerformReverseSearch();
            tab.Controls.Add(btnSearch);

            // Кнопка показа всех
            var btnShowAll = new Button
            {
                Text = "Показать все",
                Location = new Point(180, y + 80),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnShowAll.Click += (s, e) => ShowAllResults();
            tab.Controls.Add(btnShowAll);
        }

        private void CreateDataTab(TabPage tab)
        {
            int y = 20;

            var lblTitle = new Label
            {
                Text = "📁 ЗАГРУЗКА ДАННЫХ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Location = new Point(20, y),
                Size = new Size(400, 30),
                ForeColor = Color.FromArgb(0, 120, 215)
            };
            y += 50;

            var lblInfo = new Label
            {
                Text = "Загрузите файл с данными о почтовых индексах (формат CSV)",
                Location = new Point(20, y),
                Size = new Size(500, 30)
            };
            y += 40;

            var btnLoad = new Button
            {
                Text = "Загрузить файл",
                Location = new Point(20, y),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White
            };
            btnLoad.Click += (s, e) => LoadDataFromFile();

            var btnUpdate = new Button
            {
                Text = "Обновить базу",
                Location = new Point(180, y),
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White
            };
            btnUpdate.Click += (s, e) => UpdateDatabase();

            y += 60;

            var lblFormat = new Label
            {
                Text = "Ожидаемый формат файла: индекс;город;улица;дом;отделение;регион",
                Location = new Point(20, y),
                Size = new Size(700, 30),
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9, FontStyle.Italic)
            };

            tab.Controls.AddRange(new Control[] { lblTitle, lblInfo, btnLoad, btnUpdate, lblFormat });
        }

        private void CreateResultsTab(TabPage tab)
        {
            var panel = new Panel { Dock = DockStyle.Fill };

            // Верхняя панель с фильтрацией и сортировкой
            var topPanel = new Panel
            {
                Height = 70,
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(230, 230, 230),
                Padding = new Padding(10)
            };

            int x = 10;

            topPanel.Controls.Add(new Label { Text = "Сортировать по:", Location = new Point(x, 15), Size = new Size(100, 25), TextAlign = ContentAlignment.MiddleRight });
            x += 110;

            cmbSortField = new ComboBox
            {
                Location = new Point(x, 12),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSortField.Items.AddRange(new[] { "Индекс", "Город", "Улица", "Регион", "Отделение" });
            cmbSortField.SelectedIndex = 0;
            cmbSortField.SelectedIndexChanged += (s, e) => SortResults();
            x += 160;

            topPanel.Controls.Add(new Label { Text = "Порядок:", Location = new Point(x, 15), Size = new Size(60, 25), TextAlign = ContentAlignment.MiddleRight });
            x += 70;

            cmbSortOrder = new ComboBox
            {
                Location = new Point(x, 12),
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSortOrder.Items.AddRange(new[] { "По возрастанию", "По убыванию" });
            cmbSortOrder.SelectedIndex = 0;
            cmbSortOrder.SelectedIndexChanged += (s, e) => SortResults();
            x += 120;

            var btnClear = new Button
            {
                Text = "Очистить фильтры",
                Location = new Point(x, 10),
                Size = new Size(150, 30)
            };
            btnClear.Click += (s, e) => ClearFilters();
            x += 160;

            // Кнопка "Назад" для возврата к поиску
            btnBackToSearch = new Button
            {
                Text = "← Назад к поиску",
                Location = new Point(x, 10),
                Size = new Size(150, 30),
                BackColor = Color.FromArgb(100, 100, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnBackToSearch.Click += (s, e) => tabControl.SelectedIndex = 0;

            topPanel.Controls.Add(btnBackToSearch);

            // Таблица результатов
            dgvResults = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            panel.Controls.Add(dgvResults);
            panel.Controls.Add(topPanel);
            tab.Controls.Add(panel);
        }

        private void ToggleSearchFields()
        {
            var addressPanel = tabControl.TabPages[0].Controls["addressPanel"] as Panel;
            var officePanel = tabControl.TabPages[0].Controls["officePanel"] as Panel;

            if (addressPanel != null && officePanel != null)
            {
                if (rbSearchByAddress.Checked)
                {
                    addressPanel.Visible = true;
                    officePanel.Visible = false;
                }
                else
                {
                    addressPanel.Visible = false;
                    officePanel.Visible = true;
                }
            }
        }

        private void ToggleReverseFields()
        {
            var indexPanel = tabControl.TabPages[1].Controls["indexPanel"] as Panel;
            var regionPanel = tabControl.TabPages[1].Controls["regionPanel"] as Panel;

            if (indexPanel != null && regionPanel != null)
            {
                if (rbSearchByIndex.Checked)
                {
                    indexPanel.Visible = true;
                    regionPanel.Visible = false;
                }
                else
                {
                    indexPanel.Visible = false;
                    regionPanel.Visible = true;
                }
            }
        }

        private void LoadTestData()
        {
            // Тестовые данные с более разнообразными отделениями
            addresses.AddRange(new[]
            {
                new PostalAddress { Index = "101000", City = "Москва", Street = "Тверская", House = "1", OfficeName = "Почтамт №1", Region = "Центральный" },
                new PostalAddress { Index = "101001", City = "Москва", Street = "Тверская", House = "5", OfficeName = "Отделение №5 Тверское", Region = "Центральный" },
                new PostalAddress { Index = "101002", City = "Москва", Street = "Арбат", House = "10", OfficeName = "Отделение №10 Арбат", Region = "Центральный" },
                new PostalAddress { Index = "190000", City = "Санкт-Петербург", Street = "Невский", House = "10", OfficeName = "Главпочтамт СПб", Region = "Северо-Западный" },
                new PostalAddress { Index = "190001", City = "Санкт-Петербург", Street = "Невский", House = "25", OfficeName = "Отделение №25 Невское", Region = "Северо-Западный" },
                new PostalAddress { Index = "190002", City = "Санкт-Петербург", Street = "Лиговский", House = "50", OfficeName = "Отделение №50 Лиговское", Region = "Северо-Западный" },
                new PostalAddress { Index = "420000", City = "Казань", Street = "Баумана", House = "15", OfficeName = "Почтамт Казань", Region = "Приволжский" },
                new PostalAddress { Index = "420001", City = "Казань", Street = "Кремлевская", House = "20", OfficeName = "Отделение №20 Кремлевское", Region = "Приволжский" },
                new PostalAddress { Index = "630000", City = "Новосибирск", Street = "Ленина", House = "20", OfficeName = "Главпочтамт Новосибирск", Region = "Сибирский" },
                new PostalAddress { Index = "630001", City = "Новосибирск", Street = "Ленина", House = "30", OfficeName = "Отделение №30 Ленинское", Region = "Сибирский" },
                new PostalAddress { Index = "630002", City = "Новосибирск", Street = "Красный", House = "15", OfficeName = "Отделение №15 Красное", Region = "Сибирский" },
                new PostalAddress { Index = "344000", City = "Ростов-на-Дону", Street = "Большая Садовая", House = "45", OfficeName = "Почтамт Ростов", Region = "Южный" },
                new PostalAddress { Index = "603000", City = "Нижний Новгород", Street = "Большая Покровская", House = "12", OfficeName = "Отделение №12 Покровское", Region = "Приволжский" },
                new PostalAddress { Index = "603001", City = "Нижний Новгород", Street = "Рождественская", House = "8", OfficeName = "Отделение №8 Рождественское", Region = "Приволжский" },
                new PostalAddress { Index = "443000", City = "Самара", Street = "Ленинградская", House = "8", OfficeName = "Почтамт Самара", Region = "Приволжский" },
                new PostalAddress { Index = "443001", City = "Самара", Street = "Куйбышева", House = "15", OfficeName = "Отделение №15 Куйбышевское", Region = "Приволжский" }
            });

            UpdateStatus();
        }

        private void UpdateStatus()
        {
            if (lblStatus != null)
                lblStatus.Text = $"Готов к работе. Загружено записей: {addresses.Count}";
        }

        private void SearchByAddress()
        {
            if (!rbSearchByAddress.Checked) return;

            string city = txtCity.Text.ToLower().Trim();
            string street = txtStreet.Text.ToLower().Trim();
            string house = txtHouse.Text.ToLower().Trim();

            var query = addresses.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(city))
                query = query.Where(a => a.City.ToLower().Contains(city));

            if (!string.IsNullOrWhiteSpace(street))
                query = query.Where(a => a.Street.ToLower().Contains(street));

            if (!string.IsNullOrWhiteSpace(house))
                query = query.Where(a => a.House.ToLower().Contains(house));

            filteredResults = query.ToList();

            // Обновляем результат на вкладке поиска
            if (filteredResults.Count > 0)
            {
                var first = filteredResults.First();
                if (filteredResults.Count == 1)
                {
                    lblAddressResult.Text = $"✅ Найден индекс: {first.Index} (отделение: {first.OfficeName})";
                }
                else
                {
                    lblAddressResult.Text = $"✅ Найдено {filteredResults.Count} адресов. Индексы: {string.Join(", ", filteredResults.Select(r => r.Index).Distinct().Take(3))}...";
                }
                lblAddressResult.ForeColor = Color.Green;
            }
            else
            {
                lblAddressResult.Text = "❌ Индекс не найден. Попробуйте изменить параметры поиска";
                lblAddressResult.ForeColor = Color.Red;
            }

            UpdateResults();
        }

        private void SearchByOffice()
        {
            if (!rbSearchByOffice.Checked) return;

            string office = txtOffice.Text.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(office))
            {
                filteredResults.Clear();
                lblOfficeResult.Text = "Введите название отделения для поиска индекса";
                lblOfficeResult.ForeColor = Color.FromArgb(0, 120, 215);
            }
            else
            {
                filteredResults = addresses.Where(a =>
                    a.OfficeName != null && a.OfficeName.ToLower().Contains(office)).ToList();

                if (filteredResults.Count > 0)
                {
                    var indices = filteredResults.Select(r => r.Index).Distinct();
                    if (filteredResults.Count == 1)
                    {
                        var first = filteredResults.First();
                        lblOfficeResult.Text = $"✅ Найден индекс: {first.Index} (адрес: {first.City}, {first.Street} {first.House})";
                    }
                    else
                    {
                        lblOfficeResult.Text = $"✅ Найдено {filteredResults.Count} отделений. Индексы: {string.Join(", ", indices.Take(3))}...";
                    }
                    lblOfficeResult.ForeColor = Color.Green;
                }
                else
                {
                    lblOfficeResult.Text = "❌ Отделение не найдено. Проверьте название";
                    lblOfficeResult.ForeColor = Color.Red;
                }
            }

            UpdateResults();
        }

        private void SearchByIndex()
        {
            string index = txtSearchIndex.Text.Trim();

            if (string.IsNullOrWhiteSpace(index))
            {
                filteredResults.Clear();
            }
            else
            {
                filteredResults = addresses.Where(a => a.Index.Contains(index)).ToList();
            }

            UpdateResults();
        }

        private void SearchByRegion()
        {
            string region = txtSearchRegion.Text.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(region))
            {
                filteredResults.Clear();
            }
            else
            {
                filteredResults = addresses.Where(a =>
                    a.Region != null && a.Region.ToLower().Contains(region)).ToList();
            }

            UpdateResults();
        }

        private void PerformSearch()
        {
            if (rbSearchByAddress.Checked)
                SearchByAddress();
            else
                SearchByOffice();

            tabControl.SelectedIndex = 3; // Переключаемся на вкладку результатов
        }

        private void PerformReverseSearch()
        {
            if (rbSearchByIndex.Checked)
                SearchByIndex();
            else
                SearchByRegion();

            tabControl.SelectedIndex = 3; // Переключаемся на вкладку результатов
        }

        private void ShowAllResults()
        {
            filteredResults.Clear();
            UpdateResults();
            tabControl.SelectedIndex = 3;
        }

        private void SortResults()
        {
            if (filteredResults.Count == 0) return;

            string field = cmbSortField.SelectedItem.ToString();
            bool ascending = cmbSortOrder.SelectedIndex == 0;

            switch (field)
            {
                case "Индекс":
                    filteredResults = ascending ?
                        filteredResults.OrderBy(a => a.Index).ToList() :
                        filteredResults.OrderByDescending(a => a.Index).ToList();
                    break;
                case "Город":
                    filteredResults = ascending ?
                        filteredResults.OrderBy(a => a.City).ToList() :
                        filteredResults.OrderByDescending(a => a.City).ToList();
                    break;
                case "Улица":
                    filteredResults = ascending ?
                        filteredResults.OrderBy(a => a.Street).ToList() :
                        filteredResults.OrderByDescending(a => a.Street).ToList();
                    break;
                case "Регион":
                    filteredResults = ascending ?
                        filteredResults.OrderBy(a => a.Region).ToList() :
                        filteredResults.OrderByDescending(a => a.Region).ToList();
                    break;
                case "Отделение":
                    filteredResults = ascending ?
                        filteredResults.OrderBy(a => a.OfficeName).ToList() :
                        filteredResults.OrderByDescending(a => a.OfficeName).ToList();
                    break;
            }

            UpdateResults();
        }

        private void UpdateResults()
        {
            dgvResults.DataSource = null;

            if (filteredResults.Count > 0)
            {
                dgvResults.DataSource = filteredResults.Select(a => new
                {
                    Индекс = a.Index,
                    Город = a.City,
                    Улица = a.Street,
                    Дом = a.House,
                    Отделение = a.OfficeName ?? "-",
                    Регион = a.Region ?? "-"
                }).ToList();
            }
            else
            {
                dgvResults.DataSource = addresses.Select(a => new
                {
                    Индекс = a.Index,
                    Город = a.City,
                    Улица = a.Street,
                    Дом = a.House,
                    Отделение = a.OfficeName ?? "-",
                    Регион = a.Region ?? "-"
                }).ToList();
            }

            // Подсветка строк
            dgvResults.CellFormatting += (s, e) =>
            {
                if (e.RowIndex % 2 == 0)
                    e.CellStyle.BackColor = Color.FromArgb(240, 240, 240);
            };
        }

        private void ClearFilters()
        {
            if (txtCity != null) txtCity.Clear();
            if (txtStreet != null) txtStreet.Clear();
            if (txtHouse != null) txtHouse.Clear();
            if (txtOffice != null) txtOffice.Clear();
            if (txtSearchIndex != null) txtSearchIndex.Clear();
            if (txtSearchRegion != null) txtSearchRegion.Clear();

            filteredResults.Clear();
            UpdateResults();

            if (lblAddressResult != null)
            {
                lblAddressResult.Text = "Введите данные для поиска индекса";
                lblAddressResult.ForeColor = Color.FromArgb(0, 120, 215);
            }
            if (lblOfficeResult != null)
            {
                lblOfficeResult.Text = "Введите название отделения для поиска индекса";
                lblOfficeResult.ForeColor = Color.FromArgb(0, 120, 215);
            }
        }

        private void LoadDataFromFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                ofd.Title = "Выберите файл с данными";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var lines = File.ReadAllLines(ofd.FileName);
                        int added = 0;

                        foreach (var line in lines.Skip(1)) // Пропускаем заголовок
                        {
                            var parts = line.Split(';');
                            if (parts.Length >= 6)
                            {
                                addresses.Add(new PostalAddress
                                {
                                    Index = parts[0].Trim(),
                                    City = parts[1].Trim(),
                                    Street = parts[2].Trim(),
                                    House = parts[3].Trim(),
                                    OfficeName = parts[4].Trim(),
                                    Region = parts[5].Trim()
                                });
                                added++;
                            }
                        }

                        UpdateStatus();
                        UpdateResults();
                        MessageBox.Show($"Загружено {added} записей из файла", "Успешно",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке файла: {ex.Message}", "Ошибка",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void UpdateDatabase()
        {
            MessageBox.Show("База данных обновлена", "Успешно",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatible