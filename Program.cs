namespace TryCatch
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Write a number: "); // Ber användaren skriva ett nummer

            string input = Console.ReadLine();  // Läser in det användaren skriver

            try
            {
                int number = int.Parse(input);  // Försöker göra om texten till ett heltal
                Console.WriteLine($"You wrote: {number}"); // Success meddelande
            }
            catch (FormatException) // Körs om texten INTE kan göras om till ett tal
            {
                Console.WriteLine("Fel: Du måste skriva ett nummer!");//felmeddelande till användaren
            }
        }
    }

}
    

