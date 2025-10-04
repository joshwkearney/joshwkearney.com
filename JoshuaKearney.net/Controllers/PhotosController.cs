using JoshuaKearney.FileSystem;
using JoshuaKearney.Website.Models.Photos;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.ModelBinding;
using System.Web.Mvc;

namespace JoshuaKearney.Website.Controllers {

    public class PhotosController : Controller {

        public ActionResult Index() {
            return this.View(this.GetCollage("/data/photos/favorites/"));
        }

        private CollageModel GetCollage(string relativePath) {
            CollageModel collage = new CollageModel();

            string path = HostingEnvironment.MapPath(relativePath);

            var images = Directory.EnumerateFiles(path)
                .Select(x => x.ToLower())
                .Where(file => file.EndsWith("png") || file.EndsWith("jpg") || file.EndsWith("bmp") || file.EndsWith("jpeg"))
                .Select(x => new StoragePath(x));

            foreach (StoragePath image in images) {
                try {
                    PhotoModel photo = new PhotoModel() {
                        Thumbnail = new PhotoModel()
                    };

                    StoragePath thumb = image.ParentDirectory + "thumbnails" + image.Name;
                    if (!System.IO.File.Exists(thumb.ToString())) {
                        ImageHelper.GenerateThumbnail(image);
                    }

                    Size fileDems = ImageHelper.GetDimensions(image);
                    Size thumbDems = ImageHelper.GetDimensions(thumb);

                    photo.Width = fileDems.Width;
                    photo.Height = fileDems.Height;
                    photo.Source = relativePath + image.ScopeToName();

                    photo.Thumbnail.Width = thumbDems.Width;
                    photo.Thumbnail.Height = thumbDems.Height;
                    photo.Thumbnail.Source = relativePath + "thumbnails" + image.ScopeToName();

                    collage.Photos.Add(photo);
                }
                catch (NullReferenceException) { }
            }

            return collage;
        }
    }
}