using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BankAccountManagementSystem
{
    public partial class Form1 : Form
    {
        SqlConnection cnn = new SqlConnection("data Source=DESKTOP-CT37FHD\\SQLEXPRESS;Initial Catalog=Bank;Integrated Security=True");

        public Form1()
        {
            InitializeComponent();    
            
        }

        private void LoadAccounts()
        {
            try
            {
                // Prepare the query
                string query = "SELECT * FROM Accounts";

                // Load query results to SqlDataAdapter
                SqlDataAdapter da = new SqlDataAdapter(query, cnn);

                // Prepare DataSet to store results
                DataSet ds = new DataSet();

                // Fill data into DataSet
                da.Fill(ds);

                // Display data using DataGridView
                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // 2. SAVE BUTTON
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Read input
                string name = txtName.Text.Trim();

                decimal deposit;

                if (name == "")
                {
                    MessageBox.Show("Please enter account name");
                    return;
                }

                if (!decimal.TryParse(txtDeposit.Text, out deposit)
                    || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0");
                    return;
                }

                // Open connection
                cnn.Open();

                // Prepare insert query
                string query = @"INSERT INTO Accounts
                    (FullName, Deposit, DateOfCreateAccount)
                    VALUES
                    (@FullName, @Deposit, ISNULL(NULLIF(@DateCreated, ''), GETDATE()))";

                SqlCommand cmd = new SqlCommand(query, cnn);

                // Read input using parameters
                cmd.Parameters.AddWithValue("@FullName", name);
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@DateCreated", txtDate.Text.Trim());

                // Execute query
                int results = cmd.ExecuteNonQuery();

                if (results > 0)
                {
                    MessageBox.Show("Account Saved Successfully");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            //// Refresh DataGridView
            LoadAccounts();
            //// Clear fields
            ClearFields();
        }

        // 3. UPDATE BUTTON
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Check Account ID
                int accountID;

                if (!int.TryParse(txtID.Text, out accountID))
                {
                    MessageBox.Show("Please select an account");
                    return;
                }

                // Read input
                string name = txtName.Text.Trim();

                decimal deposit;

                if (name == "")
                {
                    MessageBox.Show("Please enter account name");
                    return;
                }

                if (!decimal.TryParse(txtDeposit.Text, out deposit)
                    || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0");
                    return;
                }

                // Open connection
                cnn.Open();

                // Prepare update query
                string query = @"UPDATE Accounts
                        SET FullName = @FullName,
                        Deposit = @Deposit,
                        DateOfCreateAccount = ISNULL(NULLIF(@DateCreated, ''), GETDATE())
                        WHERE AccountID = @AccountID";

                SqlCommand cmd = new SqlCommand(query, cnn);

                // Read input
                cmd.Parameters.AddWithValue("@AccountID", accountID);
                cmd.Parameters.AddWithValue("@FullName", name);
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@DateCreated", txtDate.Text.Trim());

                // Execute query
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Record Updated Successfully");
                }
                else
                {
                    MessageBox.Show("Record Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            //// Refresh DataGridView
            LoadAccounts();

            //// Clear fields
            ClearFields();
        }

        private void ClearFields()
        {
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // 6. TOTAL COUNT
        //private void UpdateTotalCount() 
        //{
        //    try
        //    {
        //        string query = "SELECT COUNT(*) FROM Accounts";

        //        SqlCommand cmd = new SqlCommand(query, cnn);

        //        cnn.Open();

        //        int count = (int)cmd.ExecuteScalar();

        //        txtTotalCount.Text = count.ToString();

        //        cnn.Close();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //        cnn.Close();
        //    }
        //}

        private void btnTotalAccount_Click(object sender, EventArgs e)
        {
            
        }

        // 7. SELECT DATAGRIDVIEW ROW
        private void dataGridView1_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtID.Text =
                    row.Cells["AccountID"].Value.ToString();

                txtName.Text =
                    row.Cells["FullName"].Value.ToString();

                txtDeposit.Text =
                    row.Cells["Deposit"].Value.ToString();

                txtDate.Text =
             Convert.ToDateTime(
              row.Cells["DateOfCreateAccount"].Value
             ).ToString("yyyy-MM-dd HH:mm:ss");
            }
        }

        private void btndelete_Click_1(object sender, EventArgs e)
        {
            try
            {
                // Check Account ID
                int accountID;

                if (!int.TryParse(txtID.Text, out accountID))
                {
                    MessageBox.Show("Please select an account");
                    return;
                }

                // Confirmation message
                DialogResult answer = MessageBox.Show(
                    "Are you sure you want to delete this account?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (answer == DialogResult.No)
                    return;

                // Open connection
                cnn.Open();

                // Prepare delete query
                string query = "DELETE FROM Accounts WHERE AccountID = @ID";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cmd.Parameters.AddWithValue("@ID", accountID);

                // Execute query
                int results = cmd.ExecuteNonQuery();

                if (results > 0)
                {
                    MessageBox.Show("Account Deleted Successfully");
                }
                else
                {
                    MessageBox.Show("Account Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (cnn.State == ConnectionState.Open)
                    cnn.Close();
            }

            //// Refresh DataGridView
            LoadAccounts();

            //// Clear fields
            ClearFields();
        }

        //clear 
        private void btnclear_Click_1(object sender, EventArgs e)
        {
            txtID.Clear();
            txtName.Clear();
            txtDeposit.Clear();
            txtDate.Clear();
            txtTotalCount.Clear();

            txtName.Focus();
        }

        private void btntotal_Click(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, cnn);

                cnn.Open();

                int count = (int)cmd.ExecuteScalar();

                txtTotalCount.Text = count.ToString();

                cnn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                cnn.Close();
            }
        }
    }
   }
    
    
