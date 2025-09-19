using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassApplication
{
    internal class Student : Person
    {
        private string _name = String.Empty;
        private string _surname = String.Empty;
        private string _course = String.Empty;

        public override void PrintRegistrationLetter()
        {
            //Do some codes here
            Console.WriteLine($"\n\nDear Student {_name[0]}. {_surname} \n\nWe are pleased to inform you that " +
            $"you have been registered as a student at Belgium Campus" +
            $"\nYour matriculation number is {GenerateMatriculation()} and your course name is {_course}.");
        }
        protected override int GenerateMatriculation()
        {
            int number = Random.Shared.Next(1000, 9999);
            return number;
        }

        //Sorting in descending order
        public override void SortArray(int[] arr)
        {
            //Do some codes here
            bool swapped = false;
            while(!swapped)
            {
                swapped = true;
                for (int i = 0; i < arr.Length - 1; i++)
                {
                    if (arr[i] < arr[i + 1])
                    {
                        // swap temp and arr[i]
                        int temp = arr[i];
                        arr[i] = arr[i + 1];
                        arr[i + 1] = temp;
                        swapped = false;
                    }
                }
            }
        }
        public override void GetDetails()
        {
            //Promt for input variables
            Console.WriteLine("Student's name:");
            _name = Console.ReadLine() ?? String.Empty;
            Console.WriteLine("Student's surname:");
            _surname = Console.ReadLine() ?? String.Empty;
            Console.WriteLine("Student's course:");
            _course = Console.ReadLine() ?? String.Empty;
        }
    }
}
