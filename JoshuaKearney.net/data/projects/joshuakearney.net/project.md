# Joshua&#8203;Kearney.net #
Obviously, this is my website! I recently re-vamped it, but didn't have time to hand-code every style and script, so
this time I used many awesome frameworks that helped my site get off the ground quickly. I will also detail exactly
how the server side script works, and even how this content is being delivered to you.

---

## Frameworks Used ##
- [Skeleton](http://getskeleton.com) - A responsive, lightweight CSS framework
- [Colors](http://clrs.cc) - A simple, better color palatte used for different various things
- [Owl Carousel](http://www.owlcarousel.owlgraphic.com/) - An easy to use carousel control that I used for the projects page
- [Photoswipe](http://photoswipe.com/) - A nice, modern looking photo viewer that I used for the photos page
- [Collage Plus](https://ed-lea.github.io/jquery-collagePlus/) - A simple script that aligns images on a grid, which I also used on the photos page
- Whitespace Remover - A simple script to remove whitespace between tags, which is useful for normalizing C#-generated content that comes with Collage Plus
- [Jquery](https://jquery.com/) - Umm. Duh
- [Jquery Placeholder](https://github.com/mathiasbynens/jquery-placeholder) - Adds shadow text for non-HTML5 browsers, like on the contact page

---

## Responsive Design ##
One of the challanges of building a website is enabling it to be responsive, that is, sizing correctly for mobile. The issue really comes down to viewports
and font sizes, so on mobile normal fonts look super small. The solution is to build responsive css that scales sizes in chunks. Try it by un-maximizing
your browser window and resize it smaller and smaller. Watch my site scale and reformat properly to work on the smallest of screen sizes. I started with
a responsive framework, Skeleton, but there are also some other things to keep in mind, like measuring with em's or rem's instead of pixels.

---

## Server Side Scripting ##
This site runs on an IIS server, so all of the scripting is done with C# 6.0 and .NET 4.6. I have a hand-written post system that searches
a data folder for specific markdown files, like [this one](/data/posts/new-website-0.md). When a user requests the front
page, a user control takes over and searches for the first 15 posts (if there are even that many) and uses the number on the end of the file
name to sort most recent to least recent. It loads the info using JSON.NET where it is parsed out and written as html for the user. When you
click the title, a dedicated post file takes over, which lives at ~/posts/default.aspx?posts=some-5.json~. Then my fancy url rewriter kicks in and
the user actually sees ~/posts/some-5/~. Viola! Hand written post system! Disclaimer: I'm a complete beginner at this, and this is not a tutorial.

The project system is very similar, except the JSON files actually site in each project directory, and no url rewriting is necessary.

---