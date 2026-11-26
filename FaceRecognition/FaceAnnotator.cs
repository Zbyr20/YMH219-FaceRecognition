using System.Collections.Generic;
using System.Drawing;
using FaceRecognition.Vision;

namespace FaceRecognition
{
    /// <summary>
    /// Algılanan yüzleri Bitmap üzerine dikdörtgen ve etiketle çizer.
    /// OpenCV'nin PutText fonksiyonu Türkçe karakterleri desteklemediği için GDI+ kullanılır.
    /// </summary>
    public static class FaceAnnotator
    {
        public static void Draw(Bitmap bmp, IList<DetectedFace> faces)
        {
            using (Graphics g = Graphics.FromImage(bmp))
            using (var font = new Font("Segoe UI", 11f, FontStyle.Bold))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

                foreach (DetectedFace f in faces)
                {
                    Color color = f.Prediction == null ? Color.DeepSkyBlue
                                : f.Prediction.IsKnown ? Color.LimeGreen
                                : Color.OrangeRed;

                    var rect = new Rectangle(f.Bounds.X, f.Bounds.Y, f.Bounds.Width, f.Bounds.Height);
                    using (var pen = new Pen(color, 3))
                        g.DrawRectangle(pen, rect);

                    string text = f.Prediction == null ? "Yüz" : f.Prediction.DisplayText;
                    SizeF size = g.MeasureString(text, font);
                    float y = rect.Y - size.Height - 2;
                    if (y < 0) y = rect.Bottom + 2;

                    using (var back = new SolidBrush(Color.FromArgb(180, color)))
                        g.FillRectangle(back, rect.X, y, size.Width + 6, size.Height);
                    g.DrawString(text, font, Brushes.White, rect.X + 3, y);
                }
            }
        }
    }
}
