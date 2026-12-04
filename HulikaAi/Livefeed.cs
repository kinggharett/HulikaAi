
using System;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using Accord.Video.FFMPEG;

namespace HulikaAi
{
    public partial class Livefeed : Form
    {
        private FilterInfoCollection cameras;
        private VideoCaptureDevice camera;

        // Recording variables
        private VideoFileWriter writer;
        private Stopwatch recordingTimer;
        private bool isRecording = false;

        private string recordingFolder =
            Path.Combine(Application.StartupPath, "Recordings");

        private const int RecordingDuration = 60;
        private const int RecordingFPS = 25;

        public Livefeed()
        {
            InitializeComponent();

            Directory.CreateDirectory(recordingFolder);

            cameras = new FilterInfoCollection(
                FilterCategory.VideoInputDevice
            );

            cmbCameras.Items.Clear();

            foreach (FilterInfo device in cameras)
            {
                cmbCameras.Items.Add(device.Name);
            }

            if (cmbCameras.Items.Count > 0)
            {
                cmbCameras.SelectedIndex = 0;
            }
            else
            {
                MessageBox.Show("No camera detected. Please connect DroidCam.");
            }
        }

        // START CAMERA AND AUTOMATIC RECORDING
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

            isRecording = true;
            recordingTimer = new Stopwatch();

            camera.NewFrame += Camera_NewFrame;
            camera.Start();
        }

        // CAMERA FRAME PROCESSING
        private void Camera_NewFrame(
            object sender,
            NewFrameEventArgs eventArgs)
        {
            Bitmap frame = (Bitmap)eventArgs.Frame.Clone();

            try
            {
                // Initialize video recording
                if (isRecording && writer == null)
                {
                    string filename = "Recording_" +
                        DateTime.Now.ToString("yyyyMMdd_HHmmss") +
                        ".avi";

                    string filepath = Path.Combine(
                        recordingFolder, filename
                    );

                    writer = new VideoFileWriter();

                    writer.Open(
                        filepath,
                        frame.Width,
                        frame.Height,
                        RecordingFPS,
                        VideoCodec.MPEG4
                    );

                    recordingTimer.Start();
                }

                // Save frames into video
                if (isRecording && writer != null)
                {
                    writer.WriteVideoFrame(frame);

                    // Automatically stop after 60 seconds
                    if (recordingTimer.Elapsed.TotalSeconds >=
                        RecordingDuration)
                    {
                        StopRecording();

                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke(new Action(() =>
                            {
                                MessageBox.Show(
                                    "Recording completed and saved!",
                                    "HuliKameraAI"
                                );
                            }));
                        }
                    }
                }

                // Display live feed
                if (!picCamera.IsDisposed &&
                    picCamera.IsHandleCreated)
                {
                    Bitmap displayFrame =
                        (Bitmap)frame.Clone();

                    picCamera.BeginInvoke(new Action(() =>
                    {
                        Image oldImage = picCamera.Image;
                        picCamera.Image = displayFrame;

                        if (oldImage != null)
                            oldImage.Dispose();
                    }));
                }
            }
            catch (Exception ex)
            {
                StopRecording();

                if (!IsDisposed && IsHandleCreated)
                {
                    BeginInvoke(new Action(() =>
                    {
                        MessageBox.Show(
                            "Recording error: " + ex.Message
                        );
                    }));
                }
            }
            finally
            {
                frame.Dispose();
            }
        }

        // STOP AND SAVE RECORDING
        private void StopRecording()
        {
            isRecording = false;

            if (recordingTimer != null)
                recordingTimer.Stop();

            if (writer != null)
            {
                writer.Close();
                writer.Dispose();
                writer = null;
            }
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

            StopRecording();

            if (picCamera.Image != null)
            {
                picCamera.Image.Dispose();
                picCamera.Image = null;
            }
        }

        // OPEN RECORDING CATALOGUE
        private void btnOpenCatalogue_Click(object sender, EventArgs e)
        {
            RecordingCatalogue catalogue =
                new RecordingCatalogue();

            catalogue.ShowDialog();
        }

        // CLOSE FORM
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (camera != null)
            {
                camera.NewFrame -= Camera_NewFrame;

                camera.SignalToStop();
                camera.WaitForStop();

                camera = null;
            }

            StopRecording();

            if (picCamera.Image != null)
            {
                picCamera.Image.Dispose();
                picCamera.Image = null;
            }

            base.OnFormClosing(e);
        }

        private void Livefeed_Load(object sender, EventArgs e)
        {
        }
    }
}
