using System;
using System.Text;
namespace prodject
{
    class Program
    {
        static void Main(string[] args)
        {
            // startar och viljer vilka ord  som väljs
            string[] ord = { "Ohio", "Jonathan", "Alpha", "skibidi", "Gay", "laudatur" }; // orden som går att välja mellan
            Random rand = new Random();
            int index = rand.Next(ord.Length); // vilket ord som ska användas
            string randomword = ord[index]; // Randomword är ordet som vallts
            

            //##########

            char[] hidenword = new char[randomword.Length]; //tar längden av randomword och gör det till en char
            for (int i = 0; i < hidenword.Length; i++) 
            {
                hidenword[i] = '_'; // gör om länged till _
            }

            int guesses = 10;

            //##########

            StringBuilder felord = new StringBuilder(); // skapar felords saken

            //##########

            while (hidenword.Contains('_'))// kollar om ordet innehåller _
            {

                //######

                Console.WriteLine("gissa ordet: "); // denna delen är bara simpel och man kan läsa själv vad den gör
                Console.WriteLine(hidenword);
                Console.WriteLine("skriv en bokstav eller hela ordet");
                
                //######

                string input = Console.ReadLine(); //här tar den in användares gissning
                input = input.Trim(); //detta gör så att om man bara svarar med mellanslag för att ha råkat så säger den bara det men inget annat händer

                //######
                

                if (randomword.Contains(input) && input.Length == 1) //här kollar den om man har vällt rätt bokstav och skriver in den på rätt ställen
                {
                    Console.Clear(); // denna fins för att göra så att skärmen inte blir så klotrad av en massa saker hela tiden
                    char usergues = input[0];
                    for(int i =0; i < randomword.Length; i++)
                    {
                        if (randomword[i] == usergues)
                        {
                            hidenword[i] = usergues;
                        }
                    }

                    Console.WriteLine("korrekt, du skrev rätt bokstav");
                }

                //######

                else if (input == "") // här säger det om man har använt mellanslag eller inte
                {
                    Console.Clear();
                    Console.WriteLine("du skrev bara med mellanslag, Det går inte");
                }

                //######

                else if (input.Length > 1 && input == randomword) //här kollar den om det skriv in hela ordet
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Du gissade rätt på hela ordet, bra gjort");
                    Console.ResetColor();
                    break;
                }

                //######

                else if (guesses == 0) //här kollar den om gissningar är slut eller inte
                {
                    Console.Clear();
                    Console.WriteLine("du har inga gissningar kvar");
                    Console.WriteLine("Ordet var " + hidenword);
                    Console.WriteLine("bättre lycka nästa gång");
                    break;
                }

                //######


                else // detta är slutet av allt om bokstaven ett orden man skrev inte funkade så las den in i ord man har gissat på och den tar bort ett från timern
                {
                    Console.Clear();
                    felord.Append(input + " ");
                    guesses--;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Bokstaven " + input + " finns inte i ordet");
                    Console.ResetColor();
                    Console.WriteLine("Du har " + guesses + " gissningar kvar");
                    Console.WriteLine("Du har gissat på: " + felord);



                }
            }
            //##########

            if (!hidenword.Contains('_')) // kollar så om man har gissat rätt på hela ordet
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Du har klarat det, Bra gjort");
                Console.ResetColor();
            }
        }
    }
}
