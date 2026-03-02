using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace StackInProcedural
{
    internal class Program
    {
       static Stack<string> stacks = new Stack<string>();
        static void Main(string[] args)
        {

            int choice = 0;

            do
            {
                Console.WriteLine("\n==Sports Stack Operations==");
                Console.WriteLine("1. Push (Add Sport)");
                Console.WriteLine("2. Pop (Remove Last In)");
                Console.WriteLine("3. Peek (View Top Sport)");
                Console.WriteLine("4. Display All Sports ");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                try
                {
                    choice = Convert.ToInt32(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Push();
                            break;

                        case 2:
                            Pop();
                            break;
                        case 3:
                            Peek();
                            break;
                        case 4:
                            Display();
                            break;

                        case 5:
                            Console.WriteLine("Exiting the program...");
                            break;
                        default:
                            Console.WriteLine("Invalid input Please enter 1-5");
                            break;

                    }

                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Please enter a number only.");
                }
                catch (Exception ex) { Console.WriteLine(ex.Message); }
            }
            while (choice != 5);
        }


            static void Push()
            {
                try
                {
           
                Console.Write("Enter sport to push: ");
                    string sports = Console.ReadLine();
                    stacks.Push(sports);
                Console.Clear();
                  Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.WriteLine($"{sports} pushed onto stack.");
                Console.ResetColor();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            
            }
       

            // Pop operation
            static void Pop()
            {
                try
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                string removed = stacks.Pop();
                    Console.WriteLine($"{removed} popped from stack.");
                Console.ResetColor();
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("Error: Stack is empty. Cannot pop.");
                }
            }

            // Peek operation
            static void Peek()
            {
                try
                {
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                string top = stacks.Peek();
                    Console.WriteLine($"Top sport is: {top}");
                Console.ResetColor();
                }
                catch (InvalidOperationException)
                {
                    Console.WriteLine("Error: Stack is empty. Nothing to peek.");
                }
            }

            // Display operation
            static void Display()
            {
                if (stacks.Count == 0)
                {
                    Console.WriteLine("Stack is empty.");
                }
                else
                {
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                    Console.WriteLine("Sports in stack:");
                Console.ResetColor();
                    foreach (string sport in stacks)
                    {
                        Console.WriteLine(sport);
                    }
                }
            }
        }
    }

