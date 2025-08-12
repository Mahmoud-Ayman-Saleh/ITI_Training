using System.Collections.Generic;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.CompilerServices;

namespace demo
{
    internal class Program
    {
        static void Main(string[] args)
        {



            #region Array
            /***
     * 
     * array
     * int
     * 1,2,3,4,5
     * 
     * string
     * aya ,mona, mai, ahmed
     * 
     * index
     * 
     * 0-length-1
     * 0     1     2    3
     * aya ,mona, mai, ahmed
     * 
     * string name=aya
     * 
     * arra[2]
     * 
     * fixed
     */

            //int[] numbers=new int[] {1,2,3,4 };

            //int[] numbers= new int[4];
            //0-3
            //numbers[0] =int.Parse( Console.ReadLine());
            //numbers[1] =int.Parse( Console.ReadLine());
            //numbers[2] =int.Parse( Console.ReadLine());
            //numbers[3] =int.Parse( Console.ReadLine());
            //numbers[4] =int.Parse( Console.ReadLine());  error
            //for (int i = 0; i <= numbers.Length - 1; i++)
            //{
            //    numbers[i] = int.Parse(Console.ReadLine());
            //}



            //Console.WriteLine($"len {numbers.Length}");
            //for (int i = 0; i <= numbers.Length-1; i++)
            //{
            //    Console.WriteLine($"index {i} value {numbers[i]}");
            //}

            //string[] names=new string[] {"aya","ahmed","ali","mona"};
            /***                            numbers
             * foreach(int  varible in collection){
             * 
             *                             names
             * foreach(string  varible in collection){
             * 
             * 
             * */
            //string s = "ahmed";
            //foreach (int item in numbers)
            //{
            //    Console.WriteLine($"value {item}");
            //}
            //foreach (char item in s)
            //{

            //}
            #endregion


            #region List

            //List<string> names = new List<string>();

            //names.Add("aya");
            //names.Add("mona");
            //names.Add("mai");
            //names.Add("ali");
            //names.Add("mohamed");
            //Console.WriteLine(names.Count);
            //List<string> list = ["ahmed", "mahmoud"];

            //names.AddRange(list);


            //names.Remove("ali");//[aya ,mona , mai, mohamed,ahmed , mahmoud]
            //names.RemoveAt(3);//[aya ,mona , mai, ahmed , mahmoud]


            //Console.WriteLine(names.Contains("mona"));  //true
            //Console.WriteLine(names.Contains("mohamed"));   //false

            //names.Sort();
            //foreach (var item in names)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #region var ,anonymous object


            //int x =5;

            //var y = 10;

            //var a;  error
            //y = "aya";  error

            //foreach (var item in )
            //{
            //}


            //Student student = new Student();

            //Anonymous object

            //var std = new { Id = 1, Name = "aya", Age = 10 };
            //student = std; //error
            //var std2 = new { Id = 2, Name = "mona", Age = 20 };
            //std2 = std;
            //var std3 = new { Id = 2, Name = "mona" };
            //std3 = std; //error
            //Console.WriteLine($"id {std.Id} name {std.name}");

            //int x = 123;
            //string str = "123";
            #endregion

            #region enumerable yield

            //var num =numbers();

            //foreach (var item in num)
            //{
            //    Console.WriteLine(item);
            //}

            #region yield


            //return one time

            //yield can return more value

            //var num2 = numbers2();
            //foreach (var item in num2)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion


            #region extention method

            //Console.WriteLine(Math.Sqrt(25));

            //Console.WriteLine(Helper.Capitlized("aya"));
            //Console.WriteLine(Helper.IsCapitlized("Aya"));

            //string name = "aya";
            ////name.IsCapitlized();

            ////name.Capitlized();


            //Student student = new Student();
            //student.Age = 19;

            //student.Name = "ahmed";
            //Console.WriteLine(student.IsAgeMore18());
            //Console.WriteLine(student.Name.Capitlized());
            #endregion

            #region delegete

            //var emps = EmployeesBasedOnExp(EmployeesData.Employees);
            //foreach (var e in emps)
            //{

            //    Console.WriteLine($"id {e.Id} name {e.Name} exp {e.NumOfExp}");
            //}

            //var emps = EmployeesBasedOnSalary(EmployeesData.Employees);
            //foreach (var e in emps)
            //{

            //    Console.WriteLine($"id {e.Id} name {e.Name} salary {e.Salary}");
            //}
            //var emps = AllEmployees(IsExpMore5, EmployeesData.Employees);
            //foreach (var e in emps)
            //{

            //    Console.WriteLine($"id {e.Id} name {e.Name} exp {e.NumOfExp}");
            //}
            //var emps = AllEmployees(IsSaleryMore5, EmployeesData.Employees);
            //foreach (var e in emps)
            //{

            //    Console.WriteLine($"id {e.Id} name {e.Name} salary {e.Salary}");
            //}
            /**
             * 
             * 
             * list<emplyee>< employes(function x){
             * 
             * if(x()){
             * 
             * 
             * }
             * }
             * 
         
             * eemployes(exper)
             *  eemployes(salary)
             * 
             * 
             * delegete =>pointer to function
             * 
             * list<emp>  employe
             * 
             * list<int> 
             * 
             * list<emplyee>< employes(delegete x){
             * 
             * if(x()){
             * 
             * 
             * }
             * }
             * func<emplyee,List<emp></emp>
             * 
             * func<int ,string ,bool>
             * func<int ,string,employee ,bool>
             * </employes>
             */

            #endregion

            #region Lambda Expression


            //Func<Employee, bool> del =  e=>  e.NumOfExp>5;

            //var emps = EmployeesData.Employees.Filter(e => e.Salary >= 5000);

            //foreach (var item in emps)
            //{
            //    Console.WriteLine(item.Salary);
            //}


            #endregion

            #region Linq
            //instead filter ,where
            //where
            //var emps = EmployeesData.Employees.Where(e => e.Salary >= 3000);

            //foreach (var e in emps)
            //{
            //    Console.WriteLine($"id {e.Id} name {e.Name} salary {e.Salary}");
            //}

            //select

            //var emps = EmployeesData.Employees.Select(s=>s.Name);

            //foreach (var item in emps)
            //{
            //    Console.WriteLine(item);
            //}
            //var emps = EmployeesData.Employees.Select(s => new {s.Name,s.Salary});

            //foreach (var item in emps)
            //{
            //    Console.WriteLine($"name {item.Name} salary {item.Salary}");
            //}

            //var empExpMore5 = EmployeesData.Employees.Where(x => x.NumOfExp >= 5);
            //var Names=empExpMore5.Select(x =>new { x.Name, x.NumOfExp });
            //pipline

            //var emps= EmployeesData.Employees.Where(x => x.NumOfExp >= 5).Select(x => new { x.Name, x.NumOfExp });
            //var emps = EmployeesData.Employees.Select(x => new { x.Name }).Where(x => x.NumOfExp >= 5); //error
            //foreach (var item in emps)
            //{
            //    Console.WriteLine($"name {item.Name} exp {item.NumOfExp} ");
            //}

            //take

            //var emps = EmployeesData.Employees.Take(3);
            //foreach (var item in emps)
            //{
            //    Console.WriteLine($"name {item.Name} exp {item.NumOfExp} ");
            //}
            //skip
            //var emps = EmployeesData.Employees.Skip(2);
            //foreach (var item in emps)
            //{
            //    Console.WriteLine($"name {item.Name} exp {item.NumOfExp} ");
            //}

            //first ,firstordefault
           //var emp = EmployeesData.Employees.Where(x => x.NumOfExp >= 15).First();
           // Console.WriteLine($"name {emp.Name} exp {emp.NumOfExp} ");
            var emp2 = EmployeesData.Employees.Where(x => x.NumOfExp >= 15).FirstOrDefault();

            //emp2= emp2 ?? new Employee()
            //{
            //    Name="any",
            //    NumOfExp = 0,
            //};

            Console.WriteLine($"name {emp2?.Name} exp {emp2?.NumOfExp} ");
            #endregion

            #region Current Lec
            /*****
             * Array
             * list
             * Ienumerable
             * 
             * yield
             * 
             * Extention method
             * 
             * var
             * 
             * anonymous obj
             * 
             * delelgete func
             * lambda experasion
             * 
             * linq
             * 
             */
            #region

            #region Next Lec

            /***
             * 
             * OrderBy
             * Group By
             * 
             * Sup Query 
             * relations 
             * reverse
             **** Code First
             * 
             * 
             * */
            #endregion


        }


