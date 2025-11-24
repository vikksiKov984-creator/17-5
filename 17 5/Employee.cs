using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _17_5
{
    internal class Employee
    {
        public string Name { get; set; }
        public DateTime? HireDate { get; set; }
        public EmploymentStatus Status { get; set; }

        public int GetYearsWorked()
        {
            if (HireDate == null)
                return -1;
            DateTime hire = HireDate.Value;
            int years = DateTime.Now.Year - hire.Year;
            if (DateTime.Now.Month < hire.Month ||
                (DateTime.Now.Month == hire.Month && DateTime.Now.Day < hire.Day))
            {
                years--;
            }

            return years;
        }
    }
}  