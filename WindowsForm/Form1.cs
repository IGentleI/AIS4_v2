using Planeta.Logic;
using Planeta.Model;
using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsForm
{
    public partial class Form1 : Form
    {
        private PlanetLogic planetLogic;
        private string connectionString = "Data Source=VANYA\\SQLEXPRESS;Initial Catalog=PlanetsDB;Integrated Security=True;Trusted_Connection=true;";

        public Form1()
        {
            InitializeComponent();

            // Инициализируем PlanetLogic с репозиторием
            var repository = new DapperRepository<Planet>(connectionString, "Planet");
            planetLogic = new PlanetLogic(repository);

            SetupDataGridView();
            LoadFromDatabase();

            // Подписываемся на события изменения полей ввода
            txtName.TextChanged += OnFieldChanged;
            txtMass.TextChanged += OnFieldChanged;
            txtDistance.TextChanged += OnFieldChanged;
            txtPlanetType.TextChanged += OnFieldChanged;
            chkHasAtmosphere.CheckedChanged += OnFieldChanged;
        }

        /// <summary>
        /// Обработчик события загрузки формы
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Дополнительная инициализация при загрузке формы, если нужна
            LoadFromDatabase();
        }

        /// <summary>
        /// Сохраняет изменения при изменении любого поля ввода
        /// </summary>
        private void OnFieldChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtId.Text))
            {
                SaveCurrentPlanetToDatabase();
            }
        }

        /// <summary>
        /// Загружает данные из базы данных и отображает их в таблице
        /// </summary>
        private void LoadFromDatabase()
        {
            try
            {
                var planets = planetLogic.GetAllPlanets();
                dataGridViewPlanets.Rows.Clear();

                foreach (var planet in planets)
                {
                    dataGridViewPlanets.Rows.Add(
                        planet.Id,
                        planet.Name,
                        planet.PlanetType,
                        planet.Mass,
                        planet.DistanceFromSun,
                        planet.HasAtmosphere ? "Да" : "Нет"
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки из БД: " + ex.Message);
            }
        }

        /// <summary>
        /// Сохраняет текущую планету из полей ввода в базу данных
        /// </summary>
        private void SaveCurrentPlanetToDatabase()
        {
            if (string.IsNullOrEmpty(txtId.Text)) return;

            try
            {
                int id = int.Parse(txtId.Text);
                string name = txtName.Text;
                decimal mass = decimal.Parse(txtMass.Text);
                decimal distance = decimal.Parse(txtDistance.Text);
                bool hasAtmosphere = chkHasAtmosphere.Checked;
                string planetType = txtPlanetType.Text;

                // Используем бизнес-логику для обновления
                if (planetLogic.UpdatePlanet(id, name, mass, distance, hasAtmosphere, planetType))
                {
                    // Обновляем таблицу чтобы показать изменения
                    LoadFromDatabase();
                }
                else
                {
                    MessageBox.Show("Ошибка при обновлении планеты");
                }
            }
            catch (Exception ex)
            {
                // Игнорируем ошибки при вводе (когда поля еще не полностью заполнены)
                if (!(ex is FormatException))
                {
                    MessageBox.Show("Ошибка сохранения в БД: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Настраивает колонки DataGridView для отображения планет
        /// </summary>
        private void SetupDataGridView()
        {
            dataGridViewPlanets.Columns.Clear();

            dataGridViewPlanets.Columns.Add("ID", "ID");
            dataGridViewPlanets.Columns.Add("Name", "Название");
            dataGridViewPlanets.Columns.Add("Type", "Тип");
            dataGridViewPlanets.Columns.Add("Mass", "Масса");
            dataGridViewPlanets.Columns.Add("Distance", "Расстояние");
            dataGridViewPlanets.Columns.Add("Atmosphere", "Атмосфера");

            dataGridViewPlanets.Columns["ID"].Width = 50;
            dataGridViewPlanets.Columns["Name"].Width = 100;
            dataGridViewPlanets.Columns["Type"].Width = 120;
            dataGridViewPlanets.Columns["Mass"].Width = 80;
            dataGridViewPlanets.Columns["Distance"].Width = 90;
            dataGridViewPlanets.Columns["Atmosphere"].Width = 80;
        }

        /// <summary>
        /// Отображает все планеты в таблице
        /// </summary>
        private void ShowAllPlanets()
        {
            LoadFromDatabase();
        }

        /// <summary>
        /// Обработчик кнопки для отображения всех планет
        /// </summary>
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            ShowAllPlanets();
        }

        /// <summary>
        /// Обработчик кнопки для добавления новой планеты
        /// </summary>
        private void btnAddPlanet_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                decimal mass = decimal.Parse(txtMass.Text);
                decimal distance = decimal.Parse(txtDistance.Text);
                bool hasAtmosphere = chkHasAtmosphere.Checked;
                string planetType = txtPlanetType.Text;

                if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(planetType))
                {
                    MessageBox.Show("Имя и тип планеты не могут быть пустыми!");
                    return;
                }

                // Используем бизнес-логику для создания планеты
                var planet = planetLogic.CreatePlanet(name, mass, distance, hasAtmosphere, planetType);

                MessageBox.Show($"Планета {name} добавлена! ID: {planet.Id}");
                ClearInputFields();
                LoadFromDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        /// <summary>
        /// Обработчик кнопки для обновления планеты
        /// </summary>
        private void btnUpdatePlanet_Click(object sender, EventArgs e)
        {
            SaveCurrentPlanetToDatabase();
            MessageBox.Show("Изменения сохранены в БД!");
        }

        /// <summary>
        /// Обработчик кнопки для удаления планеты
        /// </summary>
        private void btnDeletePlanet_Click(object sender, EventArgs e)
        {
            if (dataGridViewPlanets.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewPlanets.SelectedRows[0];
                int id = Convert.ToInt32(selectedRow.Cells[0].Value);
                string name = selectedRow.Cells[1].Value.ToString();

                var result = MessageBox.Show($"Удалить планету '{name}'?", "Подтверждение", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // Используем бизнес-логику для удаления
                        if (planetLogic.DeletePlanet(id))
                        {
                            MessageBox.Show("Планета удалена из БД!");
                            ClearInputFields();
                            LoadFromDatabase();
                        }
                        else
                        {
                            MessageBox.Show("Планета не найдена!");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка удаления: " + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Обработчик события изменения выбора в таблице планет
        /// </summary>
        private void dataGridViewPlanets_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewPlanets.SelectedRows.Count > 0)
            {
                var selectedRow = dataGridViewPlanets.SelectedRows[0];

                txtId.Text = selectedRow.Cells[0].Value?.ToString() ?? "";
                txtName.Text = selectedRow.Cells[1].Value?.ToString() ?? "";
                txtPlanetType.Text = selectedRow.Cells[2].Value?.ToString() ?? "";
                txtMass.Text = selectedRow.Cells[3].Value?.ToString() ?? "";
                txtDistance.Text = selectedRow.Cells[4].Value?.ToString() ?? "";
                chkHasAtmosphere.Checked = selectedRow.Cells[5].Value?.ToString() == "Да";
            }
        }

        /// <summary>
        /// Очищает поля ввода
        /// </summary>
        private void ClearInputFields()
        {
            txtId.Clear();
            txtName.Clear();
            txtMass.Clear();
            txtDistance.Clear();
            txtPlanetType.Clear();
            chkHasAtmosphere.Checked = false;
        }

        /// <summary>
        /// Обработчик кнопки для поиска планеты по ID
        /// </summary>
        private void btnFindById_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id))
            {
                try
                {
                    var planet = planetLogic.GetPlanet(id);
                    dataGridViewPlanets.Rows.Clear();

                    if (planet != null)
                    {
                        dataGridViewPlanets.Rows.Add(
                            planet.Id,
                            planet.Name,
                            planet.PlanetType,
                            planet.Mass,
                            planet.DistanceFromSun,
                            planet.HasAtmosphere ? "Да" : "Нет"
                        );
                    }
                    else
                    {
                        MessageBox.Show("Планета не найдена!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка поиска: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Обработчик кнопки для группировки планет по типу
        /// </summary>
        private void btnGroupByType_Click(object sender, EventArgs e)
        {
            try
            {
                var groupedPlanets = planetLogic.GroupPlanetsByType();
                dataGridViewPlanets.Rows.Clear();

                foreach (var group in groupedPlanets)
                {
                    // Добавляем заголовок группы
                    int headerRowIndex = dataGridViewPlanets.Rows.Add();
                    dataGridViewPlanets.Rows[headerRowIndex].Cells[1].Value = $"=== {group.Key} ===";
                    dataGridViewPlanets.Rows[headerRowIndex].DefaultCellStyle.Font = new System.Drawing.Font(
                        dataGridViewPlanets.Font, System.Drawing.FontStyle.Bold);
                    dataGridViewPlanets.Rows[headerRowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.LightGray;

                    // Добавляем планеты в группы
                    foreach (var planet in group.Value)
                    {
                        dataGridViewPlanets.Rows.Add(
                            planet.Id,
                            planet.Name,
                            planet.PlanetType,
                            planet.Mass,
                            planet.DistanceFromSun,
                            planet.HasAtmosphere ? "Да" : "Нет"
                        );
                    }

                    // Пустая строка для разделения
                    dataGridViewPlanets.Rows.Add();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при группировке: " + ex.Message);
            }
        }

        /// <summary>
        /// Обработчик кнопки для поиска планет с атмосферой в диапазоне расстояний
        /// </summary>
        private void btnAtmosphereInRange_Click(object sender, EventArgs e)
        {
            try
            {
                decimal minDistance = decimal.Parse(txtMinDistance.Text);
                decimal maxDistance = decimal.Parse(txtMaxDistance.Text);

                var planetsInRange = planetLogic.GetPlanetsWithAtmosphereInRange(minDistance, maxDistance);
                dataGridViewPlanets.Rows.Clear();

                foreach (var planet in planetsInRange)
                {
                    dataGridViewPlanets.Rows.Add(
                        planet.Id,
                        planet.Name,
                        planet.PlanetType,
                        planet.Mass,
                        planet.DistanceFromSun,
                        planet.HasAtmosphere ? "Да" : "Нет"
                    );
                }

                if (dataGridViewPlanets.Rows.Count == 0)
                {
                    MessageBox.Show("Планеты с атмосферой в указанном диапазоне не найдены!");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Проверьте правильность ввода числовых значений!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при поиске: " + ex.Message);
            }
        }

        /// <summary>
        /// Обработчик кнопки для поиска планет по названию
        /// </summary>
        private void btnSearchByName_Click(object sender, EventArgs e)
        {
            string searchTerm = txtSearchName.Text;
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                try
                {
                    var foundPlanets = planetLogic.SearchPlanetsByName(searchTerm);
                    dataGridViewPlanets.Rows.Clear();

                    foreach (var planet in foundPlanets)
                    {
                        dataGridViewPlanets.Rows.Add(
                            planet.Id,
                            planet.Name,
                            planet.PlanetType,
                            planet.Mass,
                            planet.DistanceFromSun,
                            planet.HasAtmosphere ? "Да" : "Нет"
                        );
                    }

                    if (dataGridViewPlanets.Rows.Count == 0)
                    {
                        MessageBox.Show("Планеты с указанным именем не найдены!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при поиске: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Введите имя для поиска!");
            }
        }

        /// <summary>
        /// Обработчик события клика по ячейке таблицы
        /// </summary>
        private void dataGridViewPlanets_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Может быть использован для дополнительной обработки кликов по ячейкам
        }
    }
}