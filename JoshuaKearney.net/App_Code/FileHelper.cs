using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace JoshuaKearney.Website {

    public static class FileHelper {

        public static IEnumerable<string> SortDataFiles(IEnumerable<string> files) {
            List<Tuple<string, int>> ret = new List<Tuple<string, int>>();

            foreach (string file in files) {
                try {
                    string[] split = Path.GetFileNameWithoutExtension(file).Split('-');

                    ret.Add(Tuple.Create(file, int.Parse(split.Last())));
                }
                catch {
                    ret.Add(Tuple.Create(file, -1));
                }
            }

            return ret.OrderBy(x => x.Item2).Select(x => x.Item1).Reverse();
        }
    }
}