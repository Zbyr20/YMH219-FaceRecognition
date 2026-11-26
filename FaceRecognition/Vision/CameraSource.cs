using System;
using System.Threading;
using System.Threading.Tasks;
using OpenCvSharp;

namespace FaceRecognition.Vision
{
    /// <summary>
    /// Kameradan arka plan görevinde sürekli kare okur ve her kareyi FrameCaptured olayıyla verir.
    /// Olay arka plan iş parçacığında tetiklenir; alıcı Mat'i kullandıktan sonra Dispose etmelidir.
    /// </summary>
    public class CameraSource : IDisposable
    {
        private VideoCapture _capture;
        private CancellationTokenSource _cts;
        private Task _loop;

        public bool IsRunning { get; private set; }

        public event EventHandler<Mat> FrameCaptured;
        /// <summary>Kamera beklenmedik şekilde durduğunda (ör. kablo çekildi).</summary>
        public event EventHandler<string> Stopped;

        /// <summary>Kamerayı açar. Açılamazsa InvalidOperationException fırlatır.</summary>
        public void Start(int cameraIndex)
        {
            if (IsRunning) return;

            // Windows'ta DirectShow arka ucu genellikle daha hızlı açılır.
            _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.DSHOW);
            if (!_capture.IsOpened())
            {
                _capture.Dispose();
                _capture = new VideoCapture(cameraIndex);   // varsayılan arka uçla bir kez daha dene
            }
            if (!_capture.IsOpened())
            {
                _capture.Dispose();
                _capture = null;
                throw new InvalidOperationException(
                    "Kamera açılamadı (indeks " + cameraIndex + ").\n" +
                    "Kameranın bağlı olduğundan, başka bir uygulamanın kullanmadığından ve " +
                    "Windows gizlilik ayarlarında masaüstü uygulamalarına izin verildiğinden emin olun.");
            }

            _capture.Set(VideoCaptureProperties.FrameWidth, 640);
            _capture.Set(VideoCaptureProperties.FrameHeight, 480);

            _cts = new CancellationTokenSource();
            IsRunning = true;
            CancellationToken token = _cts.Token;
            _loop = Task.Run(() => ReadLoop(token));
        }

        private void ReadLoop(CancellationToken token)
        {
            int emptyFrames = 0;
            while (!token.IsCancellationRequested)
            {
                var frame = new Mat();
                if (!_capture.Read(frame) || frame.Empty())
                {
                    frame.Dispose();
                    if (++emptyFrames > 50)    // ~2-3 sn boyunca görüntü gelmediyse
                    {
                        IsRunning = false;
                        EventHandler<string> s = Stopped;
                        if (s != null) s(this, "Kameradan görüntü alınamıyor.");
                        return;
                    }
                    Thread.Sleep(50);
                    continue;
                }

                emptyFrames = 0;
                EventHandler<Mat> h = FrameCaptured;
                if (h != null) h(this, frame);
                else frame.Dispose();
            }
        }

        public void Stop()
        {
            if (_cts == null) return;
            _cts.Cancel();
            try
            {
                if (_loop != null) _loop.Wait(2000);
            }
            catch (AggregateException) { }

            if (_capture != null)
            {
                _capture.Release();
                _capture.Dispose();
                _capture = null;
            }
            _cts.Dispose();
            _cts = null;
            IsRunning = false;
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
