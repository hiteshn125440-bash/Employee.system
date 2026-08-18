// Experiment 2
// AIM: Design Employee Payroll System using Inheritance, Interface & Polymorphism

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace employee_payroll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select Employee Type");
            Console.WriteLine("1. FULL TIME");
            Console.WriteLine("2. PART TIME");

            Console.WriteLine("Enter your choice");
            int ch = Convert.ToInt32(Console.ReadLine());

            employee e = null;
            Ipayroll p = null;

            if (ch == 1)
            {
                e = new fulltimeemp();
                p = (Ipayroll)e;
            }
            else if (ch == 2)
            {
                e = new partimeemp();
                p = (Ipayroll)e;
            }
            else
            {
                Console.WriteLine("Invalid Choice!");
                return;
            }

            e.accdet();
            e.display();
            p.calsal();
        }
    }

    interface Ipayroll
    {
        void calsal();
    }

    class employee
    {
        public int empid;
        public string name;
        public double bsal;

        public employee()
        {
            Console.WriteLine("****");
            Console.WriteLine("*EMPLOYEE PAYROLL SYSTEM");
            Console.WriteLine("****");
        }

        public void accdet()
        {
            Console.WriteLine("Enter Emp ID=");
            empid = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Emp Name=");
            name = Console.ReadLine();

            Console.WriteLine("Enter emp basic salary");
            bsal = Convert.ToInt32(Console.ReadLine());
        }

        public void display()
        {
            Console.WriteLine("Employee ID = " + empid);
            Console.WriteLine("Employee Name = " + name);
            Console.WriteLine("Basic Salary of Emp = " + bsal);
        }
    }

    class fulltimeemp : employee, Ipayroll
    {
        public void calsal()
        {
            double da = bsal * 0.20;
            double ha = bsal * 0.42;
            double hra = bsal * 9.87;

            Console.WriteLine("Emp type = FULL TIME");

            double netsal = (bsal * da) + (ha * ha) + hra;

            Console.WriteLine("Emp Salary = " + netsal);
        }
    }

    class partimeemp : employee, Ipayroll
    {
        public void calsal()
        {
            Console.WriteLine("Emp type = PART TIME");
            Console.WriteLine("Emp salary = No Calculations required.");
            Console.WriteLine("Emp salary = " + bsal);
        }
    }
}
