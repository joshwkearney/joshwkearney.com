using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;

namespace JoshuaKearney.Website.Models.Projects {

    public class IndexModel {
        public IList<ProjectModel> Projects { get; set; } = new List<ProjectModel>();

        //[BindNever]
        //public IEnumerable<string> UniqueCategories {
        //    get {
        //        return this.Projects.Select(x => x.Category).Distinct();
        //    }
        //}

        //public IEnumerable<ProjectModel> ProjectsWithCategory(string category) {
        //    return Projects.Where(x => x.Category == category);
        //}
    }
}