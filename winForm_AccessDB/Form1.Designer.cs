namespace winForm_AccessDB
{
    partial class frmConnectWithAccess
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
            this.mainTapPanel = new System.Windows.Forms.TabControl();
            this.tabEmployee = new System.Windows.Forms.TabPage();
            this.label5 = new System.Windows.Forms.Label();
            this.cboDepartment = new System.Windows.Forms.ComboBox();
            this.dgvAllData = new System.Windows.Forms.DataGridView();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.numSalary = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.tabDepartments = new System.Windows.Forms.TabPage();
            this.dgvAllDepartmentsData = new System.Windows.Forms.DataGridView();
            this.btnSearchDepartMent = new System.Windows.Forms.Button();
            this.btnEditDepartMent = new System.Windows.Forms.Button();
            this.btnRemoveDepartMent = new System.Windows.Forms.Button();
            this.btnAddDepartMent = new System.Windows.Forms.Button();
            this.nmEmployeeNum = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtDepartName = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtDepartNum = new System.Windows.Forms.TextBox();
            this.mainTapPanel.SuspendLayout();
            this.tabEmployee.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).BeginInit();
            this.tabDepartments.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllDepartmentsData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nmEmployeeNum)).BeginInit();
            this.SuspendLayout();
            // 
            // mainTapPanel
            // 
            this.mainTapPanel.Controls.Add(this.tabEmployee);
            this.mainTapPanel.Controls.Add(this.tabDepartments);
            this.mainTapPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTapPanel.Location = new System.Drawing.Point(0, 0);
            this.mainTapPanel.Name = "mainTapPanel";
            this.mainTapPanel.SelectedIndex = 0;
            this.mainTapPanel.Size = new System.Drawing.Size(634, 560);
            this.mainTapPanel.TabIndex = 0;
            // 
            // tabEmployee
            // 
            this.tabEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.tabEmployee.Controls.Add(this.label5);
            this.tabEmployee.Controls.Add(this.cboDepartment);
            this.tabEmployee.Controls.Add(this.dgvAllData);
            this.tabEmployee.Controls.Add(this.btnSearch);
            this.tabEmployee.Controls.Add(this.btnUpdate);
            this.tabEmployee.Controls.Add(this.btnDelete);
            this.tabEmployee.Controls.Add(this.btnAdd);
            this.tabEmployee.Controls.Add(this.label4);
            this.tabEmployee.Controls.Add(this.txtAddress);
            this.tabEmployee.Controls.Add(this.numSalary);
            this.tabEmployee.Controls.Add(this.label3);
            this.tabEmployee.Controls.Add(this.label2);
            this.tabEmployee.Controls.Add(this.txtName);
            this.tabEmployee.Controls.Add(this.label1);
            this.tabEmployee.Controls.Add(this.txtId);
            this.tabEmployee.Location = new System.Drawing.Point(4, 25);
            this.tabEmployee.Name = "tabEmployee";
            this.tabEmployee.Padding = new System.Windows.Forms.Padding(3);
            this.tabEmployee.Size = new System.Drawing.Size(626, 531);
            this.tabEmployee.TabIndex = 0;
            this.tabEmployee.Text = "Employee";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(469, 134);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 16);
            this.label5.TabIndex = 28;
            this.label5.Text = "القسم";
            // 
            // cboDepartment
            // 
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Location = new System.Drawing.Point(102, 134);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(338, 24);
            this.cboDepartment.TabIndex = 27;
            // 
            // dgvAllData
            // 
            this.dgvAllData.AllowUserToAddRows = false;
            this.dgvAllData.AllowUserToDeleteRows = false;
            this.dgvAllData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllData.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvAllData.Location = new System.Drawing.Point(3, 284);
            this.dgvAllData.Name = "dgvAllData";
            this.dgvAllData.RowHeadersWidth = 51;
            this.dgvAllData.RowTemplate.Height = 24;
            this.dgvAllData.Size = new System.Drawing.Size(620, 244);
            this.dgvAllData.TabIndex = 26;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(59, 214);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(114, 34);
            this.btnSearch.TabIndex = 25;
            this.btnSearch.Text = "بحث";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(195, 214);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(114, 34);
            this.btnUpdate.TabIndex = 24;
            this.btnUpdate.Text = "تعديل البيانات";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click_1);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(326, 214);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(114, 34);
            this.btnDelete.TabIndex = 23;
            this.btnDelete.Text = "مسح البيانات";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click_1);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(446, 214);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(114, 34);
            this.btnAdd.TabIndex = 22;
            this.btnAdd.Text = "إدخال";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(469, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 16);
            this.label4.TabIndex = 21;
            this.label4.Text = "العنوان";
            // 
            // txtAddress
            // 
            this.txtAddress.Location = new System.Drawing.Point(102, 106);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(338, 22);
            this.txtAddress.TabIndex = 20;
            // 
            // numSalary
            // 
            this.numSalary.Location = new System.Drawing.Point(102, 78);
            this.numSalary.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numSalary.Name = "numSalary";
            this.numSalary.Size = new System.Drawing.Size(338, 22);
            this.numSalary.TabIndex = 19;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(470, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 16);
            this.label3.TabIndex = 18;
            this.label3.Text = "المرتب";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(446, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 16);
            this.label2.TabIndex = 17;
            this.label2.Text = "إسم الموظف";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(102, 50);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(338, 22);
            this.txtName.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(446, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 16);
            this.label1.TabIndex = 15;
            this.label1.Text = "رقم الموظف";
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(102, 22);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(338, 22);
            this.txtId.TabIndex = 14;
            // 
            // tabDepartments
            // 
            this.tabDepartments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.tabDepartments.Controls.Add(this.dgvAllDepartmentsData);
            this.tabDepartments.Controls.Add(this.btnSearchDepartMent);
            this.tabDepartments.Controls.Add(this.btnEditDepartMent);
            this.tabDepartments.Controls.Add(this.btnRemoveDepartMent);
            this.tabDepartments.Controls.Add(this.btnAddDepartMent);
            this.tabDepartments.Controls.Add(this.nmEmployeeNum);
            this.tabDepartments.Controls.Add(this.label8);
            this.tabDepartments.Controls.Add(this.label9);
            this.tabDepartments.Controls.Add(this.txtDepartName);
            this.tabDepartments.Controls.Add(this.label10);
            this.tabDepartments.Controls.Add(this.txtDepartNum);
            this.tabDepartments.Location = new System.Drawing.Point(4, 25);
            this.tabDepartments.Name = "tabDepartments";
            this.tabDepartments.Padding = new System.Windows.Forms.Padding(3);
            this.tabDepartments.Size = new System.Drawing.Size(626, 531);
            this.tabDepartments.TabIndex = 1;
            this.tabDepartments.Text = "Departments";
            // 
            // dgvAllDepartmentsData
            // 
            this.dgvAllDepartmentsData.AllowUserToAddRows = false;
            this.dgvAllDepartmentsData.AllowUserToDeleteRows = false;
            this.dgvAllDepartmentsData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAllDepartmentsData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAllDepartmentsData.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvAllDepartmentsData.Location = new System.Drawing.Point(3, 284);
            this.dgvAllDepartmentsData.Name = "dgvAllDepartmentsData";
            this.dgvAllDepartmentsData.RowHeadersWidth = 51;
            this.dgvAllDepartmentsData.RowTemplate.Height = 24;
            this.dgvAllDepartmentsData.Size = new System.Drawing.Size(620, 244);
            this.dgvAllDepartmentsData.TabIndex = 41;
            // 
            // btnSearchDepartMent
            // 
            this.btnSearchDepartMent.Location = new System.Drawing.Point(55, 186);
            this.btnSearchDepartMent.Name = "btnSearchDepartMent";
            this.btnSearchDepartMent.Size = new System.Drawing.Size(114, 34);
            this.btnSearchDepartMent.TabIndex = 40;
            this.btnSearchDepartMent.Text = "بحث";
            this.btnSearchDepartMent.UseVisualStyleBackColor = true;
            this.btnSearchDepartMent.Click += new System.EventHandler(this.btnSearchDepartMent_Click);
            // 
            // btnEditDepartMent
            // 
            this.btnEditDepartMent.Location = new System.Drawing.Point(191, 186);
            this.btnEditDepartMent.Name = "btnEditDepartMent";
            this.btnEditDepartMent.Size = new System.Drawing.Size(114, 34);
            this.btnEditDepartMent.TabIndex = 39;
            this.btnEditDepartMent.Text = "تعديل البيانات";
            this.btnEditDepartMent.UseVisualStyleBackColor = true;
            this.btnEditDepartMent.Click += new System.EventHandler(this.btnEditDepartMent_Click);
            // 
            // btnRemoveDepartMent
            // 
            this.btnRemoveDepartMent.Location = new System.Drawing.Point(322, 186);
            this.btnRemoveDepartMent.Name = "btnRemoveDepartMent";
            this.btnRemoveDepartMent.Size = new System.Drawing.Size(114, 34);
            this.btnRemoveDepartMent.TabIndex = 38;
            this.btnRemoveDepartMent.Text = "مسح البيانات";
            this.btnRemoveDepartMent.UseVisualStyleBackColor = true;
            this.btnRemoveDepartMent.Click += new System.EventHandler(this.btnRemoveDepartMent_Click);
            // 
            // btnAddDepartMent
            // 
            this.btnAddDepartMent.Location = new System.Drawing.Point(442, 186);
            this.btnAddDepartMent.Name = "btnAddDepartMent";
            this.btnAddDepartMent.Size = new System.Drawing.Size(114, 34);
            this.btnAddDepartMent.TabIndex = 37;
            this.btnAddDepartMent.Text = "إدخال";
            this.btnAddDepartMent.UseVisualStyleBackColor = true;
            this.btnAddDepartMent.Click += new System.EventHandler(this.btnAddDepartMent_Click);
            // 
            // nmEmployeeNum
            // 
            this.nmEmployeeNum.Location = new System.Drawing.Point(102, 117);
            this.nmEmployeeNum.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nmEmployeeNum.Name = "nmEmployeeNum";
            this.nmEmployeeNum.Size = new System.Drawing.Size(338, 22);
            this.nmEmployeeNum.TabIndex = 34;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(446, 123);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(68, 16);
            this.label8.TabIndex = 33;
            this.label8.Text = "عدد الموظفين";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(461, 70);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(53, 16);
            this.label9.TabIndex = 32;
            this.label9.Text = "إسم القسم";
            // 
            // txtDepartName
            // 
            this.txtDepartName.Location = new System.Drawing.Point(102, 64);
            this.txtDepartName.Name = "txtDepartName";
            this.txtDepartName.Size = new System.Drawing.Size(338, 22);
            this.txtDepartName.TabIndex = 31;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(462, 18);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(52, 16);
            this.label10.TabIndex = 30;
            this.label10.Text = "رقم القسم";
            // 
            // txtDepartNum
            // 
            this.txtDepartNum.Location = new System.Drawing.Point(102, 12);
            this.txtDepartNum.Name = "txtDepartNum";
            this.txtDepartNum.Size = new System.Drawing.Size(338, 22);
            this.txtDepartNum.TabIndex = 29;
            // 
            // frmConnectWithAccess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(634, 560);
            this.Controls.Add(this.mainTapPanel);
            this.Name = "frmConnectWithAccess";
            this.Text = "Connect Access";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.mainTapPanel.ResumeLayout(false);
            this.tabEmployee.ResumeLayout(false);
            this.tabEmployee.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSalary)).EndInit();
            this.tabDepartments.ResumeLayout(false);
            this.tabDepartments.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAllDepartmentsData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nmEmployeeNum)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl mainTapPanel;
        private System.Windows.Forms.TabPage tabEmployee;
        private System.Windows.Forms.DataGridView dgvAllData;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.NumericUpDown numSalary;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TabPage tabDepartments;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cboDepartment;
        private System.Windows.Forms.DataGridView dgvAllDepartmentsData;
        private System.Windows.Forms.Button btnSearchDepartMent;
        private System.Windows.Forms.Button btnEditDepartMent;
        private System.Windows.Forms.Button btnRemoveDepartMent;
        private System.Windows.Forms.Button btnAddDepartMent;
        private System.Windows.Forms.NumericUpDown nmEmployeeNum;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtDepartName;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtDepartNum;
    }
}

