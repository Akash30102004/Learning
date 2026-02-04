using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning.Person
{
    internal class Person1
    {
        public string Name { get; }
        public int Age { get; }

        public Person1(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
    class Employee : Person1
    {
        public double Salary { get; }

        public Employee(string name, int age, double salary)
            : base(name, age)
        {
            Salary = salary;
        }
    }


    class HourlyEmployee : Person1
    {
        public double HoursWorked { get; }
        public double PayPerHour { get; }

        public double TotalPay => HoursWorked * PayPerHour;

        public HourlyEmployee(string name, int age, double hoursWorked, double payPerHour)
            : base(name, age)
        {
            HoursWorked = hoursWorked;
            PayPerHour = payPerHour;
        }
    }


    class PermanentEmployee : Person1
    {
        public double BasicSalary { get; }
        public double HRA { get; }
        public double DA { get; }
        public double Tax { get; }

        public double TotalPay => BasicSalary + HRA + DA;
        public double NetPay => TotalPay - Tax;

        public PermanentEmployee(string name, int age, double basicSalary, double hra, double da, double tax)
            : base(name, age)
        {
            BasicSalary = basicSalary;
            HRA = hra;
            DA = da;
            Tax = tax;
        }
    }
}
