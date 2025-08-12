using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region datatype
            //int  long  float double
            //datatype  varible=value
            //int x = 5;
            //long y = 10000000000;
            //long a = 5; //low performance
            //float f = 10.5f;
            //double d =11000.55;
            //Console.WriteLine($"{x}  {y} {f} {d}");
            //boolean
            //isAdmin=>true,false 

            //bool isAdmin=true;
            //bool isClicked=false;
            //Console.WriteLine($"{isAdmin} {isClicked}");

            //char ''

            //char c = 'a';

            //string 

            //string str = "aya mahmoud";
            //Console.WriteLine($"hello {str}");


            #endregion

            #region Casting
            //string name=Console.ReadLine();
            //Console.WriteLine($"Hello, {name}!");
            //x,y => sum x+y

            //int x =int.Parse(Console.ReadLine());
            //int y = int.Parse(Console.ReadLine());
            //Console.WriteLine($"sum {x+y}");

            //implicity  conversion
            //long a = x;
            //int b = a;  error
            //explicity conversion
            //int b = (int)a;
            //int s = int.Parse(Console.ReadLine());

            #endregion

            #region Condition,switch
            //bool isAdmin = bool.Parse(Console.ReadLine());

            //if (isAdmin)
            //{
            //    Console.WriteLine("success login");
            //}

            //else
            //{
            //    Console.WriteLine("failed login");
            //}
            //else if(!isAdmin) {

            //        Console.WriteLine("failed login");
            //  }

            /*
             * = asign x=5
             * == compare
             * */
            //    int x = 20, y = 10;

            //if (x == y)
            //{
            //    Console.WriteLine("equel");

            //}
            //else if (x > y)
            //{
            //    Console.WriteLine("larger than");

            //}
            //else if (x < y)
            //{
            //    Console.WriteLine("less than");

            //}
            //char c =char.Parse(Console.ReadLine());
            //if(c == 'a')
            //    {
            //        Console.WriteLine("admin");
            //    }
            //else if (c == 'h')
            //    {
            //        Console.WriteLine("hr");
            //    }
            //  else if (c == 'u')
            //    {
            //        Console.WriteLine("user");
            //    }

            //    else
            //    {
            //        Console.WriteLine("unauth");
            //    }

            //switch (c)
            //{
            //    case 'a':
            //        Console.WriteLine("admin");
            //        break;
            //    case 'h':
            //        Console.WriteLine("hr");
            //        break;
            //    case 'u':
            //        Console.WriteLine("user");
            //        break;
            //    default:
            //        Console.WriteLine("unauth");
            //        break;


            //}
            #endregion

            #region Loop

            //Console.WriteLine("hello world");
            //Console.WriteLine("hello world");
            //Console.WriteLine("hello world");
            //Console.WriteLine("hello world");
            //Console.WriteLine("hello world");
            //Console.WriteLine("hello world");

            //for init  condation increment
            //for (int i = 1; i <= 100; i++)
            //{
            //    Console.WriteLine("hello world");
            //}

            //while
            //int i = 1;
            //while (i <= 100)
            //{
            //    if (i % 2 == 0) {
            //        Console.WriteLine(i);
            //        Console.WriteLine("i is even");
            //    }
            //    else
            //    {
            //        Console.WriteLine(i);
            //        Console.WriteLine("i is odd");
            //    }

            //    //Console.WriteLine("hello world");
            //    i++;
            //}

            //do while
            //int i = 1;
            //do
            //{
            //    if (i % 2 == 0)
            //    {
            //        Console.WriteLine(i);
            //        Console.WriteLine("i is even");
            //    }
            //    else
            //    {
            //        Console.WriteLine(i);
            //        Console.WriteLine("i is odd");
            //    }

            //    i++;
            //} while (i >= 100);



            #endregion

            #region Function

            //mahmoud
            //Total_Grades(80,60,70);
            //ali
            //Total_Grades(70,50,40);


            //ahmed

            //Total_Grades(30,50,60);


            // void  parameterless
            //void Total_Grades()
            //{
            //    int math = 100, prog = 40, network = 50;
            //    int total_grades = (math + prog + network) ;
            //    Console.WriteLine($"total grades {total_grades}");
            //}
            // void paramererized
            //void Total_Grades(int math,int prog, int network)
            //{

            //    int total_grades = (math + prog + network);
            //    Console.WriteLine($"total grades {total_grades}");
            //}


            //string a = welcome();

            //Console.WriteLine(a);
            //string welcome()
            //{
            //    return "welcome aya";
            //}

            //int Total_Grades(int math, int prog, int network)
            //{

            //    int total_grades = (math + prog + network);
            //    return total_grades;
            //}

            //void Grades_Per(int math, int prog, int network)
            //{
            //    int grade =(int)(( (double)Total_Grades(math, prog, network) / (double)300)*100);

            //    Console.WriteLine($"grades {grade}");
            //}
            //Grades_Per(80,70,50);
            //double x = 5.5;
            //int y = 10/3;

            //int x = (int)(0.666*100);

            //Console.WriteLine(y);
            #endregion

            #region OOP

            /**
             * class doctor{
             * id
             * 
             * name
             * 
             * age}
             * 
             * rooms{
             * 
             * 
             * }
             *object ahmed=new doctor()
             * 
             * 
             * 
             */

            //string name = "ahmed";
            //string address = "miniya";
            //Doctor ahmed = new Doctor();
            //ahmed.id = 1;
            //ahmed.name = "ahmed";
            //ahmed.address = "minya";

            //ahmed.national_id = "14478"; error
            //ahmed.info();
            //Console.WriteLine($"{ahmed.id} {ahmed.name} {ahmed.address}");

            //Doctor mohamed = new Doctor();   
            //mohamed.id = 2;
            //mohamed.name = "mohamed";
            //mohamed.address = "beni suef";
            //mohamed.info();
            //Console.WriteLine($"{mohamed.id} {mohamed.name} {mohamed.address}");

            //Doctor ali=new Doctor();

            //ali.info();

            //Doctor mone=new Doctor(3,"mona","cairo","123");
            //mone.Name = "";
            //mone.Set_National("567");
            //mone.Set_National("");
            //mone.Set_National("147");
            //mone.National = "";

            //mone.info();

            //Console.WriteLine(mone.Get_National());
            //Console.WriteLine(mone.Get_National());
            //Console.WriteLine(mone.National);
            #region Inhertance

            //Engineer aya = new Engineer();
            //Engineer aya = new Engineer(1,"aya",12,"civi",1000);
            //Persone mai = new Engineer(1,"aya",12,"civi",1000);
            //aya.Age = 25;
            //aya.Id = 1;
            //aya.Name = "aya";
            //aya.DisplayInfo();

            //Console.WriteLine($"dept {aya.Dept}");

            //aya.Display_Salery();

            // aya.NetSalary();

            //mai.DisplayInfo();
            #endregion

            #region Static
            Rooms room_1 = new Rooms(1, 3);
            Rooms room_2 = new Rooms(1, 3);
            Rooms room_3 = new Rooms(1, 3);
            Rooms room_4 = new Rooms(1, 3);
            Rooms room_5= new Rooms(1, 3);
            Rooms room_6= new Rooms(1, 3);
            Rooms room_7= new Rooms(1, 3);
            //Console.WriteLine(Rooms.NumberOfRooms);
            Rooms.Get_Num_Rooms();
            #endregion

            #endregion


        }
    }
}
