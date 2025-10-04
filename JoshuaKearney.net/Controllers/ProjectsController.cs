using JoshuaKearney.FileSystem;
using JoshuaKearney.Website.Models;
using JoshuaKearney.Website.Models.Projects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Mvc;

namespace JoshuaKearney.Website.Controllers {

    public class ProjectsController : Controller {

        public ActionResult Index() {
            IEnumerable<string> folders = Directory.EnumerateDirectories(HostingEnvironment.MapPath("/data/projects/"));
            Models.Projects.IndexModel index = new IndexModel();

            foreach (string folder in folders) {
                string path = Path.Combine(folder, "project.json");

                if (System.IO.File.Exists(path)) {
                    var project = ProjectModel.FromFile(path);
                    index.Projects.Add(project);
                }
            }

            return this.View(index);
        }

        public ActionResult ProjectPage(string name) {
            var path = "/data/projects/" + name + "/project.md";
            return this.View("markdown", new Model<string>(path));
        }
    }
}