using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ChistayaPlaneta.Helpers
{
    internal class ImageHelper
    {
        public static Image LoadImage(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return null;

            try
            {
                return Image.FromFile(filePath);
            }
            catch
            {
                return null;
            }
        }

        public static string SaveImage(Image image, string directory, string fileName)
        {
            if (image == null) return null;

            try
            {
                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                var fullPath = Path.Combine(directory, fileName);
                image.Save(fullPath);
                return fullPath;
            }
            catch
            {
                return null;
            }
        }

        public static string SelectImageFile()
        {
            using (var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Выберите изображение";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    return openFileDialog.FileName;
                }
            }
            return null;
        }

        public static Image ResizeImage(Image image, int width, int height)
        {
            if (image == null) return null;

            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.DrawImage(image, destRect);
            }

            return destImage;
        }
    }
}
