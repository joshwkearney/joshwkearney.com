using JoshuaKearney.FileSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JoshuaKearney.Website.Models.Photos {

    public class CollageModel {
        public IList<PhotoModel> Photos { get; set; }

        public CollageModel(IList<PhotoModel> photos) {
            this.Photos = photos;
        }

        public CollageModel() : this(new List<PhotoModel>()) {
        }
    }
}