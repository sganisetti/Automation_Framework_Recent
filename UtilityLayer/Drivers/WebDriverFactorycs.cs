using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityLayer.Drivers
{
    public class WebDriverFactorycs
    {
        public static IWebBrowser GetBrowser(string browsername)
        {
            return browsername.ToLower() switch{

                "chrome" => new Chrome(),
            "firefox" => new Gecko(),
            "edge" => new Edge(),
            _ => throw new ArgumentException("Browser not supported")
            };
        }
    }
}
