using CommonMark;
using JoshuaKearney.FileSystem;
using JoshuaKearney.Website.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;

namespace JoshuaKearney.Website.Controllers {

    public class MarkdownController : Controller {

        public string Render(string md) {
            var settings = CommonMarkSettings.Default;

            return CommonMarkConverter.Convert(md, settings);
        }

        [ActionName("render-file")]
        public string RenderFile(string file) {
            try {
                return this.Render(System.IO.File.ReadAllText(HostingEnvironment.MapPath(file)));
            }
            catch {
                return string.Empty;
            }
        }
    }
}