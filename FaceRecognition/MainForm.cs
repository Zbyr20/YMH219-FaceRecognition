using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using FaceRecognition.Vision;
using OpenCvSharp.Extensions;
using Mat = OpenCvSharp.Mat;

namespace FaceRecognition
{
    public partial class MainForm : Form
    {
        private const int BurstSampleCount = 10;

        private readonly string _dataRoot = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-FaceRecognition");

        private FaceDetector _detector;
        private readonly FaceRecognizerService _recognizer = new FaceRecognizerService();
        private FaceProcessor _processor;
        private FaceDataset _dataset;
        private readonly CameraSource _camera = new CameraSource();

        private volatile bool _uiBusy;     // önceki kare ekrana basılmadan yenisini işleme
        private int _burstRemaining;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            _dataset = new FaceDataset(Path.Combine(_dataRoot, "dataset"));

            try
            {
                string cascade = Path.Combine(AppContext.BaseDirectory, "Data", "haarcascade_frontalface_default.xml");
                _detector = new FaceDetector(cascade);
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidDataException)
            {
                MessageBox.Show(ex.Message, "Model Dosyası Bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
                grpSource.Enabled = false;
                grpTrain.Enabled = false;
                lblModelState.Text = "Yüz algılama modeli yok — uygulama sınırlı çalışır.";
                return;
            }

            _processor = new FaceProcessor(_detector, _recognizer)
            {
                CaptureFolder = Path.Combine(_dataRoot, "captures")
            };

            _camera.FrameCaptured += Camera_FrameCaptured;
            _camera.Stopped += (s, reason) => RunOnUi(() => OnCameraStopped(reason));

            try
            {
                if (_recognizer.TryLoad(_dataset.RootFolder))
                    lblModelState.Text = "Kayıtlı model yüklendi (" + _recognizer.LabelCount + " etiket).";
                else
                    lblModelState.Text = "Model eğitilmedi — yalnızca algılama yapılır.";
            }
            catch (Exception ex)
            {
                lblModelState.Text = "Kayıtlı model okunamadı, yeniden eğitin.";
                Debug.WriteLine(ex);
            }

            trkThreshold.Value = (int)_recognizer.UnknownThreshold;
            UpdateThresholdLabel();
            RefreshLabels();
            UpdateButtons();
        }

        // ============================================================ kamera

        private void BtnCamStart_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                _camera.Start((int)numCamera.Value);
                lblSource.Text = "Kaynak: Kamera " + numCamera.Value;
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Kamera Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                // OpenCV yerel kütüphanesi yüklenemezse (ör. x86 derleme) buraya düşer
                MessageBox.Show("Kamera başlatılamadı: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                UpdateButtons();
            }
        }

        private void BtnCamStop_Click(object sender, EventArgs e)
        {
            StopCamera();
        }

        private void StopCamera()
        {
            burstTimer.Stop();
            _burstRemaining = 0;
            _camera.Stop();
            lblSource.Text = "Kaynak: —";
            UpdateButtons();
        }

