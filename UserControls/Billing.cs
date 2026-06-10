using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GYM_MS_powerGYM.UserControls
{
    public partial class Billing : UserControl
    {
        public Billing()
        {
            InitializeComponent();
            DisplayBill();
            this.Load += Billing_Load;
        }

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\donov\OneDrive\Documents\Gym Management System.mdf"";Integrated Security=True;Connect Timeout=30");

        public void DisplayBill()
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM billTable", con))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching billing data: {ex.Message}");
            }
        }

        private void Billing_Load(object sender, EventArgs e)
        {
            DisplayMemberId();
        }

        private void DisplayMemberId()
        {
            try
            {
                con.Open();
                string sql = "SELECT MemberId FROM memberTbl";
                SqlDataAdapter sda = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                comboBox1.DisplayMember = "MemberId";
                comboBox1.ValueMember = "MemberId";
                comboBox1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void DisplayMemName()
        {
            try
            {
                if(comboBox1.SelectedValue != null)
                {
                    con.Open();
                    string query = "SELECT MemName FROM MemberTbl WHERE MemberId = @MemberId";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("MemberId",comboBox1.SelectedValue);
                    SqlDataReader rdr = cmd.ExecuteReader();
                    if (rdr.Read())
                    {
                        txtMemName.Text = rdr["MemName"].ToString();
                    }
                    rdr.Close();
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void comboBox1_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DisplayMemName();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO billTable (BId,MemberId,MemName,Fee) VALUES (@BId,@MemberId,@MemName,@Fee)", con))
                {
                    // Open the connection if not already open
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Add parameters with explicit types
                    cmd.Parameters.Add("@BId", SqlDbType.Int).Value = int.Parse(txtBillId.Text);
                    cmd.Parameters.Add("@MemberId", SqlDbType.Int).Value = int.Parse(comboBox1.Text);
                    cmd.Parameters.Add("@MemName", SqlDbType.NVarChar, 50).Value = txtMemName.Text;
                    cmd.Parameters.Add("@Fee", SqlDbType.Int).Value = int.Parse(txtFee.Text); ;
                    

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Refresh the DataGridView
                    DisplayBill();

                    MessageBox.Show("Billing added successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding bill: {ex.Message}");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void btnCLear_Click(object sender, EventArgs e)
        {
            txtBillId.Clear();
            comboBox1.Text = " ";
            txtMemName.Clear();
            txtFee.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE billTable SET MemberId = @MemberId, MemName = @MemName, Fee = @Fee WHERE BId = @BId", con))
                {
                    // Open the connection if not already open
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Add parameters with explicit types
                    cmd.Parameters.Add("@BId", SqlDbType.Int).Value = int.Parse(txtBillId.Text);
                    cmd.Parameters.Add("@MemberId", SqlDbType.Int).Value = int.Parse(comboBox1.Text);
                    cmd.Parameters.Add("@MemName", SqlDbType.NVarChar, 50).Value = txtMemName.Text;
                    cmd.Parameters.Add("@Fee", SqlDbType.Int).Value = int.Parse(txtFee.Text); ;

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Refresh the DataGridView
                    DisplayBill();

                    MessageBox.Show("Billing updated successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding bill: {ex.Message}");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.CurrentRow.Selected = true;
            txtBillId.Text = dataGridView1.Rows[e.RowIndex].Cells["BId"].Value.ToString();
            comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["MemberId"].Value.ToString();
            txtMemName.Text = dataGridView1.Rows[e.RowIndex].Cells["MemName"].Value.ToString();
            txtFee.Text = dataGridView1.Rows[e.RowIndex].Cells["Fee"].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Confirm deletion with the user
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this bill?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (SqlCommand co = new SqlCommand("DELETE FROM billTable WHERE BId = @BId", con))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }

                        // Add the MemberId parameter
                        co.Parameters.AddWithValue("@BId", int.Parse(txtBillId.Text));

                        // Execute the DELETE command
                        int rowsAffected = co.ExecuteNonQuery();

                        // Check if a record was deleted
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Billing deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No billing found with the given BillId.");
                        }

                        // Refresh the DataGridView
                        DisplayBill();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting bill: {ex.Message}");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }
    }
}
