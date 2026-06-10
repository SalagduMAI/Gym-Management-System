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
using System.Runtime.InteropServices.ComTypes;

namespace GYM_MS_powerGYM.UserControls
{
    public partial class Coaches : UserControl
    {
        public Coaches()
        {
            InitializeComponent();
            DisplayCoache();
        }

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\donov\OneDrive\Documents\Gym Management System.mdf"";Integrated Security=True;Connect Timeout=30");

        public void DisplayCoache()
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM coacheTbl", con))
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO coacheTbl (CoachId,Name,PhoneNo,Email,Address,Experience,JoingDate,LeavingDate) VALUES (@CoachId,@Name,@PhoneNo,@Email,@Address,@Experience,@JoingDate,@LeavingDate)", con))
                {
                    // Open the connection if not already open
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Add parameters with explicit types
                    cmd.Parameters.Add("@CoachId", SqlDbType.Int).Value = int.Parse(txtCochID.Text);
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = txtName.Text;
                    cmd.Parameters.Add("@PhoneNo", SqlDbType.NVarChar, 15).Value = txtNumber.Text;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtMail.Text;
                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 50).Value = txtAddress.Text;
                    cmd.Parameters.Add("@Experience", SqlDbType.NVarChar, 50).Value = txtExp.Text;
                    cmd.Parameters.Add("@JoingDate", SqlDbType.Date).Value = DateTime.Parse(joinDate.Text);
                    cmd.Parameters.Add("@LeavingDate", SqlDbType.Date).Value = DateTime.Parse(LeaveDate.Text);

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Refresh the DataGridView
                    DisplayCoache();

                    MessageBox.Show("Coach added successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding coach: {ex.Message}");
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
                using (SqlCommand cmd = new SqlCommand("UPDATE coacheTbl SET Name = @Name, PhoneNo = @PhoneNo, Email = @Email, Address = @Address, Experience = @Experience, JoingDate = @JoingDate, LeavingDate = @LeavingDate WHERE CoachId = @CoachId", con))
                {
                    // Open the connection if not already open
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Add parameters with explicit types
                    cmd.Parameters.Add("@CoachId", SqlDbType.Int).Value = int.Parse(txtCochID.Text);
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = txtName.Text;
                    cmd.Parameters.Add("@PhoneNo", SqlDbType.NVarChar, 15).Value = txtNumber.Text;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = txtMail.Text;
                    cmd.Parameters.Add("@Address", SqlDbType.NVarChar, 50).Value = txtAddress.Text;
                    cmd.Parameters.Add("@Experience", SqlDbType.NVarChar, 50).Value = txtExp.Text;
                    cmd.Parameters.Add("@JoingDate", SqlDbType.Date).Value = DateTime.Parse(joinDate.Text);
                    cmd.Parameters.Add("@LeavingDate", SqlDbType.Date).Value = DateTime.Parse(LeaveDate.Text);

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Refresh the DataGridView
                    DisplayCoache();

                    MessageBox.Show("Coach updated successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding coach: {ex.Message}");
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
            try
            {
                if (e.RowIndex >= 0) // Ensure the clicked cell is valid
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    txtCochID.Text = row.Cells["CoachId"].Value?.ToString(); // Use the actual column name from your data source
                    txtName.Text = row.Cells["Name"].Value?.ToString();
                    txtNumber.Text = row.Cells["PhoneNo"].Value?.ToString();
                    txtMail.Text = row.Cells["Email"].Value?.ToString();
                    txtAddress.Text = row.Cells["Address"].Value?.ToString();
                    txtExp.Text = row.Cells["Experience"].Value?.ToString();
                    joinDate.Text = row.Cells["JoingDate"].Value?.ToString();
                    LeaveDate.Text = row.Cells["LeavingDate"].Value?.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Confirm deletion with the user
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this coach?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (SqlCommand co = new SqlCommand("DELETE FROM coacheTbl WHERE CoachId = @CoachId", con))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }

                        // Add the MemberId parameter
                        co.Parameters.AddWithValue("@CoachId", int.Parse(txtCochID.Text));

                        // Execute the DELETE command
                        int rowsAffected = co.ExecuteNonQuery();

                        // Check if a record was deleted
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Coach deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No member found with the given CoachId.");
                        }

                        // Refresh the DataGridView
                        DisplayCoache();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting coach: {ex.Message}");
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
            txtCochID.Clear();
            txtName.Clear();
            txtNumber.Clear();
            txtMail.Clear();
            txtAddress.Clear();
            txtExp.Clear();
            joinDate.Value = DateTime.Today;
            LeaveDate.Value = DateTime.Today;
        }
    }
}
