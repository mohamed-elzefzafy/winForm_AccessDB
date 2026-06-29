using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using System.Xml.Linq;

namespace winForm_AccessDB
{
    public partial class frmConnectWithAccess : Form
    {
        public frmConnectWithAccess()
        {
            InitializeComponent();
        }



        //string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\"D:\\programming\\access\\access projects\\testDb_With_Winforms.accdb\"";
        string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=testDb_With_Winforms.accdb";

        void getAllData()
        {
            dgvAllData.DataSource = Data();


        }

        void getAllDataDepartments()
        {
            dgvAllDepartmentsData.DataSource = DataDepartments();


        }
        //فى حالة استخدام   reader  بدل   adabtor 
        //DataTable Data()
        //{
        //    DataTable dt = new DataTable();

        //    OleDbConnection conn = new OleDbConnection(connectionString);
        //    string query = "select * from Employee";
        //    OleDbCommand cmd = new OleDbCommand(query, conn);


        //    try
        //    {
        //        conn.Open();
        //        OleDbDataReader reader = cmd.ExecuteReader();
        //        dt.Load(reader);

        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //    finally
        //    {
        //        conn.Close();
        //    }

        //    return dt;
        //}

        private DataTable Data()
        {
            DataTable dt = new DataTable();

            string query =
@"SELECT
    Employee.id,
    Employee.Name,
    Employee.Salary,
    Employee.Address,
    Department.name as Department
FROM Employee
INNER JOIN Department
ON Employee.Department = Department.id";


            try
            {
                OleDbDataAdapter da =
                    new OleDbDataAdapter(
                        query,
                        connectionString);

                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return dt;
        }


        private DataTable DataDepartments()
        {
            DataTable dt = new DataTable();

            string query = "select * from Department";

            try
            {
                OleDbDataAdapter da =
                    new OleDbDataAdapter(
                        query,
                        connectionString);

                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            return dt;
        }


        private void excute(OleDbCommand cmd , string strMessage)
        {
            try
            {

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();


                MessageBox.Show(strMessage);
                cmd.Connection.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            getAllData();
        }


        private void excuteDepartment(OleDbCommand cmd, string strMessage)
        {
            try
            {

                cmd.Connection.Open();
                cmd.ExecuteNonQuery();


                MessageBox.Show(strMessage);
                cmd.Connection.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            getAllDataDepartments();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();

            //OleDbConnection conn = new OleDbConnection(connectionString);
            //string query = "select * from Employee";
            //OleDbCommand cmd = new OleDbCommand(query, conn);


            //try
            //{
            //    conn.Open();
            //    OleDbDataReader reader = cmd.ExecuteReader();
            //    dt.Load(reader);

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
            //finally
            //{
            //    conn.Close();
            //}

            //dgvAllData.DataSource = dt;
            LoadDepartments();

            dgvAllData.DataSource = Data();
            dgvAllDepartmentsData.DataSource = DataDepartments();
        }

   

    

    



        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            //int id = int.Parse(txtId.Text);
            //string name = txtName.Text;
            //decimal salary = numSalary.Value;
            //string address = txtAddress.Text;



            //OleDbConnection conn = new OleDbConnection(connectionString);

            //string query = "insert into Employee values (@id ,@Name , @Salary ,@Address)";
            //OleDbCommand cmd = new OleDbCommand(query, conn);

            //cmd.Parameters.AddWithValue("@id", id);
            //cmd.Parameters.AddWithValue("@Name", name);
            //cmd.Parameters.AddWithValue("@Salary", salary);
            //cmd.Parameters.AddWithValue("@Address", address);

            //excute(cmd, "added succefully");

            int id = int.Parse(txtId.Text);
            string name = txtName.Text;
            decimal salary = numSalary.Value;
            string address = txtAddress.Text;
            int departmentId = Convert.ToInt32(cboDepartment.SelectedValue);

            OleDbConnection conn = new OleDbConnection(connectionString);

            string query =
                "insert into Employee values (@id,@Name,@Salary,@Address,@Department)";

            OleDbCommand cmd = new OleDbCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Salary", salary);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@Department", departmentId);

            excute(cmd, "added successfully");
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            OleDbConnection conn = new OleDbConnection(connectionString);
            string query = "delete from Employee where id = @id";
            OleDbCommand cmd = new OleDbCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", id);

            excute(cmd, "deleted succefully");
        }

        private void btnUpdate_Click_1(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            string name = txtName.Text;
            decimal salary = numSalary.Value;
            string address = txtAddress.Text;


            OleDbConnection conn = new OleDbConnection(connectionString);
            string query = "update Employee set Name = @name , Salary = @salary, Address = @address  where id = @id";
            OleDbCommand cmd = new OleDbCommand(query, conn);

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@salary", salary);
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@id", id);

            excute(cmd, "updated succefully");
        }

        private void btnSearch_Click_1(object sender, EventArgs e)
        {
                     DataTable dt = new DataTable();
            int id = int.Parse(txtId.Text);

            OleDbConnection conn = new OleDbConnection(connectionString);
            string query = "select * from Employee where id = @id";

            OleDbCommand cmd = new OleDbCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", id);


            try
            {
                conn.Open();
                OleDbDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtName.Text = reader["Name"].ToString();
                    numSalary.Value = Convert.ToDecimal(reader["Salary"]);
                    txtAddress.Text = reader["Address"].ToString();
                }
                else
                {
                    MessageBox.Show("الموظف غير موجود");
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LoadDepartments()
        {
            DataTable dt = new DataTable();

            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                string query = "SELECT id, Name FROM Department";

                OleDbDataAdapter da = new OleDbDataAdapter(query, conn);
                da.Fill(dt);
            }

            cboDepartment.DataSource = dt;

            // القيمة المعروضة
            cboDepartment.DisplayMember = "Name";

            // القيمة الفعلية
            cboDepartment.ValueMember = "id";
        }

        private void btnAddDepartMent_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtDepartNum.Text);
            string name = txtDepartName.Text;
            decimal employee_num = nmEmployeeNum.Value;

            OleDbConnection conn = new OleDbConnection(connectionString);

            string query =
                "insert into Department values (@id,@Name,@employee_num)";

            OleDbCommand cmd = new OleDbCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@employee_num", employee_num);
       

            excuteDepartment(cmd, "added successfully");
        }

        private void btnRemoveDepartMent_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtDepartNum.Text);
            OleDbConnection conn = new OleDbConnection(connectionString);
            string query = "delete from Department where id = @id";
            OleDbCommand cmd = new OleDbCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", id);

            excuteDepartment(cmd, "deleted succefully");
        }



        private void btnEditDepartMent_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtDepartNum.Text);
            string name = txtDepartName.Text;
            decimal employee_num = nmEmployeeNum.Value;



            OleDbConnection conn = new OleDbConnection(connectionString);
            string query = "update Department set Name = @name , employee_num = @employee_num where id = @id";
            OleDbCommand cmd = new OleDbCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@employee_num", employee_num);
            cmd.Parameters.AddWithValue("@id", id);

            excuteDepartment(cmd, "updated succefully");
        }

        private void btnSearchDepartMent_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            int id = int.Parse(txtDepartNum.Text);

            OleDbConnection conn = new OleDbConnection(connectionString);
            string query = "select * from Department where id = @id";

            OleDbCommand cmd = new OleDbCommand(query, conn);

            cmd.Parameters.AddWithValue("@id", id);


            try
            {
                conn.Open();
                OleDbDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    txtDepartName.Text = reader["Name"].ToString();
                    nmEmployeeNum.Value = Convert.ToDecimal(reader["employee_num"]);
                }
                else
                {
                    MessageBox.Show("القسم غير موجود");
                }



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
