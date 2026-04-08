using System;
using System.Collections.Generic;
using System.IO;

namespace prKol_ind2_Pavlov
{
    class Program
    {
        static void Main(string[] args)
        {
            string filePath = "t.txt";

            try
            {
         
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("Файл не найден!");
                    return;
                }

                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
               
                    Stack<char> stack = new Stack<char>();

                    foreach (char c in line)
                    {
                        stack.Push(c);
                    }

                    while (stack.Count > 0)
                    {
                        Console.Write(stack.Pop());
                    }
                    Console.WriteLine(); 
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
