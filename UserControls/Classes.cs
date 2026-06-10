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
using System.Xml.Linq;

namespace GYM_MS_powerGYM.UserControls
{
    public partial class Classes : UserControl
    {
        public Classes()
        {
            InitializeComponent();
            DisplayClass();
            this.Load += Classes_Load;
        }

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\donov\OneDrive\Documents\Gym Management System.mdf"";Integrated Security=True;Connect Timeout=30");

        public void DisplayClass()
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM classTbl", con))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds);
                    dataGridView1.DataSource = ds.Tables[0];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching class data: {ex.Message}");
            }
        }

        public void DisplayCoachId()
        {
            string sql = "SELECT CoachId FROM coacheTbl";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader rdr;
            try
            {
               con.Open();
                DataTable dt = new DataTable();
                dt.Columns.Add("CoachId", typeof(int));
                rdr = cmd.ExecuteReader();
                dt.Load(rdr);
                comboBox3.ValueMember = "CoachId";
                comboBox3.DataSource = dt;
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

        public void DisplayName()
        {
            try
            {
                con.Open();
                string ss = "SELECT Name FROM coacheTbl WHERE CoachId =" + comboBox3.SelectedValue.ToString();

                SqlCommand cmd = new SqlCommand(ss, con);
                DataTable dt = new DataTable();
                SqlDataAdapter ada = new SqlDataAdapter(cmd);
                ada.Fill(dt);
                foreach (DataRow dr in dt.Rows)
                {
                    Name = dr["Name"].ToString();
                    txtCoachName.Text = Name;

                }
                con.Close();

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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("INSERT INTO classTbl (ClassId,ClassType,Schedule,Description,TotalMembers,MaxMembers,CoachId,Name) VALUES (@ClassId,@ClassType,@Schedule,@Description,@TotalMembers,@MaxMembers,@CoachId,@Name)", con))
                {
                    // Open the connection if not already open
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Add parameters with explicit types
                    cmd.Parameters.Add("@ClassId", SqlDbType.Int).Value = int.Parse(txtClassId.Text);
                    cmd.Parameters.Add("@ClassType", SqlDbType.NVarChar, 50).Value = comboBox1.Text;
                    cmd.Parameters.Add("@Schedule", SqlDbType.NVarChar, 15).Value = comboBox2.Text;
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 100).Value = txtDescription.Text;
                    cmd.Parameters.Add("@TotalMembers", SqlDbType.NVarChar, 50).Value = txtTotMem.Text;
                    cmd.Parameters.Add("@MaxMembers", SqlDbType.NVarChar, 50).Value = txtMaxMem.Text;
                    cmd.Parameters.Add("@CoachId", SqlDbType.Int).Value = int.Parse(comboBox3.Text);
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = txtCoachName.Text;

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Refresh the DataGridView
                    DisplayClass();

                    MessageBox.Show("Class added successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding class: {ex.Message}");
            }
            finally
            {
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        private void comboBox3_SelectionChangeCommitted(object sender, EventArgs e)
        {
            DisplayName();
        }

        private void Classes_Load(object sender, EventArgs e)
        {
            DisplayCoachId();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("UPDATE classTbl SET ClassType = @ClassType, Schedule = @Schedule, Description = @Description, TotalMembers = @TotalMembers, MaxMembers = @MaxMembers, CoachId = @CoachId, Name = @Name  WHERE ClassId = @ClassId", con))
                {
                    // Open the connection if not already open
                    if (con.State == ConnectionState.Closed)
                    {
                        con.Open();
                    }

                    // Add parameters with explicit types
                    cmd.Parameters.Add("@ClassId", SqlDbType.Int).Value = int.Parse(txtClassId.Text);
                    cmd.Parameters.Add("@ClassType", SqlDbType.NVarChar, 50).Value = comboBox1.Text;
                    cmd.Parameters.Add("@Schedule", SqlDbType.NVarChar, 15).Value = comboBox2.Text;
                    cmd.Parameters.Add("@Description", SqlDbType.NVarChar, 100).Value = txtDescription.Text;
                    cmd.Parameters.Add("@TotalMembers", SqlDbType.NVarChar, 50).Value = txtTotMem.Text;
                    cmd.Parameters.Add("@MaxMembers", SqlDbType.NVarChar, 50).Value = txtMaxMem.Text;
                    cmd.Parameters.Add("@CoachId", SqlDbType.Int).Value = int.Parse(comboBox3.Text);
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = txtCoachName.Text;

                    // Execute the query
                    cmd.ExecuteNonQuery();

                    // Refresh the DataGridView
                    DisplayClass();

                    MessageBox.Show("Class updated successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding class: {ex.Message}");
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
            txtClassId.Text = dataGridView1.Rows[e.RowIndex].Cells["ClassId"].Value.ToString();
            comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["ClassType"].Value.ToString();
            comboBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["Schedule"].Value.ToString();
            txtDescription.Text = dataGridView1.Rows[e.RowIndex].Cells["Description"].Value.ToString();
            txtTotMem.Text = dataGridView1.Rows[e.RowIndex].Cells["TotalMembers"].Value.ToString();
            txtMaxMem.Text = dataGridView1.Rows[e.RowIndex].Cells["MaxMembers"].Value.ToString();
            comboBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["CoachId"].Value.ToString();
            txtCoachName.Text = dataGridView1.Rows[e.RowIndex].Cells["Name"].Value.ToString();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Confirm deletion with the user
                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this class?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    using (SqlCommand co = new SqlCommand("DELETE FROM classTbl WHERE ClassId = @ClassId", con))
                    {
                        if (con.State == ConnectionState.Closed)
                        {
                            con.Open();
                        }

                        // Add the MemberId parameter
                        co.Parameters.AddWithValue("@ClassId", int.Parse(txtClassId.Text));

                        // Execute the DELETE command
                        int rowsAffected = co.ExecuteNonQuery();

                        // Check if a record was deleted
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Class deleted successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No member found with the given ClassId.");
                        }

                        // Refresh the DataGridView
                        DisplayClass();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting class: {ex.Message}");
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
            txtClassId.Clear();
            comboBox1.Text = " ";
            comboBox2.Text = " ";
            txtDescription.Clear();
            txtTotMem.Clear();
            txtMaxMem.Clear();
            comboBox3.Text = " ";
            txtCoachName.Clear();
        }
    }
}
