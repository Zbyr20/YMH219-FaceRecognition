using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>Bir karede bulunan tek bir yüz.</summary>
    public class DetectedFace
    {
        public Rect Bounds { get; private set; }
        public PredictionResult Prediction { get; private set; }   // model yoksa null

        public DetectedFace(Rect bounds, PredictionResult prediction)
        {
            Bounds = bounds;
            Prediction = prediction;
        }
    }

    /// <summary>
    /// Algılama + tanıma hattını (pipeline) tek yerde toplar:
    /// renkli kare -> gri -> yüz bul -> her yüzü kes -> tahmin et.
    /// Kamera ve dosya modunda aynı sınıf kullanılır.
    /// </summary>
    public class FaceProcessor
    {
        private readonly FaceDetector _detector;
        private readonly FaceRecognizerService _recognizer;
        private readonly object _lastFaceLock = new object();
        private Mat _lastLargestFace;
        private DateTime _lastCaptureSave = DateTime.MinValue;

        /// <summary>Açıksa algılanan yüzler (saniyede en fazla bir kez) bu klasöre kaydedilir.</summary>
        public string CaptureFolder { get; set; }
        public bool SaveDetectedFaces { get; set; }

        public FaceProcessor(FaceDetector detector, FaceRecognizerService recognizer)
        {
            _detector = detector;
            _recognizer = recognizer;
        }

        public List<DetectedFace> Process(Mat bgr)
        {
            var result = new List<DetectedFace>();
            using (Mat gray = ImageUtils.ToGray(bgr))
            {
                Rect[] faces = _detector.Detect(gray);
                Rect largest = faces.OrderByDescending(r => r.Width * r.Height).FirstOrDefault();

                foreach (Rect r in faces)
                {
                    using (Mat crop = ImageUtils.CropFace(gray, r))
                    {
                        PredictionResult p = _recognizer.Predict(crop);
                        result.Add(new DetectedFace(r, p));

                        if (r == largest) RememberLargest(crop);
                        if (SaveDetectedFaces) TrySaveCapture(crop, p);
                    }
                }

                if (faces.Length == 0) RememberLargest(null);
            }
            return result;
        }

        /// <summary>Son karedeki en büyük yüzün kopyası (örnek eklemek için). Yoksa null.</summary>
        public Mat TakeLastFace()
        {
            lock (_lastFaceLock)
            {
                return _lastLargestFace != null ? _lastLargestFace.Clone() : null;
            }
        }

        private void RememberLargest(Mat crop)
        {
            lock (_lastFaceLock)
            {
                if (_lastLargestFace != null) _lastLargestFace.Dispose();
                _lastLargestFace = crop != null ? crop.Clone() : null;
            }
        }

        private void TrySaveCapture(Mat crop, PredictionResult p)
        {
            if (string.IsNullOrEmpty(CaptureFolder)) return;
            if ((DateTime.Now - _lastCaptureSave).TotalSeconds < 1) return;
            _lastCaptureSave = DateTime.Now;

            try
            {
                Directory.CreateDirectory(CaptureFolder);
                string label = p != null && p.IsKnown ? FaceDataset.NormalizeLabel(p.Label) : "bilinmiyor";
                string file = Path.Combine(CaptureFolder, DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + "_" + label + ".png");
                ImageFile.WritePng(file, crop);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
