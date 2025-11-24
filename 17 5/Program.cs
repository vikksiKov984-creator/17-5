using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var emp = new Employee
            {
                Name = "Вика",
                HireDate = new DateTime(2020, 3, 15),
                Status = EmploymentStatus.Active
            };
            Console.WriteLine(emp.GetYearsWorked()); 
            Console.WriteLine(emp);
            emp.HireDate = null;
            Console.WriteLine(emp.GetYearsWorked());
            Console.WriteLine(emp);
            Console.ReadLine();
        }
    }
}
    

