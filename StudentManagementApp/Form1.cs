using System.Data;
using Microsoft.Data.SqlClient;

namespace StudentManagementApp
  
{

    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=StudentDB;Integrated Security = true; TrustServerCertificate=True");
        public Form1()
        {
            InitializeComponent();

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {// بازکردن اتصال
                con.Open();
                // sqlاضافه کردن دانش اموز در دستور 
                SqlCommand cmd = new SqlCommand("Insert Into Students(Name,Age,Major) Values (@name,@age,@major)", con);
                // پارامترها
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@age", int.Parse(txtAge.Text));
                cmd.Parameters.AddWithValue("@major", txtMajor.Text);
                // اجرای دستور
                cmd.ExecuteNonQuery();

                txtId.Clear();
                txtName.Clear();
                txtAge.Clear();
                txtMajor.Clear();
                txtId.Focus();

                MessageBox.Show("Student added successfully");
            }
            catch (Exception ex)
            {
                // مدیریت خطا
                MessageBox.Show("Error :" + ex.Message);
            }
            finally
            {
                //بستن اتصال
                con.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {// بازکردن اتصال
                con.Open();
                // sqlحذف کردن دانش اموز در دستور
                SqlCommand cmd = new SqlCommand("Delete From Students Where StudentId =@id", con);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));
                // اجرای دستور
                int rows = cmd.ExecuteNonQuery();


                if (rows > 0)
                {

                    MessageBox.Show("Student deleted successfully");

                }
                else
                {
                    MessageBox.Show("Student not found");
                }

            }
            catch (Exception ex)
            {
                // مدیریت خطا
                MessageBox.Show("Error :" + ex.Message);
            }
            finally
            {//بستن اتصال
                con.Close();
            }

            // پاک کردن فیلد ها برای ورود اطلاعات جدید

            txtId.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtMajor.Clear();
            txtId.Focus();

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {  // بازکردن اتصال
                con.Open();
                // بروزرسانی اطلاعات
                SqlCommand cmd = new SqlCommand("Update Students Set Name=@name,Age =@age,Major=@major Where StudentId =@id ", con);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@age", int.Parse(txtAge.Text));
                cmd.Parameters.AddWithValue("@major", txtMajor.Text);
                // اجرای دستور
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)

                {
                    MessageBox.Show("Student Updated successfully");

                }
                else
                {
                    MessageBox.Show("Student not found");
                }


            }
            catch (Exception ex)
            {
                // مدیریت خطا
                MessageBox.Show("Error :" + ex.Message);
            }
            finally
            {// بستن اتصال
                con.Close();
            }
            // پاک کردن فیلد ها برای ورود اطلاعات جدید
            txtId.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtMajor.Clear();
            txtId.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {// بازکردن اتصال
                con.Open();
                // جستجو کردن دانش اموز
                SqlCommand cmd = new SqlCommand("Select * From Students Where StudentId = @id ", con);
                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    txtName.Text = dt.Rows[0]["Name"].ToString();
                    txtAge.Text = dt.Rows[0]["Age"].ToString();
                    txtMajor.Text = dt.Rows[0]["Major"].ToString();

                    MessageBox.Show("Student found");

                }
                else
                {
                    MessageBox.Show("Student not found");
                }

            }
            catch (Exception ex)
            {
                // مدیریت خطا
                MessageBox.Show("Error :" + ex.Message);
            }
            finally
            {
                con.Close();
            }


            txtId.Focus();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // پاک کردن فیلد ها برای ورود اطلاعات جدید
            txtId.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtMajor.Clear();
            txtId.Focus();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("Select * From Students", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStudents.DataSource = dt;
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error :" + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