        private void OnCameraStopped(string reason)
        {
            StopCamera();
            MessageBox.Show(reason, "Kamera", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Arka plan iş parçacığında çalışır (CameraSource döngüsü).</summary>
        private void Camera_FrameCaptured(object sender, Mat frame)
        {
            using (frame)
            {
                if (_uiBusy) return;   // arayüz yetişemiyorsa kareyi atla

                List<DetectedFace> faces = _processor.Process(frame);
                Bitmap bmp = frame.ToBitmap();
                FaceAnnotator.Draw(bmp, faces);

                _uiBusy = true;
                RunOnUi(() =>
                {
                    ShowImage(bmp);
                    ShowResults(faces);
                    _uiBusy = false;
                });
            }
        }

        // ============================================================ dosyadan görüntü

        private void BtnSelectImage_Click(object sender, EventArgs e)
        {
            if (openImageDialog.ShowDialog(this) != DialogResult.OK) return;
            if (_camera.IsRunning) StopCamera();

            using (Mat img = OpenCvSharp.Cv2.ImRead(openImageDialog.FileName, OpenCvSharp.ImreadModes.Color))
            {
                if (img.Empty())
                {
                    MessageBox.Show("Görüntü okunamadı veya desteklenmeyen biçim:\n" + openImageDialog.FileName,
                        "Görüntü Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<DetectedFace> faces = _processor.Process(img);
                Bitmap bmp = img.ToBitmap();
                FaceAnnotator.Draw(bmp, faces);
                ShowImage(bmp);
                ShowResults(faces);
                lblSource.Text = "Kaynak: " + Path.GetFileName(openImageDialog.FileName);
            }
            UpdateButtons();
        }

        // ============================================================ eğitim

        private void BtnAddSample_Click(object sender, EventArgs e)
        {
            AddSampleFromLastFrame(true);
        }

        private bool AddSampleFromLastFrame(bool showErrors)
        {
            string label = FaceDataset.NormalizeLabel(txtPerson.Text);
            if (label == null)
            {
                if (showErrors) MessageBox.Show("Önce etiket (kişi adı) yazın.", "Örnek Ekle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtPerson.Focus();
                return false;
            }

            using (Mat face = _processor.TakeLastFace())
            {
                if (face == null)
                {
                    if (showErrors) MessageBox.Show("Görüntüde yüz algılanmadı. Kameraya bakın veya yüz içeren bir resim seçin.",
                        "Örnek Ekle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }

                try
                {
                    _dataset.AddSample(label, face);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
                {
                    MessageBox.Show("Örnek kaydedilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            RefreshLabels();
            lblStatus.Text = "'" + label + "' için örnek eklendi.";
            return true;
        }

        private void BtnBurst_Click(object sender, EventArgs e)
        {
            if (FaceDataset.NormalizeLabel(txtPerson.Text) == null)
            {
                MessageBox.Show("Önce etiket (kişi adı) yazın.", "Örnek Ekle", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _burstRemaining = BurstSampleCount;
            burstTimer.Start();
            UpdateButtons();
        }

        private void BurstTimer_Tick(object sender, EventArgs e)
        {
            if (_burstRemaining <= 0 || !_camera.IsRunning)
            {
                burstTimer.Stop();
                _burstRemaining = 0;
                lblStatus.Text = "Seri örnek alma bitti.";
                UpdateButtons();
                return;
            }

            if (AddSampleFromLastFrame(false))
            {
                _burstRemaining--;
                lblStatus.Text = "Seri örnek: " + (BurstSampleCount - _burstRemaining) + "/" + BurstSampleCount +
                                 " — başınızı hafifçe çevirin";
            }
        }

        private void BtnTrain_Click(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                _recognizer.Train(_dataset);
                lblModelState.Text = "Model eğitildi: " + _recognizer.LabelCount + " etiket, " +
                                     _dataset.TotalSamples + " örnek.";
                lblStatus.Text = "Eğitim tamamlandı.";
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Eğitim", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Model eğitilemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void BtnDeleteLabel_Click(object sender, EventArgs e)
        {
            if (lstLabels.SelectedItem == null) return;
            var item = (KeyValuePair<string, int>)lstLabels.SelectedItem;

            if (MessageBox.Show("'" + item.Key + "' etiketinin " + item.Value + " örneği silinsin mi?\n" +
                                "Silme sonrası modeli yeniden eğitmeniz gerekir.", "Etiketi Sil",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                _dataset.DeleteLabel(item.Key);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show("Silinemedi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            RefreshLabels();
        }

        private void BtnOpenFolder_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(_dataRoot);
            Process.Start(new ProcessStartInfo { FileName = _dataRoot, UseShellExecute = true });
        }

        private void LstLabels_Format(object sender, ListControlConvertEventArgs e)
        {
            var kv = (KeyValuePair<string, int>)e.ListItem;
            e.Value = kv.Key + "  —  " + kv.Value + " örnek";
        }

        private void LstLabels_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstLabels.SelectedItem == null) return;
            txtPerson.Text = ((KeyValuePair<string, int>)lstLabels.SelectedItem).Key;
        }

        // ============================================================ ayarlar

        private void TrkThreshold_Scroll(object sender, EventArgs e)
        {
            _recognizer.UnknownThreshold = trkThreshold.Value;
            UpdateThresholdLabel();
        }

        private void ChkSaveDetected_CheckedChanged(object sender, EventArgs e)
        {
            if (_processor != null) _processor.SaveDetectedFaces = chkSaveDetected.Checked;
        }

        private void UpdateThresholdLabel()
        {
            lblThreshold.Text = "Bilinmiyor eşiği (uzaklık): " + trkThreshold.Value;
        }

        // ============================================================ arayüz

        private void ShowImage(Bitmap bmp)
        {
            Image old = picDisplay.Image;
            picDisplay.Image = bmp;
            if (old != null) old.Dispose();
        }

        private void ShowResults(List<DetectedFace> faces)
        {
            lblFaceCount.Text = "Algılanan yüz: " + faces.Count;

            if (faces.Count == 0)
            {
                lblPrediction.Text = "—";
                lblPrediction.ForeColor = SystemColors.ControlText;
                return;
            }

            DetectedFace first = faces[0];
            foreach (DetectedFace f in faces)
                if (f.Bounds.Width * f.Bounds.Height > first.Bounds.Width * first.Bounds.Height) first = f;

            if (first.Prediction == null)
            {
                lblPrediction.Text = "Model eğitilmedi";
                lblPrediction.ForeColor = Color.DarkOrange;
            }
            else
            {
                lblPrediction.Text = first.Prediction.DisplayText;
                lblPrediction.ForeColor = first.Prediction.IsKnown ? Color.SeaGreen : Color.Firebrick;
            }
        }

        private void RefreshLabels()
        {
            lstLabels.BeginUpdate();
            lstLabels.Items.Clear();
            foreach (KeyValuePair<string, int> kv in _dataset.GetLabelCounts()) lstLabels.Items.Add(kv);
            lstLabels.EndUpdate();
            grpTrain.Text = "Eğitim / Veri Ekleme (" + lstLabels.Items.Count + " etiket)";
        }

        private void UpdateButtons()
        {
            bool cam = _camera.IsRunning;
            bool bursting = _burstRemaining > 0;
            btnCamStart.Enabled = !cam;
            btnCamStop.Enabled = cam;
            numCamera.Enabled = !cam;
            btnBurst.Enabled = cam && !bursting;
            btnAddSample.Enabled = !bursting;
            btnTrain.Enabled = !bursting;
            lblCamState.Text = cam ? "●  KAMERA AÇIK" : "■  KAMERA KAPALI";
            lblCamState.BackColor = cam ? Color.SeaGreen : Color.DimGray;
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || Disposing) return;
            try
            {
                if (InvokeRequired) BeginInvoke(action);
                else action();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }   // form kapanırken
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            burstTimer.Stop();
            _camera.Dispose();
            _recognizer.Dispose();
            if (_detector != null) _detector.Dispose();
        }
    }
}
