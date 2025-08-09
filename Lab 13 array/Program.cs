using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_13_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] emails = new string[5];

            Console.WriteLine("Email Validator and Extractor\n");

            for (int i = 0; i < emails.Length; i++)
            {
                Console.Write($"Enter email address {i + 1}: ");
                emails[i] = Console.ReadLine();

                if (emails[i].Contains("@") &&
                    (emails[i].EndsWith(".com") || emails[i].EndsWith(".edu")))
                {
                    int atIndex = emails[i].IndexOf('@');
                    string username = emails[i].Substring(0, atIndex);
                    Console.WriteLine($"Valid email. Username: {username}\n");
                }
                else
                {
                    Console.WriteLine(" Invalid email address.\n");
                }
            }

            Console.WriteLine("Email check complete.");
        }
    }
    }

