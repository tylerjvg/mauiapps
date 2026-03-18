using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PassingDataToPages
{
    internal static class BuildEmployeeList
    {
        public static void MakeEmployeeList()
        {
            GlobalData.employeeList.Add(new Employee()
            {
                EmpId = 1234,
                FName = "John",
                LName = "Doe"

            });
            GlobalData.employeeList.Add(new Employee()
            {
                EmpId = 3456,
                FName = "Mary",
                LName = "Jones"
            });
        }
        public static void addEmployeeToList(int empId, string fName, string lName)
        {
            GlobalData.employeeList.Add(new Employee()
            {
                EmpId = empId,
                FName = fName,
                LName = lName

            });
        }
    }
}
