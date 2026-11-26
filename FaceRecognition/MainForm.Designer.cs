namespace FaceRecognition
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picDisplay = new System.Windows.Forms.PictureBox();
            this.grpSource = new System.Windows.Forms.GroupBox();
            this.lblCamera = new System.Windows.Forms.Label();
            this.numCamera = new System.Windows.Forms.NumericUpDown();
            this.lblCamState = new System.Windows.Forms.Label();
            this.btnCamStart = new System.Windows.Forms.Button();
            this.btnCamStop = new System.Windows.Forms.Button();
            this.btnSelectImage = new System.Windows.Forms.Button();
            this.grpResult = new System.Windows.Forms.GroupBox();
            this.lblFaceCount = new System.Windows.Forms.Label();
            this.lblPrediction = new System.Windows.Forms.Label();
            this.lblModelState = new System.Windows.Forms.Label();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.trkThreshold = new System.Windows.Forms.TrackBar();
            this.grpTrain = new System.Windows.Forms.GroupBox();
            this.lblPerson = new System.Windows.Forms.Label();
            this.txtPerson = new System.Windows.Forms.TextBox();
            this.btnAddSample = new System.Windows.Forms.Button();
            this.btnBurst = new System.Windows.Forms.Button();
            this.lstLabels = new System.Windows.Forms.ListBox();
            this.btnTrain = new System.Windows.Forms.Button();
            this.btnDeleteLabel = new System.Windows.Forms.Button();
            this.btnOpenFolder = new System.Windows.Forms.Button();
            this.chkSaveDetected = new System.Windows.Forms.CheckBox();
            this.lblPrivacy = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblSource = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.openImageDialog = new System.Windows.Forms.OpenFileDialog();
            this.burstTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picDisplay)).BeginInit();
            this.grpSource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCamera)).BeginInit();
            this.grpResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkThreshold)).BeginInit();
            this.grpTrain.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            //
            // picDisplay
            //
            this.picDisplay.BackColor = System.Drawing.Color.Black;
            this.picDisplay.Location = new System.Drawing.Point(12, 12);
            this.picDisplay.Name = "picDisplay";
            this.picDisplay.Size = new System.Drawing.Size(640, 480);
            this.picDisplay.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDisplay.TabIndex = 0;
            this.picDisplay.TabStop = false;
            //
            // grpSource
            //
            this.grpSource.Controls.Add(this.lblCamera);
            this.grpSource.Controls.Add(this.numCamera);
            this.grpSource.Controls.Add(this.lblCamState);
            this.grpSource.Controls.Add(this.btnCamStart);
            this.grpSource.Controls.Add(this.btnCamStop);
            this.grpSource.Controls.Add(this.btnSelectImage);
            this.grpSource.Location = new System.Drawing.Point(664, 12);
            this.grpSource.Name = "grpSource";
            this.grpSource.Size = new System.Drawing.Size(316, 140);
            this.grpSource.TabIndex = 1;
            this.grpSource.TabStop = false;
            this.grpSource.Text = "Görüntü Kaynağı";
            //
            // lblCamera
            //
            this.lblCamera.AutoSize = true;
            this.lblCamera.Location = new System.Drawing.Point(12, 27);
            this.lblCamera.Name = "lblCamera";
            this.lblCamera.Size = new System.Drawing.Size(77, 15);
            this.lblCamera.TabIndex = 0;
            this.lblCamera.Text = "Kamera no:";
            //
            // numCamera
            //
            this.numCamera.Location = new System.Drawing.Point(95, 24);
            this.numCamera.Maximum = new decimal(new int[] {
            9,
            0,
            0,
            0});
            this.numCamera.Name = "numCamera";
            this.numCamera.Size = new System.Drawing.Size(50, 23);
            this.numCamera.TabIndex = 1;
            //
            // lblCamState
            //
            this.lblCamState.BackColor = System.Drawing.Color.DimGray;
            this.lblCamState.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCamState.ForeColor = System.Drawing.Color.White;
            this.lblCamState.Location = new System.Drawing.Point(155, 23);
            this.lblCamState.Name = "lblCamState";
            this.lblCamState.Size = new System.Drawing.Size(148, 25);
            this.lblCamState.TabIndex = 2;
            this.lblCamState.Text = "■  KAMERA KAPALI";
            this.lblCamState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // btnCamStart
            //
            this.btnCamStart.Location = new System.Drawing.Point(12, 58);
            this.btnCamStart.Name = "btnCamStart";
            this.btnCamStart.Size = new System.Drawing.Size(143, 32);
            this.btnCamStart.TabIndex = 3;
            this.btnCamStart.Text = "▶ Kamerayı Başlat";
            this.btnCamStart.UseVisualStyleBackColor = true;
            this.btnCamStart.Click += new System.EventHandler(this.BtnCamStart_Click);
            //
            // btnCamStop
            //
            this.btnCamStop.Location = new System.Drawing.Point(161, 58);
            this.btnCamStop.Name = "btnCamStop";
            this.btnCamStop.Size = new System.Drawing.Size(142, 32);
            this.btnCamStop.TabIndex = 4;
            this.btnCamStop.Text = "■ Kamerayı Durdur";
            this.btnCamStop.UseVisualStyleBackColor = true;
            this.btnCamStop.Click += new System.EventHandler(this.BtnCamStop_Click);
            //
            // btnSelectImage
            //
            this.btnSelectImage.Location = new System.Drawing.Point(12, 96);
            this.btnSelectImage.Name = "btnSelectImage";
            this.btnSelectImage.Size = new System.Drawing.Size(291, 32);
            this.btnSelectImage.TabIndex = 5;
            this.btnSelectImage.Text = "🖼 Görüntü Seç...";
            this.btnSelectImage.UseVisualStyleBackColor = true;
            this.btnSelectImage.Click += new System.EventHandler(this.BtnSelectImage_Click);
            //
            // grpResult
            //
            this.grpResult.Controls.Add(this.lblFaceCount);
            this.grpResult.Controls.Add(this.lblPrediction);
            this.grpResult.Controls.Add(this.lblModelState);
            this.grpResult.Controls.Add(this.lblThreshold);
            this.grpResult.Controls.Add(this.trkThreshold);
            this.grpResult.Location = new System.Drawing.Point(664, 158);
            this.grpResult.Name = "grpResult";
            this.grpResult.Size = new System.Drawing.Size(316, 170);
            this.grpResult.TabIndex = 2;
            this.grpResult.TabStop = false;
            this.grpResult.Text = "Sonuç";
            //
            // lblFaceCount
            //
            this.lblFaceCount.AutoSize = true;
            this.lblFaceCount.Location = new System.Drawing.Point(12, 22);
            this.lblFaceCount.Name = "lblFaceCount";
            this.lblFaceCount.Size = new System.Drawing.Size(100, 15);
            this.lblFaceCount.TabIndex = 0;
            this.lblFaceCount.Text = "Algılanan yüz: 0";
            //
            // lblPrediction
            //
            this.lblPrediction.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPrediction.Location = new System.Drawing.Point(12, 42);
            this.lblPrediction.Name = "lblPrediction";
            this.lblPrediction.Size = new System.Drawing.Size(291, 28);
            this.lblPrediction.TabIndex = 1;
            this.lblPrediction.Text = "—";
            //
            // lblModelState
            //
            this.lblModelState.ForeColor = System.Drawing.Color.DimGray;
            this.lblModelState.Location = new System.Drawing.Point(12, 72);
            this.lblModelState.Name = "lblModelState";
            this.lblModelState.Size = new System.Drawing.Size(291, 32);
            this.lblModelState.TabIndex = 2;
            this.lblModelState.Text = "Model durumu";
            //
            // lblThreshold
            //
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new System.Drawing.Point(12, 106);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(160, 15);
            this.lblThreshold.TabIndex = 3;
            this.lblThreshold.Text = "Bilinmiyor eşiği (uzaklık): 70";
            //
            // trkThreshold
            //
            this.trkThreshold.LargeChange = 10;
            this.trkThreshold.Location = new System.Drawing.Point(12, 124);
            this.trkThreshold.Maximum = 150;
            this.trkThreshold.Minimum = 20;
            this.trkThreshold.Name = "trkThreshold";
            this.trkThreshold.Size = new System.Drawing.Size(291, 45);
            this.trkThreshold.SmallChange = 5;
            this.trkThreshold.TabIndex = 4;
            this.trkThreshold.TickFrequency = 10;
            this.trkThreshold.Value = 70;
            this.trkThreshold.Scroll += new System.EventHandler(this.TrkThreshold_Scroll);
            //
            // grpTrain
            //
            this.grpTrain.Controls.Add(this.lblPerson);
            this.grpTrain.Controls.Add(this.txtPerson);
            this.grpTrain.Controls.Add(this.btnAddSample);
            this.grpTrain.Controls.Add(this.btnBurst);
            this.grpTrain.Controls.Add(this.lstLabels);
            this.grpTrain.Controls.Add(this.btnTrain);
            this.grpTrain.Controls.Add(this.btnDeleteLabel);
            this.grpTrain.Controls.Add(this.btnOpenFolder);
            this.grpTrain.Location = new System.Drawing.Point(664, 334);
            this.grpTrain.Name = "grpTrain";
            this.grpTrain.Size = new System.Drawing.Size(316, 236);
            this.grpTrain.TabIndex = 3;
            this.grpTrain.TabStop = false;
            this.grpTrain.Text = "Eğitim / Veri Ekleme";
            //
            // lblPerson
            //
            this.lblPerson.AutoSize = true;
            this.lblPerson.Location = new System.Drawing.Point(12, 24);
            this.lblPerson.Name = "lblPerson";
            this.lblPerson.Size = new System.Drawing.Size(110, 15);
            this.lblPerson.TabIndex = 0;
            this.lblPerson.Text = "Etiket (kişi/sınıf adı):";
            //
            // txtPerson
            //
            this.txtPerson.Location = new System.Drawing.Point(130, 21);
            this.txtPerson.MaxLength = 30;
            this.txtPerson.Name = "txtPerson";
            this.txtPerson.Size = new System.Drawing.Size(173, 23);
            this.txtPerson.TabIndex = 1;
            //
            // btnAddSample
            //
            this.btnAddSample.Location = new System.Drawing.Point(12, 52);
            this.btnAddSample.Name = "btnAddSample";
            this.btnAddSample.Size = new System.Drawing.Size(143, 30);
            this.btnAddSample.TabIndex = 2;
            this.btnAddSample.Text = "+ 1 Örnek Ekle";
            this.btnAddSample.UseVisualStyleBackColor = true;
            this.btnAddSample.Click += new System.EventHandler(this.BtnAddSample_Click);
            //
            // btnBurst
            //
            this.btnBurst.Location = new System.Drawing.Point(161, 52);
            this.btnBurst.Name = "btnBurst";
            this.btnBurst.Size = new System.Drawing.Size(142, 30);
            this.btnBurst.TabIndex = 3;
            this.btnBurst.Text = "+ 10 Örnek (Kamera)";
            this.btnBurst.UseVisualStyleBackColor = true;
            this.btnBurst.Click += new System.EventHandler(this.BtnBurst_Click);
            //
            // lstLabels
            //
            this.lstLabels.FormattingEnabled = true;
            this.lstLabels.IntegralHeight = false;
            this.lstLabels.ItemHeight = 15;
            this.lstLabels.Location = new System.Drawing.Point(12, 90);
            this.lstLabels.Name = "lstLabels";
            this.lstLabels.Size = new System.Drawing.Size(291, 92);
            this.lstLabels.TabIndex = 4;
            this.lstLabels.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.LstLabels_Format);
            this.lstLabels.SelectedIndexChanged += new System.EventHandler(this.LstLabels_SelectedIndexChanged);
            //
            // btnTrain
            //
            this.btnTrain.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTrain.Location = new System.Drawing.Point(12, 190);
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.Size = new System.Drawing.Size(100, 32);
            this.btnTrain.TabIndex = 5;
            this.btnTrain.Text = "Modeli Eğit";
            this.btnTrain.UseVisualStyleBackColor = true;
            this.btnTrain.Click += new System.EventHandler(this.BtnTrain_Click);
            //
            // btnDeleteLabel
            //
            this.btnDeleteLabel.Location = new System.Drawing.Point(118, 190);
            this.btnDeleteLabel.Name = "btnDeleteLabel";
            this.btnDeleteLabel.Size = new System.Drawing.Size(85, 32);
            this.btnDeleteLabel.TabIndex = 6;
            this.btnDeleteLabel.Text = "Etiketi Sil";
            this.btnDeleteLabel.UseVisualStyleBackColor = true;
            this.btnDeleteLabel.Click += new System.EventHandler(this.BtnDeleteLabel_Click);
            //
            // btnOpenFolder
            //
            this.btnOpenFolder.Location = new System.Drawing.Point(209, 190);
            this.btnOpenFolder.Name = "btnOpenFolder";
            this.btnOpenFolder.Size = new System.Drawing.Size(94, 32);
            this.btnOpenFolder.TabIndex = 7;
            this.btnOpenFolder.Text = "Klasörü Aç";
            this.btnOpenFolder.UseVisualStyleBackColor = true;
            this.btnOpenFolder.Click += new System.EventHandler(this.BtnOpenFolder_Click);
            //
            // chkSaveDetected
            //
            this.chkSaveDetected.AutoSize = true;
            this.chkSaveDetected.Location = new System.Drawing.Point(12, 500);
            this.chkSaveDetected.Name = "chkSaveDetected";
            this.chkSaveDetected.Size = new System.Drawing.Size(300, 19);
            this.chkSaveDetected.TabIndex = 4;
            this.chkSaveDetected.Text = "Algılanan yüzleri ayrı klasöre kaydet (captures, saniyede 1)";
            this.chkSaveDetected.UseVisualStyleBackColor = true;
            this.chkSaveDetected.CheckedChanged += new System.EventHandler(this.ChkSaveDetected_CheckedChanged);
            //
            // lblPrivacy
            //
            this.lblPrivacy.ForeColor = System.Drawing.Color.DimGray;
            this.lblPrivacy.Location = new System.Drawing.Point(12, 524);
            this.lblPrivacy.Name = "lblPrivacy";
            this.lblPrivacy.Size = new System.Drawing.Size(640, 40);
            this.lblPrivacy.TabIndex = 5;
            this.lblPrivacy.Text = "Bu uygulama yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmalıdır. " +
    "Tüm veriler bu bilgisayarda kalır; hiçbir görüntü ağ üzerinden gönderilmez.";
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblSource,
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 576);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(992, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 6;
            //
            // lblSource
            //
            this.lblSource.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.lblSource.Name = "lblSource";
            this.lblSource.Size = new System.Drawing.Size(70, 17);
            this.lblSource.Text = "Kaynak: —";
            //
            // lblStatus
            //
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(40, 17);
            this.lblStatus.Text = "Hazır";
            //
            // openImageDialog
            //
            this.openImageDialog.Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*";
            this.openImageDialog.Title = "Yüz içeren bir görüntü seçin";
            //
            // burstTimer
            //
            this.burstTimer.Interval = 300;
            this.burstTimer.Tick += new System.EventHandler(this.BurstTimer_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(992, 598);
            this.Controls.Add(this.picDisplay);
            this.Controls.Add(this.grpSource);
            this.Controls.Add(this.grpResult);
            this.Controls.Add(this.grpTrain);
            this.Controls.Add(this.chkSaveDetected);
            this.Controls.Add(this.lblPrivacy);
            this.Controls.Add(this.statusStrip);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - OpenCV Yüz Algılama ve Tanıma";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picDisplay)).EndInit();
            this.grpSource.ResumeLayout(false);
            this.grpSource.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numCamera)).EndInit();
            this.grpResult.ResumeLayout(false);
            this.grpResult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkThreshold)).EndInit();
            this.grpTrain.ResumeLayout(false);
            this.grpTrain.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picDisplay;
        private System.Windows.Forms.GroupBox grpSource;
        private System.Windows.Forms.Label lblCamera;
        private System.Windows.Forms.NumericUpDown numCamera;
        private System.Windows.Forms.Label lblCamState;
        private System.Windows.Forms.Button btnCamStart;
        private System.Windows.Forms.Button btnCamStop;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.GroupBox grpResult;
        private System.Windows.Forms.Label lblFaceCount;
        private System.Windows.Forms.Label lblPrediction;
        private System.Windows.Forms.Label lblModelState;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.TrackBar trkThreshold;
        private System.Windows.Forms.GroupBox grpTrain;
        private System.Windows.Forms.Label lblPerson;
        private System.Windows.Forms.TextBox txtPerson;
        private System.Windows.Forms.Button btnAddSample;
        private System.Windows.Forms.Button btnBurst;
        private System.Windows.Forms.ListBox lstLabels;
        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Button btnDeleteLabel;
        private System.Windows.Forms.Button btnOpenFolder;
        private System.Windows.Forms.CheckBox chkSaveDetected;
        private System.Windows.Forms.Label lblPrivacy;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblSource;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.OpenFileDialog openImageDialog;
        private System.Windows.Forms.Timer burstTimer;
    }
}
