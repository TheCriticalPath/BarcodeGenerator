using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using ZXing;
using ZXing.Common;

namespace BarcodeGenerator.Services
{
    public class BarcodeService
    {
        public byte[] GenerateBarcode(string data, string description, int width = 260, int height = 50)
        {
            var barcodewriter = new BarcodeWriterPixelData
            {
                Format = BarcodeFormat.CODE_128,
                Options = new EncodingOptions
                {
                    Width = width,
                    Height = height,
                    Margin = 1
                }
            };

            PrivateFontCollection pfc = new PrivateFontCollection();
            pfc.AddFontFile(@"C:\temp\Arial.ttf");
            FontFamily arialFontFamily = pfc.Families[0];

            var pixelData = barcodewriter.Write(data);

            using (var bitmap = new Bitmap(pixelData.Width, pixelData.Height + 90, PixelFormat.Format32bppRgb))
            {

                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.White);
                }

                var bitmapData = bitmap.LockBits(new Rectangle(0, 0, pixelData.Width, pixelData.Height), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
                try
                {
                    System.Runtime.InteropServices.Marshal.Copy(pixelData.Pixels, 0, bitmapData.Scan0, pixelData.Pixels.Length);
                }
                finally
                {
                    bitmap.UnlockBits(bitmapData);
                }

                using (var graphics = Graphics.FromImage(bitmap))
                {
                    using (Font font1 = new Font(arialFontFamily, 16))
                    {

                        var textSize = graphics.MeasureString(data, font1);
                        graphics.DrawString(data, font1, Brushes.Black, (bitmap.Width - textSize.Width) / 2, pixelData.Height + 2);
                    }
                    if (!string.IsNullOrEmpty(description))
                    {
                        using (Font font2 = new Font(arialFontFamily, 12, FontStyle.Italic))
                        {

                            var textSize2 = graphics.MeasureString(description, font2);
                            var newDescription = description;
                            while (textSize2.Width > bitmap.Width)
                            {
                                newDescription = description.Substring(0, newDescription.Length - 3);
                                textSize2 = graphics.MeasureString(newDescription + "...", font2);
                            }
                            if (newDescription != description)
                            {
                                description = newDescription + "...";
                            }
                            graphics.DrawString(description, font2, Brushes.Black, (bitmap.Width - textSize2.Width) / 2, pixelData.Height + 22);
                        }
                    }

                }


                using (var stream = new MemoryStream())
                {
                    Crop(bitmap,false,true).Save(stream, ImageFormat.Png);
                    return stream.ToArray();
                }
            }
        }

        public static Bitmap Crop(Bitmap bmp, bool cropX = true, bool cropY = true)
        {
            int w = bmp.Width;
            int h = bmp.Height;

            Func<int, bool> allWhiteRow = row =>
            {
                for (int i = 0; i < w; ++i)
                    if (bmp.GetPixel(i, row).R != 255)
                        return false;
                return true;
            };

            Func<int, bool> allWhiteColumn = col =>
            {
                for (int i = 0; i < h; ++i)
                    if (bmp.GetPixel(col, i).R != 255)
                        return false;
                return true;
            };

            int topmost = 0;
            for (int row = 0; row < h; ++row)
            {
                if (allWhiteRow(row))
                    topmost = row;
                else break;
            }

            int bottommost = 0;
            for (int row = h - 1; row >= 0; --row)
            {
                if (allWhiteRow(row))
                    bottommost = row;
                else break;
            }

            int leftmost = 0, rightmost = 0;
            for (int col = 0; col < w; ++col)
            {
                if (allWhiteColumn(col))
                    leftmost = col;
                else
                    break;
            }

            for (int col = w - 1; col >= 0; --col)
            {
                if (allWhiteColumn(col))
                    rightmost = col;
                else
                    break;
            }

            if (rightmost == 0) rightmost = w; // As reached left
            if (bottommost == 0) bottommost = h; // As reached top.

            int croppedWidth = rightmost - leftmost;   
            int croppedHeight = bottommost - topmost;

            if (croppedWidth == 0 || cropX == false) // No border on left or right
            {
                leftmost = 0;
                croppedWidth = w;
            }

            if (croppedHeight == 0 || cropY == false) // No border on top or bottom
            {
                topmost = 0;
                croppedHeight = h;
            }

            try
            {
                var target = new Bitmap(croppedWidth, croppedHeight);
                using (Graphics g = Graphics.FromImage(target))
                {
                    g.DrawImage(bmp,
                      new RectangleF(0, 0, croppedWidth, croppedHeight),
                      new RectangleF(leftmost, topmost, croppedWidth, croppedHeight),
                      GraphicsUnit.Pixel);
                }
                return target;
            }
            catch (Exception ex)
            {
                throw new Exception(
                  string.Format("Values are topmost={0} btm={1} left={2} right={3} croppedWidth={4} croppedHeight={5}", topmost, bottommost, leftmost, rightmost, croppedWidth, croppedHeight),
                  ex);
            }
        }


        public byte[] GenerateBarcode(string data, int width = 300, int height = 100)
        {
            return GenerateBarcode(data, string.Empty, width, height);
        }
    }
}
