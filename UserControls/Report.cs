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
using System.IO;
using iTextSharp.text.pdf;
using iTextSharp.text;

namespace GYM_MS_powerGYM.UserControls
{
    public partial class Report : UserControl
    {
        public Report()
        {
            InitializeComponent();
            ReportType();

            // Ensure the buttons exist before wiring events
            if (btnDisplay != null) btnDisplay.Click += btnDisplay_Click;
            if (btnDownload != null) btnDownload.Click += btnDownload_Click;
        }

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\donov\OneDrive\Documents\Gym Management System.mdf"";Integrated Security=True;Connect Timeout=30");

        private void ReportType()
        {
            comboBox1.Items.Add("Members");
            comboBox1.Items.Add("Coaches");
            comboBox1.Items.Add("Classes");
            comboBox1.Items.Add("Billing");
            comboBox1.SelectedIndex = 0;
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            string selectReport = comboBox1.SelectedItem.ToString();
            string query = "";

            switch (selectReport)
            {
                case "Members":
                    query = "SELECT * FROM memberTbl";
                    break;
                case "Coaches":
                    query = "SELECT * FROM coacheTbl";
                    break;
                case "Classes":
                    query = "SELECT * FROM classTbl";
                    break;
                case "Billing":
                    query = "SELECT * FROM billTable";
                    break;
                default:
                    MessageBox.Show("Please select a valid report type.");
                    return;
            }

            DisplayData(query);
        }

        private void DisplayData(string query)
        {
            try
            {
                con.Open();
                SqlDataAdapter sda = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                // Bind data to DataGridView instead of ComboBox
                dataGridView1.DataSource = dt;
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


        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf",
                    FileName = "Report.pdf"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Create PDF document
                        using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            Document doc = new Document(PageSize.A4, 10f, 10f, 10f, 10f);
                            PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                            doc.Open();

                            // Add a title
                            Paragraph title = new Paragraph($"{comboBox1.SelectedItem} Report")
                            {
                                Alignment = Element.ALIGN_CENTER,
                                SpacingAfter = 20f
                            };
                            doc.Add(title);

                            // Create a table with the same number of columns as the DataGridView
                            PdfPTable table = new PdfPTable(dataGridView1.Columns.Count)
                            {
                                WidthPercentage = 100
                            };

                            // Add column headers
                            foreach (DataGridViewColumn column in dataGridView1.Columns)
                            {
                                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText))
                                {
                                    BackgroundColor = BaseColor.LIGHT_GRAY
                                };
                                table.AddCell(cell);
                            }

                            // Add rows
                            foreach (DataGridViewRow row in dataGridView1.Rows)
                            {
                                foreach (DataGridViewCell cell in row.Cells)
                                {
                                    table.AddCell(cell.Value?.ToString() ?? "");
                                }
                            }

                            // Add the table to the document
                            doc.Add(table);
                            doc.Close();
                        }

                        MessageBox.Show("PDF Exported Successfully.", "Info");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("No data to export!", "Info");
            }
        }

        private void Report_Load(object sender, EventArgs e)
        {

        }
    }
}
