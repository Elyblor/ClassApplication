using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ClassApplication
{
    public class Lecturer : Person
    {
        private string _name = String.Empty;
        private string _surname = String.Empty;
        private string _course = String.Empty;
       
        public override void PrintRegistrationLetter()
        {
            //Do some codes here
            Console.WriteLine($"\n\nDear Mr/Mrs {_name[0]}. {_surname} \n\nWe are pleased to inform you that" +
            $" you have been recruited as a lecturer at Belgium Campus" +
            $"\nYour matriculation number is {GenerateMatriculation()} and your course name is {_course}.");
        }
        protected override int GenerateMatriculation()
        {
            int number = RandomNumberGenerator.GetInt32(100, 999);
            return number;
        }

        //Sorting in ascending order
        public override void SortArray(int[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        // swap temp and arr[i]
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
        }
        public override void GetDetails()
        {
            //Promt for input variables
            Console.WriteLine("Lecturer's name:");
            _name = Console.ReadLine() ?? String.Empty;
            Console.WriteLine("Lecturer's surname:");
            _surname = Console.ReadLine() ?? String.Empty;
            Console.WriteLine("Lecturer's course:");
            _course = Console.ReadLine() ?? String.Empty;
        }
    }
}
