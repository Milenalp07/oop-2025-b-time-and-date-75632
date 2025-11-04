using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_2025_b_time_and_date_75632.Models
{
    public static class TimeAndDateDriver
    {
        public static void Run()
        {
            Console.WriteLine("I am the DriverTimeAndDate class!");
        }

        public static void ShowAppDetails()
        {
            Console.WriteLine($"Application Name: {AppConstants.AppName}");
            Console.WriteLine($"Application Version: {AppConstants.AppVersion}");
        }
    }
}
