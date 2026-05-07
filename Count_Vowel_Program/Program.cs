using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Count_Vowel_Program
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
            Console.WriteLine("Enter a String:");
            string input = Console.ReadLine().ToLower();

            int vowelcount = 0;


            for (int i = 0; i < input.Length; i++)
            {
                char c = char.ToLower(input[i]);
                if (c == 'a' || c == 'e' || c == 'i' || c == 'o' || c == 'u')
                {
                    vowelcount++;
                }
            }

            Console.WriteLine("Number of Vowels are : " + vowelcount);

            Console.ReadLine();
        }


    }
}