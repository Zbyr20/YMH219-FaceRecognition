using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using OpenCvSharp;
using OpenCvSharp.Face;

namespace FaceRecognition.Vision
{
    /// <summary>Bir yüz için tahmin sonucu.</summary>
    public class PredictionResult
    {
        public string Label { get; private set; }
        /// <summary>LBPH uzaklığı: küçük değer = daha benzer.</summary>
        public double Distance { get; private set; }
        public bool IsKnown { get; private set; }

        public PredictionResult(string label, double distance, bool isKnown)
        {
            Label = label;
            Distance = distance;
            IsKnown = isKnown;
        }

        /// <summary>Uzaklığı kabaca 0-100 arası bir güven yüzdesine çevirir (yalnızca gösterim için).</summary>
        public int ConfidencePercent
        {
            get { return (int)Math.Max(0, Math.Min(100, 100 - Distance)); }
        }

        public string DisplayText
        {
            get
            {
                return IsKnown
                    ? string.Format("{0}  (%{1}, d={2:0.0})", Label, ConfidencePercent, Distance)
                    : string.Format("Bilinmiyor  (d={0:0.0})", Distance);
            }
        }
    }

    /// <summary>
    /// LBPH (Local Binary Patterns Histograms) yüz tanıyıcı.
    /// Küçük veri kümelerinde ve farklı ışık koşullarında iyi çalıştığı için ders projesine uygundur.
    /// </summary>
    public class FaceRecognizerService : IDisposable
    {
        private const string ModelFile = "lbph_model.yml";
        private const string LabelsFile = "labels.txt";

        private LBPHFaceRecognizer _recognizer;
        private Dictionary<int, string> _labelNames = new Dictionary<int, string>();
        private readonly object _sync = new object();

        /// <summary>Bu uzaklığın üstündeki tahminler "Bilinmiyor" sayılır.</summary>
        public double UnknownThreshold { get; set; }

        public bool IsTrained
        {
            get { lock (_sync) return _recognizer != null; }
        }

        public int LabelCount
        {
            get { lock (_sync) return _labelNames.Count; }
        }

        public FaceRecognizerService()
        {
            UnknownThreshold = 70;
        }

        /// <summary>Veri kümesindeki tüm örneklerle modeli sıfırdan eğitir.</summary>
        public void Train(FaceDataset dataset)
        {
            List<Mat> images;
            List<int> labels;
            Dictionary<int, string> names;
            dataset.LoadAll(out images, out labels, out names);

            try
            {
                if (names.Count < 2)
                    throw new InvalidOperationException(
                        "Eğitim için en az 2 farklı etiket (kişi/sınıf) gerekir. Şu an: " + names.Count);
                if (images.Count < 4)
                    throw new InvalidOperationException("Eğitim için yeterli örnek yok (en az 4 görüntü önerilir).");

                LBPHFaceRecognizer model = LBPHFaceRecognizer.Create(1, 8, 8, 8, double.MaxValue);
                model.Train(images, labels);

                lock (_sync)
                {
                    if (_recognizer != null) _recognizer.Dispose();
                    _recognizer = model;
                    _labelNames = names;
                }
                Save(dataset.RootFolder);
            }
            finally
            {
                foreach (Mat m in images) m.Dispose();
            }
        }

        /// <summary>200x200 gri yüz görüntüsü için tahmin yapar. Model yoksa null döner.</summary>
        public PredictionResult Predict(Mat face)
        {
            lock (_sync)
            {
                if (_recognizer == null || face == null || face.Empty()) return null;

                int label;
                double distance;
                _recognizer.Predict(face, out label, out distance);

                string name;
                bool hasName = _labelNames.TryGetValue(label, out name);
                bool known = hasName && distance <= UnknownThreshold;
                return new PredictionResult(hasName ? name : "?", distance, known);
            }
        }

        private void Save(string folder)
        {
            lock (_sync)
            {
                _recognizer.Write(Path.Combine(folder, ModelFile));
                File.WriteAllLines(Path.Combine(folder, LabelsFile),
                    _labelNames.Select(kv => kv.Key + ";" + kv.Value), Encoding.UTF8);
            }
        }

        /// <summary>Daha önce kaydedilmiş modeli yükler. Model yoksa false döner.</summary>
        public bool TryLoad(string folder)
        {
            string modelPath = Path.Combine(folder, ModelFile);
            string labelsPath = Path.Combine(folder, LabelsFile);
            if (!File.Exists(modelPath) || !File.Exists(labelsPath)) return false;

            var names = new Dictionary<int, string>();
            foreach (string line in File.ReadAllLines(labelsPath, Encoding.UTF8))
            {
                string[] parts = line.Split(new[] { ';' }, 2);
                int id;
                if (parts.Length == 2 && int.TryParse(parts[0], out id)) names[id] = parts[1];
            }

            LBPHFaceRecognizer model = LBPHFaceRecognizer.Create();
            model.Read(modelPath);

            lock (_sync)
            {
                if (_recognizer != null) _recognizer.Dispose();
                _recognizer = model;
                _labelNames = names;
            }
            return true;
        }

        public void Dispose()
        {
            lock (_sync)
            {
                if (_recognizer != null) _recognizer.Dispose();
                _recognizer = null;
            }
        }
    }
}
