using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo
{
    class Doctor
    {


        //encapsulation

        //public int id;

        //public string name;
        //public string address;

        private string national_id;

        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }


        public string National
        {
            get { return national_id; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    national_id = value;
                }
            }
        }
        //constuctor function

        //parameterless
        public Doctor()
        {
            Console.WriteLine("First");
            Id = 0;
            Name = "test";
            Address = "test-address";

        }

        //paramerterized

        public Doctor(int id, string name, string address,string n)
        {
            this.Id = id;
            this.Name = name;
            this.Address = address;
            this.national_id = n;
        }

        //old

        //public string Get_National()
        //{
        //    return national_id;
        //}
        //public void Set_National(string value)
        //{
        //    //string.IsNullOrEmpty(value)=!true=false

        //    //!false=true
        //    if (!string.IsNullOrEmpty(value))
        //    {
        //        national_id = value;
        //    }
        

       
        public void info()
        {
            Console.WriteLine($"{Id} {Name} {Address} {national_id}");
        }
    }
}
