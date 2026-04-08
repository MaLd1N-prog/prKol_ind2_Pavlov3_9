using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind2_Pavlov9
{
    class Student
    {
        public string LastName { get; set; }     
        public string FirstName { get; set; }   
        public string MiddleName { get; set; }    
        public string GroupNumber { get; set; } 
        public int Grade1 { get; set; }          
        public int Grade2 { get; set; }          
        public int Grade3 { get; set; }           

        public bool IsSuccessful
        {
            get
            {
              
                return Grade1 >= 3 && Grade2 >= 3 && Grade3 >= 3;
            }
        }

       
        public static Student Parse(string line)
        {
            string[] parts = line.Split(new char[] { ' ', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 7)
            {
                throw new FormatException($"Некорректный формат строки: {line}");
            }

            return new Student
            {
                LastName = parts[0],
                FirstName = parts[1],
                MiddleName = parts[2],
                GroupNumber = parts[3],
                Grade1 = int.Parse(parts[4]),
                Grade2 = int.Parse(parts[5]),
                Grade3 = int.Parse(parts[6])
            };
        }

        public override string ToString()
        {
            return $"Студент: {LastName} {FirstName} {MiddleName}\n" +
                   $"Группа: {GroupNumber}\n" +
                   $"Оценки: {Grade1}, {Grade2}, {Grade3}\n" +
                   $"Результат: {(IsSuccessful ? "СДАЛ" : "НЕ СДАЛ")}";
        }
    }
}
