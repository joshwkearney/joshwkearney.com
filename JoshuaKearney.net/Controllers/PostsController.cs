using CommonMark;
using JoshuaKearney.Website.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;

namespace JoshuaKearney.Website.Controllers {

    public class PostsController : Controller {

        public string GetPost(string name) {
            return CommonMarkConverter.Convert(
                System.IO.File.ReadAllText(
                    HostingEnvironment.MapPath(Path.Combine("/data/posts/", name + ".md"))
                )
            );
        }

        public string GetPosts(int count) {
            IEnumerable<string> files = Directory.EnumerateFiles(HostingEnvironment.MapPath("/data/posts/"));
            files = FileHelper.SortDataFiles(files);

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < Math.Min(count, files.Count()); i++) {
                sb.Append(this.GetPost(Path.GetFileNameWithoutExtension(files.ElementAt(i))));
            }

            return sb.ToString();
        }

        public ViewResult Index(string name) {
            return this.View(new Model<string>(this.GetPost(name)));
        }
    }
}