using System;
//class Program
//{
/*  static void PrintMessage()
  {
      Console.WriteLine("Hello, this is a simple method");
  }*/
/*static void PrintName(string name)
{
   Console.WriteLine("Hello," + name);
}*/
/*static int square(int num)
 {
     return num * num;
 }*/
/* public static int AddNumbers(int a, int b)
 {
     return a + b;
 }*/
/* static public (int, int) GetMinMax(int[] numbers)
  {
      int Min = numbers.Min();
      int Max = numbers.Max();
      return (Min, Max);
  }*/
/*static public void Greet(string name = "Guest")
{
    Console.WriteLine("Hello, " + name);
}*/
/*static public string GetVowels(params string[] words)
{
    char[] vowels = { 'A', 'E', 'I', 'O', 'U' };
    return
    string.Concat(words.SelectMany(word => word.Where(c => vowels.Contains(char.ToUpper(c)))));
}*/
/*static public void Display(int a)
{
    Console.WriteLine("Arguement: " + a);
}*/
/*static public void Display(int a, int b)
{
    Console.WriteLine("Arguement: " + a +" and " + b);
}*/
// static public int Multiply(int x, int y) => x * y;
/*static public void SingHappyBirthday()
{
    Console.WriteLine("Happy birthday to you!");
}*/
//SINGLE PARAMETERS
/*static void MyMethod(string fname)
{
    Console.WriteLine(fname + "Refeses");
}*/
//MULTIPLE PARAMETERS 
/* static void MyMethod(string fname, int age)
 {
     Console.WriteLine(fname + " is " + age);
}*/
//DEFAULT PARAMETERS - {1}
/* static public void Greet(string name = "friend")
 {
     Console.WriteLine("Hello, " + name);
}*/
//{2}
/* public static void ShowMessage(string msg, string name = "friend")
 {
     Console.WriteLine(msg + ", " + name);
}*/
//RETURN VALUE - {1}
/*static int Add(int a, int b)
{
    return a + b;
}*/
//{2} 
/*static string ConcatenateName(string firstName, string lastName)
{
    return firstName + " " + lastName;
}*/
//NAMED ARGUEMENTS
/*static void MyMethod(string child1, string child2, string child3)
{
    Console.WriteLine("the youngest child is: " + child2);
}*/
/* static double Multiply(double a, double b)
 {
     return a * b;
}*/
/* static double Multiply(double a, double b, double c)
 {
     return a * b * c;
}*/
/*static int PlusMethod(int x, int y)
{
    return x + y;

}*/
/*  static double PlusMethod(double x, double y)
  {
      return x + y;
 }*/
/* static void Main(string[] args)
 {
     int result1 = PlusMethod(2, 6);
     double result2 = PlusMethod(2, 6);
     Console.WriteLine("PlusMethod(2, 6) = " + result1);
     Console.WriteLine("PlusMethod(2, 6) = " + result2);*/
/* double result1 = Multiply(2, 3);
 double result2 = Multiply(2, 3, 4);

 Console.WriteLine("Multiply(2, 3) = " + result1);
 Console.WriteLine("Multiply(2, 3, 4) = " + result2);*/

// MyMethod(child3: "John", child1: "Liam", child2: "Liam");
/* string fullName = ConcatenateName("John", "Doe");
 Console.WriteLine(fullName);*/
/*int result = Add(5, 3);
Console.WriteLine(result);*/
//  ShowMessage("Hello", "John");
// Greet();
//MyMethod("Liam", 5);
//MyMethod("Liam");
//  SingHappyBirthday();
/*int result = Multiply(5, 3);  
Console.WriteLine(result); */

// Display(10, 20);
/* string result1 = GetVowels("Hello", "World");
 Console.WriteLine(result1);  */

// Greet();
/*int[] numbers = { 5, 2, 9, 1, 7, 3 };
var ( Min,  Max) = GetMinMax( numbers);
Console.WriteLine($"Min: {Min}, Max: {Max}"); */
/* int a = 5;
 int b = 6;
 int AddNumbers = a + b;
 Console.WriteLine($"The add numbers of  is {a+b}");*/
/* int num = 4;
 int squareNumber = square(num);
 Console.WriteLine($"The square of {num} is {squareNumber}");*/
// PrintName("John");
//  PrintMessage();
// }
//}
class Program
{

    static void Main(string[] args)
    {
       
        Car myCar = new Car();
        myCar.Make = "Toyata";
        myCar.Model = "Camry";
        myCar.year = "2020";

        myCar.DisplayInfo();

        /* Student student1 = new Student(); //create objects
         student1.name = "Alice"; // setting property value
         student1.Display();//calling method*/
    }
}