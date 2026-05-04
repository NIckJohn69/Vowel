internal class Vowel
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a character: ");
            char ch = Convert.ToChar(Console.ReadLine());

            switch (char.ToLower(ch))
            {
                case 'a':
                case 'e':
                case 'i':
                case 'o':
                case 'u':
                    Console.WriteLine("It is a vowel.");
                    break;
                default:
                    Console.WriteLine("It is a consonant.");
                    break;
            }
        }
    }