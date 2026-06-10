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
    public partial class Members : UserControl
    {
        public Members()
        {
            InitializeComponent();
            DisplayMember();
        }

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\donov\OneDrive\Documents\Gym Management System.mdf"";Integrated Security=True;Connect Timeout=30");

        public void DisplayMember()
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM memberTbl", con))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching member data: {ex.Message}");
            }
        }

        private void Members_Load(object sender, EventArgs e)
        {
            DisplayMember();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO memberTbl (MemberId, MemName, PhoneNo, Email, ClassesEnrolled, Membership, StartDate, EndDate) VALUES (@MemberId, @MemName, @PhoneNo, @Email, @ClassesEnrolled, @Membership, @StartDate, @EndDate)", con))
                {
                    // Open the connection if not already open
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Add parameters with explicit types
                    cmd.Parameters.Add("@MemberId", SqlDbType.Int).Value = int.Parse(textBox1.Text);
                    cmd.Parameters.Add("@MemName", SqlDbType.NVarChar, 50).Value = txtName.Text;
                    cmd.Parameters.Add("@PhoneNo", SqlDbType.NVarChar, 15).Value = txtNumber.Text;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtMail.Text;
                    cmd.Parameters.Add("@ClassesEnrolled", SqlDbType.NVarChar, 50).Value = comboBox1.Text;
                    cmd.Parameters.Add("@Membership", SqlDbType.NVarChar, 50).Value = comboBox2.Text;
                    cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = DateTime.Parse(startDate.Text);
                    cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = DateTime.Parse(endDate.Text);

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Refresh the DataGridView
                    DisplayMember();

                    MessageBox.Show("Member added successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding member: {ex.Message}");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE memberTbl SET MemName = @MemName, PhoneNo = @PhoneNo, Email = @Email, ClassesEnrolled = @ClassesEnrolled, Membership = @Membership, StartDate = @StartDate, EndDate = @EndDate WHERE MemberId = @MemberId", con))
                {
                    // Open the connection if not already open
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Add parameters with explicit types
                    cmd.Parameters.Add("@MemberId", SqlDbType.Int).Value = int.Parse(textBox1.Text);
                    cmd.Parameters.Add("@MemName", SqlDbType.NVarChar, 50).Value = txtName.Text;
                    cmd.Parameters.Add("@PhoneNo", SqlDbType.NVarChar, 15).Value = txtNumber.Text;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtMail.Text;
                    cmd.Parameters.Add("@ClassesEnrolled", SqlDbType.NVarChar, 50).Value = comboBox1.Text;
                    cmd.Parameters.Add("@Membership", SqlDbType.NVarChar, 50).Value = comboBox2.Text;
                    cmd.Parameters.Add("@StartDate", SqlDbType.Date).Value = DateTime.Parse(startDate.Text);
                    cmd.Parameters.Add("@EndDate", SqlDbType.Date).Value = DateTime.Parse(endDate.Text);

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Refresh the DataGridView
                    DisplayMember();

                    MessageBox.Show("Member updated successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding member: {ex.Message}");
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
            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["MemberId"].Value.ToString();
            txtName.Text = dataGridView1.Rows[e.RowIndex].Cells["MemName"].Value.ToString();
            txtNumber.Text = dataGridView1.Rows[e.RowIndex].Cells["PhoneNo"].Value.ToString();
            txtMail.Text = dataGridView1.Rows[e.RowIndex].Cells["Email"].Value.ToString();
            comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["ClassesEnrolled"].Value.ToString();
            comboBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["Membership"].Value.ToString();
            startDate.Text = dataGridView1.Rows[e.RowIndex].Cells["StartDate"].Value.ToString();
            endDate.Text = dataGridView1.Rows[e.RowIndex].Cells["EndDate"].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Confirm deletion with the user
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this member?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (SqlCommand co = new SqlCommand("DELETE FROM memberTbl WHERE MemberId = @MemberId", con))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }

                        // Add the MemberId parameter
                        co.Parameters.AddWithValue("@MemberId", int.Parse(textBox1.Text));

                        // Execute the DELETE command
                        int rowsAffected = co.ExecuteNonQuery();

                        // Check if a record was deleted
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Member deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No member found with the given MemberId.");
                        }

                        // Refresh the DataGridView
                        DisplayMember();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting member: {ex.Message}");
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
            textBox1.Clear();
            txtName.Clear();
            txtNumber.Clear();
            txtMail.Clear();
            comboBox1.Text = " ";
            comboBox2.Text = " ";
            startDate.Value = DateTime.Today;
            endDate.Value = DateTime.Today;
        }
    }
}
