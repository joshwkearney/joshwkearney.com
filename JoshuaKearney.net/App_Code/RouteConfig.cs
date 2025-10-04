using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace JoshuaKearney.Website {

    public class RouteConfig {

        public static void RegisterRoutes(RouteCollection routes) {
            RouteProjects(routes);
            RoutePosts(routes);

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new {
                    controller = "Home",
                    action = "Index",
                    id = UrlParameter.Optional
                }
            );
        }

        private static void RouteProjects(RouteCollection routes) {
            // Index page
            routes.MapRoute(
                name: "Projects",
                url: "projects/",
                defaults: new {
                    controller = "Projects",
                    action = "Index"
                }
            );

            // User facing projects
            routes.MapRoute(
                name: "Project",
                url: "projects/{name}",
                defaults: new {
                    controller = "Projects",
                    action = "ProjectPage"
                }
            );
        }

        public static void RoutePosts(RouteCollection routes) {
            // Get multiple posts
            routes.MapRoute(
                name: "GetPosts",
                url: "posts/getposts/{count}",
                defaults: new {
                    controller = "Posts",
                    action = "GetPosts"
                }
            );

            // Get 1 post
            routes.MapRoute(
                name: "GetPost",
                url: "posts/getpost/{name}",
                defaults: new {
                    controller = "Posts",
                    action = "GetPost"
                }
            );

            // User facing posts
            routes.MapRoute(
                name: "Posts",
                url: "posts/{name}",
                defaults: new {
                    controller = "Posts",
                    action = "Index"
                }
            );
        }
    }
}