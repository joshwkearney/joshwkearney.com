## [Custom Bitly Links](/posts/bitly-3) ##

So yesterday I stumbled upon 2 services that, when combined, let me make custom branded josh links. For example, this link should redirect to this page on my website.

> [http://joshwk.ddns.net/1Ujz5Ii](http://joshwk.ddns.net/1Ujz5Ii)

How'd I do it? Well first you need to sign up for a [no-ip account](https://www.noip.com/) and reserve a free domain name at `*.ddns.net`. In order for the shortening part to work, the full domain name must be no longer than 15 characters. `.ddns.net` is already 9 characters, so the part you reserve must be no longer than 6. When you are reserving the domain on no-ip, create a cname record that points to `cname.bity.com`. Next you need a bitly account. So go sign up for bitly, and once you're in, go to Settings -> Advanced -> Domains, and enter your ddns domain for it to validate. And viola! It's all free!

---