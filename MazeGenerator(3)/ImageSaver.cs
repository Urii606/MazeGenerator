using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MazeGenerator_3_
{
    internal class ImageSaver
    {
        public static void SaveCanvasToPng(Canvas canvas, string filename)
        {
            // визначає реальний розмір Canvas
            int width = (int)Math.Ceiling(canvas.ActualWidth > 0 ? canvas.ActualWidth : canvas.Width);
            int height = (int)Math.Ceiling(canvas.ActualHeight > 0 ? canvas.ActualHeight : canvas.Height);

            // створює буфер для знімка
            RenderTargetBitmap rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);

            // отримує розмір Canvas перед створеням знімку
            canvas.Measure(new Size(width, height));
            canvas.Arrange(new Rect(new Size(width, height)));
            canvas.UpdateLayout();

            rtb.Render(canvas);   // створює знімок Canvas у bitmap

            // готує PNG
            PngBitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(rtb));

            // запис у файл
            using FileStream fs = new FileStream(filename, FileMode.Create, FileAccess.Write);
            encoder.Save(fs);
        }
    }
}

