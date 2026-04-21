using OpenQA.Selenium;
using OpenQA.Selenium.Edge;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityLayer.Drivers
{
    public class Edge : IWebBrowser
    {
        public IWebDriver createDriver()
        {
            return new EdgeDriver();
        }
    }
}
