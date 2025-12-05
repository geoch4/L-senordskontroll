using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lösenordskontroll
{
    public static class MenuHelper
    {
        // Statisk metod som skriver ut huvudmenyn
        public static void ShowMenu()
        {
            Console.WriteLine("===== HUVUDMENY =====");
            Console.WriteLine("1. Registrera");
            Console.WriteLine("2. Logga in");
            Console.WriteLine("3. Avsluta");
            Console.Write("Välj ett alternativ (1-3): ");
        }
    }
}
    

