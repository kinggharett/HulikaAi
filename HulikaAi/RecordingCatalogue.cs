
using System;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;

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
                Directory.CreateDirectory(folderPath);

            dgvRecordings.Rows.Clear();
            dgvRecordings.Columns.Clear();

            // GRID COLUMNS
            dgvRecordings.Columns.Add(
                "FileName", "Recording Name");

            dgvRecordings.Columns.Add(
                "Date", "Date Recorded");

            dgvRecordings.Columns.Add(
                "Size", "File Size");

            dgvRecordings.Columns.Add(
                "Location", "File Location");

            dgvRecordings.Columns["FileName"].Width = 180;
            dgvRecordings.Columns["Date"].Width = 150;
            dgvRecordings.Columns["Size"].Width = 100;

            dgvRecordings.Columns["Location"].AutoSizeMode =
                DataGridViewAutoSizeColumnMode.Fill;

            // FIND AVI RECORDINGS
            string[] files = Directory.GetFiles(
                folderPath, "*.avi");

            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);

                string fileSize =
                    (info.Length / 1024.0 / 1024.0)
                    .ToString("0.00") + " MB";

                dgvRecordings.Rows.Add(
                    info.Name,
                    info.LastWriteTime.ToString("yyyy-MM-dd HH:mm"),
                    fileSize,
                    info.FullName
                );
            }

            // GRID SETTINGS
            dgvRecordings.AllowUserToAddRows = false;
            dgvRecordings.ReadOnly = true;
            dgvRecordings.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvRecordings.MultiSelect = false;
            dgvRecordings.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.AllCells;
        }

        // CLOSE BUTTON
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // REFRESH BUTTON
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRecordings();

            MessageBox.Show(
                "Recording catalogue refreshed!",
                "HuliKameraAI");
        }

        // PLAY RECORDING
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

        // OPEN RECORDINGS FOLDER
        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            string folderPath = Path.Combine(
                Application.StartupPath, "Recordings");

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            Process.Start("explorer.exe", folderPath);
        }

        // SEARCH RECORDINGS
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

        // DELETE RECORDING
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
                MessageBoxIcon.Warning);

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
                            "HuliKameraAI");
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

        private void Navigation_Paint(object sender, PaintEventArgs e)
        {
        }

        private void RecordingCatalogue_Load(object sender, EventArgs e)
        {
        }
    }
}
