using JoshuaKearney.FileSystem;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace JoshuaKearney.Website {

    public static class ImageHelper {
        public const int THUMBNAIL_MAX_SIZE = 800;

        public static Size GetDimensions(StoragePath path) {
            using (FileStream fs = new FileStream(path.ToString(), FileMode.Open, FileAccess.Read)) {
                Image im = Image.FromStream(fs, false, false);
                return new Size(im.Width, im.Height);
            }
        }

        private static Size GetThumbnailSize(Image original) {
            // Maximum size of any dimension
            const int maxPixels = THUMBNAIL_MAX_SIZE;

            // Width and height
            int originalWidth = original.Width;
            int originalHeight = original.Height;

            // Compute best factor to scale entire image based on larger dimension
            double factor;
            if (originalWidth > originalHeight) {
                factor = (double)maxPixels / originalWidth;
            }
            else {
                factor = (double)maxPixels / originalHeight;
            }

            // Return thumbnail size
            return new Size((int)(originalWidth * factor), (int)(originalHeight * factor));
        }

        public static void GenerateThumbnail(StoragePath img) {
            // Load image
            using (Image image = Image.FromFile(img.ToString())) {
                // Compute thumbnail size
                Size thumbnailSize = GetThumbnailSize(image);

                // Get thumbnail
                using (Image thumbnail = new Bitmap(thumbnailSize.Width, thumbnailSize.Height)) {
                    using (Graphics gr = Graphics.FromImage(thumbnail)) {
                        gr.SmoothingMode = SmoothingMode.HighQuality;
                        gr.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        gr.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        gr.DrawImage(image, new Rectangle(0, 0, thumbnailSize.Width, thumbnailSize.Height));
                    }

                    string thumbDir = img.ParentDirectory.Combine("thumbnails").ToString();
                    if (!Directory.Exists(thumbDir)) {
                        Directory.CreateDirectory(thumbDir);
                    }

                    // Save thumbnail
                    thumbnail.Save((img.ParentDirectory + "thumbnails" + img.Name).ToString());
                }
            }
        }
    }
}