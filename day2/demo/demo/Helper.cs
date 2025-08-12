using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo
{
   static class Helper
    {

        public static string Capitlized(this string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return "not vaild";
            }
          char c= char.ToUpper(s[0]);

            string s2 = "";
            //s2 += c;
            
            //for (int i = 1; i < s.Length; i++)
            //{
            //    s2 += s[i];
            //}
            //return s2;

            return c + s.Substring(1);  
        }
        public static bool IsCapitlized(this string str)
        {

            if (string.IsNullOrEmpty(str))
            {
                return false;
            }
            return char.IsUpper(str[0]);

        }


        public static bool IsAgeMore18(this Student student)
        {
            return student.Age >= 18;
        }
        public static IEnumerable<Employee> Filter(this List<Employee> employees, Func<Employee,bool> del)
        {
            foreach (Employee emp in employees)
            {
                if (del(emp)){
                    yield return emp;
                }
            }
        }
    
    }
}
