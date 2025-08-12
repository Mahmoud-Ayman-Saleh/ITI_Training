using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo
{
    class Rooms
    {

        public int Id {  get; set; }
        public int NumberOfBed {  get; set; }

        public static int NumberOfRooms { get; set; }
        public Rooms(int id, int numberOfBed)
        {
            Id = id;
            NumberOfBed = numberOfBed;
            NumberOfRooms++;
        }

        public static void Get_Num_Rooms()
        {
            Console.WriteLine($"Number Of Rooms {NumberOfRooms}");
        }
    }
}
