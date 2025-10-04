using JoshuaKearney.FileSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JoshuaKearney.Website.Models.Photos {

    public class PhotoModel {
        public StoragePath Source { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
        public PhotoModel Thumbnail { get; set; }

        public PhotoModel(StoragePath src, int width, int height, PhotoModel thumb = null) {
            this.Source = src;
            this.Width = width;
            this.Height = height;
            this.Thumbnail = thumb;
        }

        public PhotoModel() {
        }
    }
}