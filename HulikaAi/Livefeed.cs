
using System;
using System.Drawing;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;

namespace HulikaAi
{
    public partial class Livefeed : Form
    {
        private FilterInfoCollection cameras;
        private VideoCaptureDevice camera;

        public Livefeed()
        {
            InitializeComponent();

            // Detect available cameras
            cameras = new FilterInfoCollection(
                FilterCategory.VideoInputDevice
            );

            // Add detected cameras to ComboBox
            cmbCameras.Items.Clear();

            foreach (FilterInfo device in cameras)
            {
                cmbCameras.Items.Add(device.Name);
            }

            // Select first available camera
            if (cmbCameras.Items.Count > 0)
            {
                cmbCameras.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("No camera detected. Please connect DroidCam.");
            }
        }

        // START CAMERA
        private void btnStartCamera_Click(object sender, EventArgs e)
        {
            if (cmbCameras.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a camera.");
                return;
            }

            if (camera != null && camera.IsRunning)
                return;

            camera = new VideoCaptureDevice(
                cameras[cmbCameras.SelectedIndex].MonikerString
            );

            camera.NewFrame += Camera_NewFrame;
            camera.Start();
        }

        // DISPLAY LIVE CAMERA FEED
        private void Camera_NewFrame(
            object sender,
            NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();

            if (picCamera.IsDisposed || !picCamera.IsHandleCreated)
            {
                frame.Dispose();
                return;
            }

            picCamera.BeginInvoke(new Action(() =>
            {
                Image oldImage = picCamera.Image;

                picCamera.Image = frame;

                if (oldImage != null)
                {
                    oldImage.Dispose();
                }
            }));
        }

        // STOP CAMERA
        private void btnStopCamera_Click(object sender, EventArgs e)
        {
            if (camera != null)
            {
                camera.NewFrame -= Camera_NewFrame;
                camera.SignalToStop();
                camera.WaitForStop();
                camera = null;
            }

            if (picCamera.Image != null)
            {
                picCamera.Image.Dispose();
                picCamera.Image = null;
            }
        }

        // CLOSE FORM SAFELY
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (camera != null)
            {
                camera.NewFrame -= Camera_NewFrame;
                camera.SignalToStop();
                camera.WaitForStop();
                camera = null;
            }

            base.OnFormClosing(e);
        }

        private void btnOpenCatalogue_Click(object sender, EventArgs e)
        {
            RecordingCatalogue catalogue = new RecordingCatalogue();
            catalogue.ShowDialog();
        }

        private void Livefeed_Load(object sender, EventArgs e)
        {

        }
    }
}
