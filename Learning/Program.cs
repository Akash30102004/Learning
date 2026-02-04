using Learning.Person;
using System;
using System.Threading.Channels;
namespace Learning
{
    class Program
    {
        static void Main(string[] args)
        {
            Person.Person person = new Person.Person(
                "Akash", "S", "123@gmail.com", new DateTime(2004, 10, 30));
            Console.WriteLine("isadult" + person.IsAdult);
            Console.WriteLine("Is Birthday today: " + person.Isbirth);
            Console.WriteLine("Sunsign: " + person.SunSign);
            Console.WriteLine("Screen name: " + person.ScreenName);

            Console.WriteLine("------------");
            Employee emp = new Employee("Akash", 20, 45000.00);
            Console.WriteLine("Employee Details");
            Console.WriteLine("Name: " + emp.Name);
            Console.WriteLine("Age: " + emp.Age);
            Console.WriteLine("Salary: " + emp.Salary);

            Console.WriteLine();
            Console.WriteLine("------------");
            Console.WriteLine();

            HourlyEmployee houremp = new HourlyEmployee("Akash", 21, 6.00, 70.00);
            Console.WriteLine("Hours Employee Details");
            Console.WriteLine("Name: " + houremp.Name);
            Console.WriteLine("Age: "+ houremp.Age);
            Console.WriteLine("Hours worked: "+ houremp.HoursWorked);
            Console.WriteLine("Pay for an hour: "+houremp.PayPerHour);
            Console.WriteLine("Total pay for houes worked: "+ houremp.TotalPay);

            Console.WriteLine();
            Console.WriteLine("-----------");
            Console.WriteLine();

            PermanentEmployee permanentemp = new PermanentEmployee("Akash", 21, 45000.00, 2500.00, 3000.00, 1000.00);
            Console.WriteLine("Permanent Employee Details");
            Console.WriteLine("Name: "+ permanentemp.Name);
            Console.WriteLine("Age: "+ permanentemp.Age);
            Console.WriteLine("Basic Salary: "+permanentemp.BasicSalary);
            Console.WriteLine("HRA: "+ permanentemp.HRA);
            Console.WriteLine("DA: "+ permanentemp.DA);
            Console.WriteLine("TAX: " + permanentemp.Tax);
            Console.WriteLine("Total Pay: " + permanentemp.TotalPay);
            Console.WriteLine(" NET Pay: "+ permanentemp.NetPay);

        }
    }
}
