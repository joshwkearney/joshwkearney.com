using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace JoshuaKearney.Website.Models {

    public class Model<T> {
        public T Data { get; set; }

        public Model(T data) {
            this.Data = data;
        }
    }
}