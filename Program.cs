using ClassApplication;

//Variables initialization
int choice = 0;
int count = 0;

//Instantiate objects
Lecturer obj = new Lecturer();
Student obj1 = new Student();

Console.WriteLine("Please enter 1 if you are a Student or 2 if you are a Lecturer:");
choice = Convert.ToInt32(Console.ReadLine());

if (choice == 1)
{
    //Get student details
    obj1.GetDetails();

    //Display the registration letter
    obj1.PrintRegistrationLetter();
}
else if (choice == 2)
{
    //Get lecturer details
    obj.GetDetails();

    //Display the registration letter
    obj.PrintRegistrationLetter();
}
else
{
    Console.WriteLine("Invalid choice!");
}


//Promtp compute and display Fibonacci numbers
Console.WriteLine("\n\nPlease enter the first nth Fibonacci values:");
count = Convert.ToInt32(Console.ReadLine());
int[] myarr = new int[count];
obj.ComputeFibonacciNumbers(myarr, count);
Console.WriteLine($"The first {count} Fibonacci values are: {string.Join(", ", myarr)}");

