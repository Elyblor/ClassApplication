// See https://aka.ms/new-console-template for more information
using System;
using System.Security.Cryptography;

public abstract class Person
{
    public abstract void PrintRegistrationLetter();
    protected abstract int GenerateMatriculation();
    
    public void ComputeFibonacciNumbers(int[] numbers, int max)
    {
        //Do some codes 
        for (int i = 0; i < max; i++)
        {
            if (i == 0)
            {
                numbers[i] = 0;
            }
            else if (i == 1)
            {
                numbers[i] = 1;
            }
            else
            {
                numbers[i] = numbers[i - 1] + numbers[i - 2];
            }

        }
    }

    public abstract void SortArray(int[] arr);
    public abstract void GetDetails();
}