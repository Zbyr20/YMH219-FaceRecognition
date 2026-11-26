using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>Görüntü ön işleme yardımcıları.</summary>
    public static class ImageUtils
    {
        /// <summary>Tanıma için kullanılan sabit yüz boyutu.</summary>
        public const int FaceSize = 200;

        /// <summary>BGR renkli görüntüyü gri tonlamaya çevirir ve kontrastı dengeler.</summary>
        public static Mat ToGray(Mat bgr)
        {
            var gray = new Mat();
            if (bgr.Channels() == 1) bgr.CopyTo(gray);
            else Cv2.CvtColor(bgr, gray, ColorConversionCodes.BGR2GRAY);
            Cv2.EqualizeHist(gray, gray);
            return gray;
        }

        /// <summary>
        /// Gri görüntüden yüz bölgesini kesip 200x200'e ölçekler.
        /// Eğitim ve tahminde aynı ön işlemin yapılması doğruluk için önemlidir.
        /// </summary>
        public static Mat CropFace(Mat gray, Rect face)
        {
            Rect safe = face.Intersect(new Rect(0, 0, gray.Width, gray.Height));
            using (var roi = new Mat(gray, safe))
            {
                var resized = new Mat();
                Cv2.Resize(roi, resized, new Size(FaceSize, FaceSize));
                return resized;
            }
        }
    }
}
