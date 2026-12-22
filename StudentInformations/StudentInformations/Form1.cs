using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace StudentInformations
{
    public partial class Form1 : Form
    {
        SqlConnection con;
        SqlDataAdapter da;
        SqlCommandBuilder cb;
        DataTable dt;
        public Form1()
        {
            InitializeComponent();
            con = new SqlConnection(
            @"Data Source=DESKTOP-CT37FHD\SQLEXPRESS;Initial Catalog=StudentDB;Integrated Security=True"
             );
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("Please Load Data First");
                    return;
                }

                // Dooro ardayga ugu horreeya
                DataRow row = dt.Rows[0];

                // Ka tirtir ardayga DataTable
                row.Delete();

                // Samee CommandBuilder
                cb = new SqlCommandBuilder(da);

                // U dir DELETE command Database-ka
                da.Update(dt);

                MessageBox.Show("Student Deleted Successfully");

                // Dib u soo celi xogta
                dt.Clear();
                da.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void lblload_Click(object sender, EventArgs e)
        {
            da = new SqlDataAdapter("SELECT * FROM Ardey", con);

            cb = new SqlCommandBuilder(da);

            dt = new DataTable();

            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnsave_Click(object sender, EventArgs e)
        {


            try
            {
                DataRow row = dt.NewRow();

                row["StudentName"] = txtname.Text;
                row["Department"] = txtdepartment.Text;
                row["Age"] = Convert.ToInt32(txtAge.Text);

                dt.Rows.Add(row);

                da.Update(dt);

                dt.Clear();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                MessageBox.Show("Student Saved Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            try
            {
                txtname.Clear();
                txtdepartment.Clear();
                txtAge.Clear();

                MessageBox.Show("Fields Cleared Successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
    }
    

