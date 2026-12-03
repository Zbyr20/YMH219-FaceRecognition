using System;
using System.IO;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Türkçe/Unicode karakterli yollarda güvenli görüntü okuma-yazma.
    ///
    /// Cv2.ImRead / Cv2.ImWrite dosyayı OpenCV'nin C++ tarafında açar. Windows'ta OpenCV yolu
    /// sistemin ANSI kod sayfasında yorumlar (opencv/opencv #4242): Windows'un sistem dili Türkçe
    /// değilse "Şeyma", "Ağabey", "Işık" gibi etiket klasörlerine kayıt yapılamaz, böyle bir
    /// klasördeki resim "okunamadı" görünür. .NET'in File sınıfı ise Unicode yolları doğrudan destekler.
    /// Bu yüzden dosyayı .NET ile açıp baytları OpenCV'ye bellekte veriyoruz (ImDecode / ImEncode).
    /// </summary>
    public static class ImageFile
    {
        /// <summary>Görüntüyü okur. Dosya yoksa, okunamıyorsa ya da bozuksa BOŞ Mat döner (Cv2.ImRead gibi).</summary>
        public static Mat Read(string path, ImreadModes mode)
        {
            byte[] bytes;
            try
            {
                bytes = File.ReadAllBytes(path);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                       ex is ArgumentException || ex is NotSupportedException)
            {
                return new Mat();
            }

            if (bytes.Length == 0) return new Mat();
            try
            {
                return Cv2.ImDecode(bytes, mode);
            }
            catch (OpenCVException)
            {
                return new Mat();   // bozuk / desteklenmeyen biçim
            }
        }

        /// <summary>Görüntüyü PNG olarak yazar. Başarısız olursa IOException fırlatır.</summary>
        public static void WritePng(string path, Mat image)
        {
            byte[] bytes;
            if (!Cv2.ImEncode(".png", image, out bytes) || bytes == null || bytes.Length == 0)
                throw new IOException("Görüntü PNG olarak kodlanamadı: " + path);
            File.WriteAllBytes(path, bytes);
        }
    }
}
