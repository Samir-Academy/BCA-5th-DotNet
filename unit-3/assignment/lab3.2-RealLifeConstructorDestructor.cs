using System;

namespace RealLifeConstructorDestructor
{
    class HotelRoom
    {
        private int roomNumber;
        private string guestName;
        private int nights;

        // Constructor: Initializes booking info
        public HotelRoom(int roomNumber, string guestName, int nights)
        {
            this.roomNumber = roomNumber;
            this.guestName = guestName;
            this.nights = nights;

            Console.WriteLine($"Booking confirmed: Room #{roomNumber} for {guestName} ({nights} night(s)).");
        }

        // Destructor: Called when object is destroyed (at end of program)
        ~HotelRoom()
        {
            Console.WriteLine($"Room #{roomNumber} booking for {guestName} is now released (object destroyed).");
        }
    }

    // class Program
    // {
    //     static void Main(string[] args)
    //     {
    //         Console.WriteLine("=== Hotel Booking System ===");

    //         HotelRoom booking1 = new HotelRoom(101, "Samir Acharya", 3);
    //         HotelRoom booking2 = new HotelRoom(102, "Aayusha Sharma", 2);

    //         Console.WriteLine("Bookings created successfully.");

    //         // Wait for user so destructor is noticeable when program exits
    //         Console.WriteLine("\nPress any key to exit...");
    //         Console.ReadKey();
    //     }
    // }
}
