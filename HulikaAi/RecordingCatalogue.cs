
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace HulikaAi
{
    public partial class RecordingCatalogue : Form
    {
        public RecordingCatalogue()
        {
            InitializeComponent();
            LoadRecordings();
        }

        // LOAD RECORDINGS
        private void LoadRecordings()
        {
            string folderPath = Path.Combine(
                Application.StartupPath, "Recordings");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            dgvRecordings.Rows.Clear();
            dgvRecordings.Columns.Clear();

            dgvRecordings.Columns.Add(
                "FileName", "Recording Name");

            dgvRecordings.Columns.Add(
                "Date", "Date Modified");

            dgvRecordings.Columns.Add(
                "Location", "File Location");

            dgvRecordings.Columns["Location"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            string[] files = Directory.GetFiles(
                folderPath, "*.mp4");

            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);

                dgvRecordings.Rows.Add(
                    info.Name,
                    info.LastWriteTime.ToString("yyyy-MM-dd HH:mm"),
                    info.FullName
                );
            }
        }

        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRecordings();
            MessageBox.Show("Recording catalogue refreshed!");
        }

        // PLAY RECORDING BUTTON
        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (dgvRecordings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a recording first.");
                return;
            }

            string filePath = dgvRecordings.SelectedRows[0]
                .Cells["Location"].Value.ToString();

            if (File.Exists(filePath))
            {
                Process.Start(filePath);
            }
            else
            {
                MessageBox.Show("Recording file not found.");
            }
        }

        // OPEN FOLDER BUTTON
        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            string folderPath = Path.Combine(
                Application.StartupPath, "Recordings");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            Process.Start("explorer.exe", folderPath);
        }

        // SEARCH BUTTON
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            foreach (DataGridViewRow row in dgvRecordings.Rows)
            {
                if (!row.IsNewRow)
                {
                    string fileName = row.Cells["FileName"]
                        .Value.ToString();

                    row.Visible = fileName.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
        }

        // DELETE RECORDING BUTTON
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRecordings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a recording first.");
                return;
            }

            string filePath = dgvRecordings.SelectedRows[0]
                .Cells["Location"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to permanently delete this recording?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                        LoadRecordings();

                        MessageBox.Show(
                            "Recording deleted successfully!",
                            "HuliKamera",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );
                    }
                    else
                    {
                        MessageBox.Show("Recording file not found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Unable to delete recording: " + ex.Message);
                }
            }
        }

        // NAVIGATION PAINT
        private void Navigation_Paint(object sender, PaintEventArgs e)
        {

        }

        // FORM LOAD
        private void RecordingCatalogue_Load(object sender, EventArgs e)
        {

        }
    }
}
