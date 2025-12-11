namespace WindowsForm
{
    partial class Form1
    {
        /// <summary>
        /// Переменная конструктора для управления компонентами
        /// Содержит ссылки на все элементы управления
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождает все используемые ресурсы
        /// Удаляет все компоненты формы при ее закрытии.
        /// </summary>
        /// <param name="disposing">true - если необходимо освободить управляемые ресурсы; false - если освобождаются только неуправляемые ресурсы</param>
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
        /// Метод инициализации компонентов формы.
        /// Создает и настраивает все элементы управления интерфейса пользователя.
        /// Этот метод генерируется автоматически конструктором форм Windows Forms.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnAddPlanet = new System.Windows.Forms.Button();
            this.btnUpdatePlanet = new System.Windows.Forms.Button();
            this.btnDeletePlanet = new System.Windows.Forms.Button();
            this.btnGroupByType = new System.Windows.Forms.Button();
            this.btnAtmosphereInRange = new System.Windows.Forms.Button();
            this.btnSearchByName = new System.Windows.Forms.Button();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtMass = new System.Windows.Forms.TextBox();
            this.txtDistance = new System.Windows.Forms.TextBox();
            this.txtPlanetType = new System.Windows.Forms.TextBox();
            this.chkHasAtmosphere = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtMinDistance = new System.Windows.Forms.TextBox();
            this.txtMaxDistance = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtSearchName = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.dataGridViewPlanets = new System.Windows.Forms.DataGridView();
            this.txtId = new System.Windows.Forms.TextBox();
            this.btnFindById = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPlanets)).BeginInit();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnShowAll
            // 
            this.btnShowAll.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnShowAll.Location = new System.Drawing.Point(294, 248);
            this.btnShowAll.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(167, 40);
            this.btnShowAll.TabIndex = 1;
            this.btnShowAll.Text = "Показать все планеты";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnAddPlanet
            // 
            this.btnAddPlanet.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnAddPlanet.Location = new System.Drawing.Point(6, 170);
            this.btnAddPlanet.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnAddPlanet.Name = "btnAddPlanet";
            this.btnAddPlanet.Size = new System.Drawing.Size(121, 30);
            this.btnAddPlanet.TabIndex = 2;
            this.btnAddPlanet.Text = "Добавить планету";
            this.btnAddPlanet.UseVisualStyleBackColor = true;
            this.btnAddPlanet.Click += new System.EventHandler(this.btnAddPlanet_Click);
            // 
            // btnUpdatePlanet
            // 
            this.btnUpdatePlanet.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnUpdatePlanet.Location = new System.Drawing.Point(134, 170);
            this.btnUpdatePlanet.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnUpdatePlanet.Name = "btnUpdatePlanet";
            this.btnUpdatePlanet.Size = new System.Drawing.Size(126, 30);
            this.btnUpdatePlanet.TabIndex = 3;
            this.btnUpdatePlanet.Text = "Изменить планету";
            this.btnUpdatePlanet.UseVisualStyleBackColor = true;
            this.btnUpdatePlanet.Click += new System.EventHandler(this.btnUpdatePlanet_Click);
            // 
            // btnDeletePlanet
            // 
            this.btnDeletePlanet.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnDeletePlanet.Location = new System.Drawing.Point(495, 248);
            this.btnDeletePlanet.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnDeletePlanet.Name = "btnDeletePlanet";
            this.btnDeletePlanet.Size = new System.Drawing.Size(167, 40);
            this.btnDeletePlanet.TabIndex = 4;
            this.btnDeletePlanet.Text = "Удалить планету";
            this.btnDeletePlanet.UseVisualStyleBackColor = true;
            this.btnDeletePlanet.Click += new System.EventHandler(this.btnDeletePlanet_Click);
            // 
            // btnGroupByType
            // 
            this.btnGroupByType.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnGroupByType.Location = new System.Drawing.Point(691, 248);
            this.btnGroupByType.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnGroupByType.Name = "btnGroupByType";
            this.btnGroupByType.Size = new System.Drawing.Size(167, 40);
            this.btnGroupByType.TabIndex = 6;
            this.btnGroupByType.Text = "Группировать по типам";
            this.btnGroupByType.UseVisualStyleBackColor = true;
            this.btnGroupByType.Click += new System.EventHandler(this.btnGroupByType_Click);
            // 
            // btnAtmosphereInRange
            // 
            this.btnAtmosphereInRange.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnAtmosphereInRange.Location = new System.Drawing.Point(32, 19);
            this.btnAtmosphereInRange.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnAtmosphereInRange.Name = "btnAtmosphereInRange";
            this.btnAtmosphereInRange.Size = new System.Drawing.Size(179, 30);
            this.btnAtmosphereInRange.TabIndex = 7;
            this.btnAtmosphereInRange.Text = "Поиск";
            this.btnAtmosphereInRange.UseVisualStyleBackColor = true;
            this.btnAtmosphereInRange.Click += new System.EventHandler(this.btnAtmosphereInRange_Click);
            // 
            // btnSearchByName
            // 
            this.btnSearchByName.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnSearchByName.Location = new System.Drawing.Point(17, 18);
            this.btnSearchByName.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnSearchByName.Name = "btnSearchByName";
            this.btnSearchByName.Size = new System.Drawing.Size(89, 30);
            this.btnSearchByName.TabIndex = 8;
            this.btnSearchByName.Text = "Поиск";
            this.btnSearchByName.UseVisualStyleBackColor = true;
            this.btnSearchByName.Click += new System.EventHandler(this.btnSearchByName_Click);
            // 
            // txtName
            // 
            this.txtName.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtName.Location = new System.Drawing.Point(111, 30);
            this.txtName.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(121, 21);
            this.txtName.TabIndex = 10;
            // 
            // txtMass
            // 
            this.txtMass.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtMass.Location = new System.Drawing.Point(111, 55);
            this.txtMass.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.txtMass.Name = "txtMass";
            this.txtMass.Size = new System.Drawing.Size(121, 21);
            this.txtMass.TabIndex = 11;
            // 
            // txtDistance
            // 
            this.txtDistance.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtDistance.Location = new System.Drawing.Point(111, 79);
            this.txtDistance.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.txtDistance.Name = "txtDistance";
            this.txtDistance.Size = new System.Drawing.Size(121, 21);
            this.txtDistance.TabIndex = 12;
            // 
            // txtPlanetType
            // 
            this.txtPlanetType.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtPlanetType.Location = new System.Drawing.Point(111, 103);
            this.txtPlanetType.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.txtPlanetType.Name = "txtPlanetType";
            this.txtPlanetType.Size = new System.Drawing.Size(121, 21);
            this.txtPlanetType.TabIndex = 13;
            // 
            // chkHasAtmosphere
            // 
            this.chkHasAtmosphere.AutoSize = true;
            this.chkHasAtmosphere.Cursor = System.Windows.Forms.Cursors.Default;
            this.chkHasAtmosphere.Location = new System.Drawing.Point(111, 129);
            this.chkHasAtmosphere.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.chkHasAtmosphere.Name = "chkHasAtmosphere";
            this.chkHasAtmosphere.Size = new System.Drawing.Size(15, 14);
            this.chkHasAtmosphere.TabIndex = 14;
            this.chkHasAtmosphere.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.label2.Location = new System.Drawing.Point(9, 32);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 14);
            this.label2.TabIndex = 16;
            this.label2.Text = "Имя:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.label3.Location = new System.Drawing.Point(9, 57);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 14);
            this.label3.TabIndex = 17;
            this.label3.Text = "Масса:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Cursor = System.Windows.Forms.Cursors.Default;
            this.label4.Location = new System.Drawing.Point(9, 82);
            this.label4.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 14);
            this.label4.TabIndex = 18;
            this.label4.Text = "Расстояние:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Cursor = System.Windows.Forms.Cursors.Default;
            this.label5.Location = new System.Drawing.Point(9, 106);
            this.label5.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 14);
            this.label5.TabIndex = 19;
            this.label5.Text = "Тип:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Cursor = System.Windows.Forms.Cursors.Default;
            this.label6.Location = new System.Drawing.Point(9, 129);
            this.label6.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 14);
            this.label6.TabIndex = 20;
            this.label6.Text = "Атмосфера:";
            // 
            // txtMinDistance
            // 
            this.txtMinDistance.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtMinDistance.Location = new System.Drawing.Point(74, 54);
            this.txtMinDistance.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.txtMinDistance.Name = "txtMinDistance";
            this.txtMinDistance.Size = new System.Drawing.Size(95, 21);
            this.txtMinDistance.TabIndex = 21;
            this.txtMinDistance.Text = "0";
            // 
            // txtMaxDistance
            // 
            this.txtMaxDistance.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtMaxDistance.Location = new System.Drawing.Point(74, 79);
            this.txtMaxDistance.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.txtMaxDistance.Name = "txtMaxDistance";
            this.txtMaxDistance.Size = new System.Drawing.Size(95, 21);
            this.txtMaxDistance.TabIndex = 22;
            this.txtMaxDistance.Text = "10";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Cursor = System.Windows.Forms.Cursors.Default;
            this.label8.Location = new System.Drawing.Point(43, 56);
            this.label8.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(23, 14);
            this.label8.TabIndex = 24;
            this.label8.Text = "От:";
            // 
            // txtSearchName
            // 
            this.txtSearchName.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtSearchName.Location = new System.Drawing.Point(17, 54);
            this.txtSearchName.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.txtSearchName.Name = "txtSearchName";
            this.txtSearchName.Size = new System.Drawing.Size(89, 21);
            this.txtSearchName.TabIndex = 25;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtMass);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtDistance);
            this.groupBox1.Controls.Add(this.btnUpdatePlanet);
            this.groupBox1.Controls.Add(this.chkHasAtmosphere);
            this.groupBox1.Controls.Add(this.txtPlanetType);
            this.groupBox1.Controls.Add(this.btnAddPlanet);
            this.groupBox1.Cursor = System.Windows.Forms.Cursors.Default;
            this.groupBox1.Location = new System.Drawing.Point(14, 22);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.groupBox1.Size = new System.Drawing.Size(270, 215);
            this.groupBox1.TabIndex = 27;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Добавление/Изменение планеты";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.btnAtmosphereInRange);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.txtMinDistance);
            this.groupBox2.Controls.Add(this.txtMaxDistance);
            this.groupBox2.Cursor = System.Windows.Forms.Cursors.Default;
            this.groupBox2.Location = new System.Drawing.Point(880, 33);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.groupBox2.Size = new System.Drawing.Size(258, 107);
            this.groupBox2.TabIndex = 28;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Поиск по атмосфере и расстоянию";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Cursor = System.Windows.Forms.Cursors.Default;
            this.label10.Location = new System.Drawing.Point(42, 82);
            this.label10.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(25, 14);
            this.label10.TabIndex = 25;
            this.label10.Text = "До:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnSearchByName);
            this.groupBox3.Controls.Add(this.txtSearchName);
            this.groupBox3.Cursor = System.Windows.Forms.Cursors.Default;
            this.groupBox3.Location = new System.Drawing.Point(1014, 149);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.groupBox3.Size = new System.Drawing.Size(124, 86);
            this.groupBox3.TabIndex = 29;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Поиск по имени";
            // 
            // dataGridViewPlanets
            // 
            this.dataGridViewPlanets.AllowUserToAddRows = false;
            this.dataGridViewPlanets.AllowUserToDeleteRows = false;
            this.dataGridViewPlanets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewPlanets.Cursor = System.Windows.Forms.Cursors.Default;
            this.dataGridViewPlanets.Location = new System.Drawing.Point(294, 22);
            this.dataGridViewPlanets.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.dataGridViewPlanets.Name = "dataGridViewPlanets";
            this.dataGridViewPlanets.ReadOnly = true;
            this.dataGridViewPlanets.Size = new System.Drawing.Size(564, 211);
            this.dataGridViewPlanets.TabIndex = 30;
            this.dataGridViewPlanets.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewPlanets_CellContentClick);
            this.dataGridViewPlanets.SelectionChanged += new System.EventHandler(this.dataGridViewPlanets_SelectionChanged);
            // 
            // txtId
            // 
            this.txtId.Cursor = System.Windows.Forms.Cursors.Default;
            this.txtId.Location = new System.Drawing.Point(17, 54);
            this.txtId.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(89, 21);
            this.txtId.TabIndex = 9;
            // 
            // btnFindById
            // 
            this.btnFindById.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnFindById.Location = new System.Drawing.Point(17, 18);
            this.btnFindById.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.btnFindById.Name = "btnFindById";
            this.btnFindById.Size = new System.Drawing.Size(89, 30);
            this.btnFindById.TabIndex = 5;
            this.btnFindById.Text = "Поиск";
            this.btnFindById.UseVisualStyleBackColor = true;
            this.btnFindById.Click += new System.EventHandler(this.btnFindById_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.btnFindById);
            this.groupBox4.Controls.Add(this.txtId);
            this.groupBox4.Cursor = System.Windows.Forms.Cursors.Default;
            this.groupBox4.Location = new System.Drawing.Point(880, 149);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.groupBox4.Size = new System.Drawing.Size(124, 86);
            this.groupBox4.TabIndex = 31;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Поиск по ID";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1151, 299);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.dataGridViewPlanets);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnGroupByType);
            this.Controls.Add(this.btnDeletePlanet);
            this.Controls.Add(this.btnShowAll);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Font = new System.Drawing.Font("Calisto MT", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(5, 2, 5, 2);
            this.Name = "Form1";
            this.Text = "СИСТЕМА УПРАВЛЕНИЯ ПЛАНЕТАМИ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPlanets)).EndInit();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnAddPlanet;
        private System.Windows.Forms.Button btnUpdatePlanet;
        private System.Windows.Forms.Button btnDeletePlanet;
        private System.Windows.Forms.Button btnGroupByType;
        private System.Windows.Forms.Button btnAtmosphereInRange;
        private System.Windows.Forms.Button btnSearchByName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtMass;
        private System.Windows.Forms.TextBox txtDistance;
        private System.Windows.Forms.TextBox txtPlanetType;
        private System.Windows.Forms.CheckBox chkHasAtmosphere;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtMinDistance;
        private System.Windows.Forms.TextBox txtMaxDistance;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSearchName;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView dataGridViewPlanets;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Button btnFindById;
        private System.Windows.Forms.GroupBox groupBox4;
    }
}
