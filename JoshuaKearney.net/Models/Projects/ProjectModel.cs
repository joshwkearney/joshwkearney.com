using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;

namespace JoshuaKearney.Website.Models.Projects {

    [JsonObject]
    public class ProjectModel {

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("category")]
        public string Category { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("link")]
        public string Link { get; set; }

        public static ProjectModel FromFile(string path) {
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<ProjectModel>(json);
        }
    }
}