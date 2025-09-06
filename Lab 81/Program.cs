using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_81
{
    internal class Program
    {

        static void uniqueWord(string sentence, List<string> uniqueWords, List<int> wordCounts) 
        {
            
            Console.WriteLine("Enter a sentence: ");
            sentence= Console.ReadLine();

            sentence= sentence.ToLower();

            string[] split = sentence.Split(' ');

            for (int i = 0; i < split.Length; i++)
            {
                if (split[i].Length == 0)
                {
                    continue;
                }

                int counter = 0;

                for (int j = 0; j < uniqueWords.Count; j++)
                {
                    if (uniqueWords[j] == split[i])
                    {
                        counter++;
                    }
                }

                if (counter == 0)
                {
                    uniqueWords.Add(split[i]);
                }
            }

        }

        static void wordCounts(string sentence, List<string> uniqueWords, List<int> wordCounts) 
        {
            for (int i = 0; i < uniqueWords.Count; i++)
            {
                Console.WriteLine($"{uniqueWords[i]} is found {wordCounts[i]} times");
            }

        }
        static void Main(string[] args)
        {
            List<string> uniqueWord = new List <string> ();
            List<int> wordCounts = new List<int> ();
            string sentence;

            uniqueWord(sentence, uniqueWord, wordCounts);
            wordCounts(sentence, uniqueWord, wordCounts);

        }
    }
}
