using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Yerel örnek kümesi. Her etiket (kişi) için ayrı bir klasör tutulur:
    ///   dataset/
    ///     Ahmet/  20261126-153001-123.png ...
    ///     Zeynep/ ...
    /// Görüntüler 200x200 gri tonlamalı yüz kesitleridir.
    /// </summary>
    public class FaceDataset
    {
        public string RootFolder { get; private set; }

        public FaceDataset(string rootFolder)
        {
            RootFolder = rootFolder;
            Directory.CreateDirectory(rootFolder);
        }

        /// <summary>Etiket adını klasör adı olarak kullanılabilir hale getirir.</summary>
        public static string NormalizeLabel(string label)
        {
            if (string.IsNullOrWhiteSpace(label)) return null;
            string name = label.Trim();
            foreach (char c in Path.GetInvalidFileNameChars()) name = name.Replace(c, '_');
            return name.Length == 0 ? null : name;
        }

        /// <summary>Bir yüz kesitini etiketin klasörüne kaydeder ve dosya yolunu döner.</summary>
        public string AddSample(string label, Mat face)
        {
            string name = NormalizeLabel(label);
            if (name == null) throw new ArgumentException("Etiket (kişi adı) boş olamaz.");
            if (face == null || face.Empty()) throw new ArgumentException("Kaydedilecek yüz görüntüsü boş.");

            string folder = Path.Combine(RootFolder, name);
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".png");
            if (!Cv2.ImWrite(path, face))
                throw new IOException("Görüntü kaydedilemedi: " + path);
            return path;
        }

        /// <summary>Etiket adı ve örnek sayısı listesi.</summary>
        public List<KeyValuePair<string, int>> GetLabelCounts()
        {
            return Directory.GetDirectories(RootFolder)
                .Select(d => new KeyValuePair<string, int>(Path.GetFileName(d), Directory.GetFiles(d, "*.png").Length))
                .Where(kv => kv.Value > 0)
                .OrderBy(kv => kv.Key)
                .ToList();
        }

        public int TotalSamples
        {
            get { return GetLabelCounts().Sum(kv => kv.Value); }
        }

        /// <summary>
        /// Tüm örnekleri eğitim için yükler. images[i] görüntüsünün etiketi labels[i]'dir;
        /// labelNames sözlüğü sayısal etiketi kişi adına çevirir.
        /// </summary>
        public void LoadAll(out List<Mat> images, out List<int> labels, out Dictionary<int, string> labelNames)
        {
            images = new List<Mat>();
            labels = new List<int>();
            labelNames = new Dictionary<int, string>();

            int id = 0;
            foreach (KeyValuePair<string, int> kv in GetLabelCounts())
            {
                labelNames[id] = kv.Key;
                foreach (string file in Directory.GetFiles(Path.Combine(RootFolder, kv.Key), "*.png"))
                {
                    Mat img = Cv2.ImRead(file, ImreadModes.Grayscale);
                    if (img.Empty()) { img.Dispose(); continue; }   // bozuk dosyayı atla

                    if (img.Width != ImageUtils.FaceSize || img.Height != ImageUtils.FaceSize)
                        Cv2.Resize(img, img, new Size(ImageUtils.FaceSize, ImageUtils.FaceSize));

                    images.Add(img);
                    labels.Add(id);
                }
                id++;
            }
        }

        /// <summary>Bir etiketin tüm örneklerini siler.</summary>
        public void DeleteLabel(string label)
        {
            string folder = Path.Combine(RootFolder, label);
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
