using System.ComponentModel;

namespace assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 - Create an Enum called "WeekDays" with the days of the week (Monday to Sunday) as its members. Then, write a C# program that prints out all the days of the week using this Enum.
            //WeekDays Monday = new WeekDays();
            //Monday = WeekDays.Monday;
            //WeekDays Tuesday = new WeekDays();
            //Tuesday = WeekDays.Tuesday;
            //WeekDays Wednesday = new WeekDays();
            //Wednesday = WeekDays.Wednesday;
            //WeekDays Thursday = new WeekDays();
            //Thursday = WeekDays.Thursday;
            //WeekDays Friday = new WeekDays();
            //Friday = WeekDays.Friday;
            //WeekDays Saturday = new WeekDays();
            //Saturday = WeekDays.Saturday;
            //WeekDays Sunday = new WeekDays();
            //Sunday = WeekDays.Sunday;

            //Console.WriteLine($"Days of the Week :\n {Monday} \n {Tuesday} \n {Wednesday} \n {Thursday} \n {Friday} \n {Saturday} \n {Sunday} ");
            #endregion

            #region Q2 - Create an Enum called "Seas on" with the four seasons (Spring, Summer, Autumn, Winter) as its members. Write a C# program that takes a season name as input from the user and displays the corresponding month range for that season. Note range for seasons ( spring march to may , summer June to August , autumn September to November , winter December to February) 
            //Console.WriteLine("Enter a season (Spring, Summer, Autumn, Winter): ");

            //if (Enum.TryParse(Console.ReadLine(), out Seas_on season))
            //{
            //    switch (season)
            //    {
            //        case Seas_on.Spring:
            //            Console.WriteLine("Spring: March to May");
            //            break;
            //        case Seas_on.Summer:
            //            Console.WriteLine("Summer: June to August");
            //            break;
            //        case Seas_on.Autumn:
            //            Console.WriteLine("Autumn: September to November");
            //            break;
            //        case Seas_on.Winter:
            //            Console.WriteLine("Winter: December to February");
            //            break;
            //        default:
            //            Console.WriteLine("Invalid season");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid input. Please enter a valid season name.");
            //}
            #endregion

            #region Q3 - Assign the following Permissions (Read, write, Delete, Execute) in a form of Enum Create Variable from previous Enum to Add and Remove Permission from variable, check if specific Permission existed inside variable

            //User user = new User();
            //user.Id = 30;
            //user.Permissions = (Permission)4; 
            //user.Permissions = (Permission)10;

            //// Add Permission Read to User 
            //user.Permissions = user.Permissions ^ Permission.Read;
            //Console.WriteLine(user.Permissions);

            //// Remove Permission Read to User 
            //user.Permissions = user.Permissions ^ Permission.Read;
            //Console.WriteLine(user.Permissions);


            //// Check is User Has Permission Execute Permission or not 
            //if ((user.Permissions & Permission.Execute) == Permission.Execute)
            //    Console.WriteLine("User Has Execute Permission");
            //else
            //    Console.WriteLine("User Hasn't Execute Permission");

            //Console.WriteLine(user.Permissions); // Delete
            #endregion

            #region Q4 - Create an Enum called "Colors" with the basic colors (Red, Green, Blue) as its members. Write a C# program that takes a color name as input from the user and displays a message indicating whether the input color is a primary color or not.
            //Console.Write("Enter a Color : ");

            //if (Enum.TryParse(Console.ReadLine(), out Colors color))
            //{
            //    switch (color)
            //    {
            //        case Colors.Red:
            //            Console.WriteLine("Red: is a primary color ");
            //            break;
            //        case Colors.Blue:
            //            Console.WriteLine("Blue: is a primary color ");
            //            break;
            //        case Colors.Green:
            //            Console.WriteLine("Green: is a primary color ");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Color is not primary color");
            //}
            #endregion

        }
    }
}
