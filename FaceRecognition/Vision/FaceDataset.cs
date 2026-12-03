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
        /// <remarks>Kurallar <see cref="LabelRules"/> içinde ("..", "CON", sondaki nokta…).</remarks>
        public static string NormalizeLabel(string label)
        {
            return LabelRules.Normalize(label);
        }

        /// <summary>Bir yüz kesitini etiketin klasörüne kaydeder ve dosya yolunu döner.</summary>
        public string AddSample(string label, Mat face)
        {
            string folder = LabelRules.ResolveLabelFolder(RootFolder, label);
            if (folder == null) throw new ArgumentException("Etiket (kişi adı) boş ya da geçersiz.");
            if (face == null || face.Empty()) throw new ArgumentException("Kaydedilecek yüz görüntüsü boş.");

            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".png");
            ImageFile.WritePng(path, face);   // Unicode yol güvenli (Cv2.ImWrite değil)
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
                    Mat img = ImageFile.Read(file, ImreadModes.Grayscale);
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
        /// <remarks>
        /// Yalnızca dataset'in doğrudan alt klasörü silinir; ".." gibi bir değer üst klasörü
        /// (model dosyaları, captures/) asla silemez.
        /// </remarks>
        public void DeleteLabel(string label)
        {
            string folder = LabelRules.ResolveLabelFolder(RootFolder, label);
            if (folder == null) return;
            if (Directory.Exists(folder)) Directory.Delete(folder, true);
        }
    }
}
