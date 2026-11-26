using System;
using System.IO;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Haar Cascade ile görüntüdeki yüz bölgelerini bulur.
    /// Model dosyası (haarcascade_frontalface_default.xml) yoksa anlaşılır bir hata verir.
    /// </summary>
    public class FaceDetector : IDisposable
    {
        private readonly CascadeClassifier _cascade;

        public double ScaleFactor { get; set; }
        public int MinNeighbors { get; set; }
        public int MinFaceSize { get; set; }

        public FaceDetector(string cascadePath)
        {
            if (!File.Exists(cascadePath))
                throw new FileNotFoundException(
                    "Yüz algılama model dosyası bulunamadı:\n" + cascadePath +
                    "\n\nProjede Data\\haarcascade_frontalface_default.xml dosyasının bulunduğundan " +
                    "ve 'Copy to Output Directory' ayarının açık olduğundan emin olun.", cascadePath);

            _cascade = new CascadeClassifier(cascadePath);
            if (_cascade.Empty())
            {
                _cascade.Dispose();
                throw new InvalidDataException("Model dosyası okunamadı veya bozuk: " + cascadePath);
            }

            ScaleFactor = 1.1;
            MinNeighbors = 5;
            MinFaceSize = 60;
        }

        /// <summary>Gri tonlamalı görüntüde yüzleri bulur.</summary>
        public Rect[] Detect(Mat gray)
        {
            if (gray == null || gray.Empty()) return new Rect[0];

            return _cascade.DetectMultiScale(
                gray,
                ScaleFactor,
                MinNeighbors,
                HaarDetectionTypes.ScaleImage,
                new Size(MinFaceSize, MinFaceSize));
        }

        public void Dispose()
        {
            _cascade.Dispose();
        }
    }
}
