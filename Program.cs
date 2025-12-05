namespace Lösenordskontroll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapar ett Account-objekt som håller vår användare
            Account account = new Account();     // Här lagras användarnamn + lösenord

            bool isRunning = true;               // Styr loopen

            while (isRunning)                    // Kör tills användaren väljer att avsluta
            {
                Console.Clear();                 // Rensar skärmen för att göra det snyggare
                MenuHelper.ShowMenu();           // Visar menyn

                string choice = Console.ReadLine();  // Läser in användarens val

                switch (choice)
                {
                    case "1": // Registrera
                        Console.Write("Ange användarnamn: ");
                        string regUsername = Console.ReadLine(); // Läser användarnamn

                        Console.Write("Ange lösenord: ");
                        string regPassword = Console.ReadLine(); // Läser lösenord

                        // Försöker registrera via Account-klassen
                        bool registerSuccess = account.Register(regUsername, regPassword);

                        // Vänta på knapptryckning så användaren hinner läsa
                        Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
                        Console.ReadKey();
                        break;

                    case "2": // Logga in
                        Console.Write("Ange användarnamn: ");
                        string loginUsername = Console.ReadLine(); // Läser användarnamn

                        Console.Write("Ange lösenord: ");
                        string loginPassword = Console.ReadLine(); // Läser lösenord

                        // Försöker logga in via Account-klassen
                        bool loginSuccess = account.Login(loginUsername, loginPassword);

                        Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
                        Console.ReadKey();
                        break;

                    case "3": // Avsluta
                        Console.WriteLine("Avslutar...");
                        isRunning = false;       // Avbryter loopen
                        break;

                    default:
                        Console.WriteLine("Fel val, försök igen.");
                        Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
                        Console.ReadKey();
                        break;
                }
            }
        }
    }
}
        
    

