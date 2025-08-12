using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo
{
    class Persone
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        //private int Balance { get; set; } no inhirt

        protected int Salary {  get; set; }
        public Persone(int id,string name,int age,int salary) {
            Id = id;
            Name = name;
            Age = age;
            Salary = salary;

        
        }
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"{Id} {Name} {Age}");
        }
        //overloading
        public void NetSalary()
        {
            double tax = this.Salary * .1;
            double netS = this.Salary - tax ;

            Console.WriteLine($"Net Salary  {netS}");
        }

        public void NetSalary(double tax)
        {
            double netS = this.Salary - tax;

            Console.WriteLine($"Net Salary  {netS}");
        }
        public void NetSalary(string tax)
        {
            double netS = this.Salary - double.Parse(tax);

            Console.WriteLine($"Net Salary  {netS}");
        }
    }
}
