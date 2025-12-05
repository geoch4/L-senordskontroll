using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace Lösenordskontroll
{
    public class Account //klass som ansvarar för LOGIK om registrering och inloggning
    {
        public string Username { get; private set; }  // Sparar användarnamnet, private set=inkapsling
        public string Password { get; private set; }  // Sparar lösenordet

        // Metod för att registrera användare
        public bool Register(string username, string password) //Registrerar ett konto.
            //Tar emot två parametrar: användarnamn och lösenord. 
            //Returnerar true om allt går bra, annars false.
        {
            // Kollar om lösenordet är starkt nog
            if (!CheckPasswordStrength(password))   // Om lösenordet INTE är ok
            {
                Console.WriteLine("Lösenordet är för svagt.");
                Console.WriteLine("Det måste vara minst 6 tecken, innehålla en siffra, en stor bokstav och ett specialtecken.");
                return false;                        // Registrering misslyckas
            }

            // Om lösenordet är godkänt, spara användarnamn och lösenord
            Username = username;                     // Sätter användarnamn
            Password = password;                     // Sätter lösenord
            Console.WriteLine("Registrering lyckades!");
            return true;                             // Registrering lyckades
        }
        // Metod för inloggning
        public bool Login(string username, string password)
        {
            // Jämför inmatade uppgifter med sparade värden
            if (username == Username && password == Password)
            {
                Console.WriteLine("Inloggning lyckades!");
                return true;                         // Inloggning lyckad
            }

            Console.WriteLine("Felaktiga uppgifter.");
            return false;                            // Inloggning misslyckad
        }

        // Metod som kontrollerar lösenordets styrka
        public bool CheckPasswordStrength(string password)
        {
            // Minst 6 tecken
            if (password.Length < 6)
            {
                return false;
            }

            // Minst en siffra
            bool hasDigit = password.Any(char.IsDigit);          // Kollar om någon char är en siffra

            //  Minst en stor bokstav
            bool hasUpper = password.Any(char.IsUpper);          // Kollar om någon char är stor bokstav

            // Minst ett specialtecken (ej bokstav eller siffra)
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch)); // Något som inte är bokstav eller siffra

            // Alla krav måste vara uppfyllda
            return hasDigit && hasUpper && hasSpecial;
        }
    }
}


   
