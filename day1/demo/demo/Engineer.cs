using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo
{
    class Engineer:Persone
    {

        public string Dept {  get; set; }
      public Engineer(int id, string name, int age,string dept,int salary):base(id, name, age, salary) 
        {
            Dept = dept;
        }

        public void Display_Salery()
        {
            Console.WriteLine(this.Salary);
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"{Id} {Name} {Age} {Dept}");
        }
    }
}
