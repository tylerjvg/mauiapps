using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TabbedPageEx
{
    internal class TabbedPage1 : TabbedPage
    {
        public TabbedPage1()
        {
            this.Children.Add(new FirstPage() { Title = "P1" });
            this.Children.Add(new SecondPage() { Title = "P2" });
        }
    }
}
