using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Pringles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("This is a Pringles can simulator. You can fill it with your favorite flavor of Pringles and see how many you can fit in the can");
            string flavor = "";
            int count = 0;
            while (true)
            {
                Console.WriteLine("Enter a flavor of Pringles to add to the can (or type 'done' to finish):");
                flavor = Console.ReadLine();
                if (flavor.ToLower() == "done")
                {
                    break;
                }
                count++;
                Console.WriteLine($"You added {flavor} Pringles to the can. Total count: {count}");
            }
            Console.WriteLine($"You filled the can with {count} Pringles. Enjoy your snack!");
        }
    }
}