        //eager execuation
        //public static IEnumerable<int> numbers()
        //{
        //    List<int> List = new List<int>();
        //    for (int i = 0; i < 5; i++)
        //    {
        //        List.Add(i);
        //    }

        //    return List;


        //}
        ////deffered execuation
        //public static IEnumerable<int> numbers2()
        //{
        //    for (int i = 0; i < 5; i++)
        //    {
        //        yield return i;
        //    }
        //}


        //func<employee,bool>
        public static bool IsExpMore5(Employee employee)
        {
            return employee.NumOfExp>= 5;
        }

        public static bool IsSaleryMore5(Employee employee)
        {
            return employee.Salary >= 5000;
        }

        //public static List<Employee> EmployeesBasedOnExp(List<Employee> employees)
        //{
        //    List < Employee > Employees = new List < Employee >();
        //    foreach (var emp in employees)
        //    {
        //        if (IsExpMore5(emp))
        //        {
        //            Employees.Add(emp);
        //        }
        //    }
        //    return Employees;
        //}
        //public static List<Employee> EmployeesBasedOnSalary(List<Employee> employees)
        //{
        //    List<Employee> Employees = new List<Employee>();
        //    foreach (var emp in employees)
        //    {
        //        if (IsSaleryMore5(emp))
        //        {
        //            Employees.Add(emp);
        //        }
        //    }
        //    return Employees;
        //}

        //public static void TotalGrades(int math,int prog)
        //{

        //    var total=math+prog;

        //    Console.WriteLine(total);
        //}
        //public static List<Employee> AllEmployees(Func<Employee,bool> del, List<Employee> employees)
        //{
        //    List<Employee> Employees = new List<Employee>();
        //    foreach (var emp in employees)
        //    {
        //        if (del(emp))
        //        {
        //            Employees.Add(emp);
        //        }
        //    }
        //    return Employees;
        //}
    }
}
