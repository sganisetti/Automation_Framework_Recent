using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UtilityLayer.Drivers
{
    public interface IWebBrowser
    {
        IWebDriver createDriver();
    }
}
