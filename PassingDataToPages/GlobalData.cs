using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PassingDataToPages
{
    internal static class GlobalData
    {
        //public static List<Employee> employeeList = new List<Employee>();
       public static ObservableCollection<Employee> employeeList = new ObservableCollection<Employee>();
    }
}
