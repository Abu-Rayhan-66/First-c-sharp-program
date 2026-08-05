// // when you use don't want to use class in statement or you don't want to repeat class
// // using System
// using System.ComponentModel;

// class Test
// {
//     public static void Main(string[] args)
//     {
//         // this is a statement. a statement is a line of code which do a specific task.
//         // you need to use cemicolone; end of the statement
//         Console.WriteLine("Abu Rayhan");
//         //class-property   
//         Console.WriteLine("I am 27 years old");
//         // System.Console.WriteLine(12);
//         // Write just print the output but it doesn't create new line
//         Console.Write("I am a full-stack dev");
//         // Back slash (\) 
//         // to create new line
//         Console.Write("I am a full-stack dev \n");
//         // to give a tab for space
//         Console.WriteLine("I am a full-stack dev \t");
//         // to print double cot
//         Console.WriteLine("I am a full-stack dev \"");
//         // to print single cot
//         Console.WriteLine("I am a full-stack dev \'");
//         // to print \
//         Console.WriteLine("I am a full-stack dev \");
//     }
// }


// variable with their data type

// class LearnVariable
// {

//     public static void Main(string[] args)
//     {

//     string fullName = "Abu Rayhan";
//     int age = 27;
//     double gpa = 4.17;
//     bool isRegister = true;
//     char bloodGroup = 'A';

//     Console.WriteLine(fullName);
//     Console.WriteLine(age);
//     Console.WriteLine(gpa);
//     Console.WriteLine(isRegister);
//     Console.WriteLine(bloodGroup);
//     }
// }









// class Store
// {
//     public static void Main(string[] args)
//     {
//         string product ="Apple 13";
//         double price =300.5;
//         string category ="Smart Phone";
//         bool available =true;
//         int sold = 50; 

//         Console.WriteLine(product);
//         Console.WriteLine(price);
//         Console.WriteLine(category);
//         Console.WriteLine(available);
//         Console.WriteLine(sold);
//     }
// }

// constant variable and multiple variable assign and give value on one line


// class MultipleVariableAssign
// {
//     public static void Main(string[] args)
//     {   
//         // if you don't want to change value 
//         const string myName = "Abu Rayhan";
//         // if you want to assign multiple variable at once
//         int number1, number2,number3;
//         // if you want to assign same value for multiple variable 
//         number1 = number2 = number3 =10;

//         Console.WriteLine(myName);
//         Console.WriteLine(number1);
//         Console.WriteLine(number2);
//         Console.WriteLine(number3);
//     }
// }

// type casting to change the data type 
//  when you convert a data type from small data type to big data type then its convert automatically

//  Small to big data type. 
// byte
//  ↓
// short
//  ↓
// int
//  ↓
// long
//  ↓
// float
//  ↓
// double
// class TypeCasting
// {
//     public static void Main(string[] args)
//     {   
//         // implicate or auto type conversion
//         int age = 27;
//         double myAge = age;
//         // explicate or manual conversion
//         // output will be 500 when it's convert to int
//         double salary = 500.5;
//         int mySalary =(int) salary;

//         // using convert method
//         double price = 10.5;
//         int newPrice = Convert.ToInt32(price);
//         Console.WriteLine(Convert.ToDouble(age));

//          // using convert TryParse method for primitive data conversion
//         string herAge =  "10";
//         int ageOfHer ;
//         // if the conversion is succeed it will return true
//         // the converted value will be stored in the out variable
//         bool isSuccess = int.TryParse(herAge, out ageOfHer);

//         // using convert Parse method for primitive data conversion
//         string hisAge =  "10";
//         int ageOfHim = int.Parse( hisAge);

//         Console.WriteLine(myAge);
//         Console.WriteLine(mySalary);
//         // like template string 
//         Console.WriteLine($"new price is = {newPrice}");

//     }
// }


// get user information

// class UserInfo
// {
//     public static void Main(string[] args)
//     {
//         // so user can understand to give the input
//         Console.WriteLine("Enter you name");
//         // optional chining to handle null
//         string? userName = Console.ReadLine();
//         // user input will be in string so you have to convert in into int
//         Console.WriteLine("Enter you age");
//         int userAge =  Convert.ToInt32(Console.ReadLine());
//         // concatenation
//         Console.WriteLine("user name is " + userName);
//         Console.WriteLine("user age is " + userAge);
//         Console.WriteLine($"age is {userAge}");

//     }
// }


// class UserGpa
// {
//     public static void Main(string[] args)
//     { 
//         Console.WriteLine("Enter your GPA");
//         double userGpa = Convert.ToDouble(Console.ReadLine());
//         Console.WriteLine("User GPA is " + userGpa);
//     }
// }

// mathematical operators
// there are 3 types of primarily operator --> unary - binary- ternary
// unary --> works with one value, like if  just make a value negative by adding a (-) operator
// binary --> works with two values, like we normally do mathematical operation with two value
// 
// ternary --> works with three values, like we normally do mathematical operation with three value

class mathematicalOperator
{
    public static void Main(string[] args)
    {
        int number1 = 10;
        int number2 = 3;
        int result;

         result = number1 + number2;
         Console.WriteLine("addition " + result);
         result = number1 - number2;
         Console.WriteLine("subtraction " + result);
         result = number1 * number2;
         Console.WriteLine("multiplication " + result);
         result = number1 / number2;
         Console.WriteLine("division " + result);
        //  if you divide int with an int it will give int.
        // so make the big number to double to get decimal digits

         double divisionWithDecimal = (double)number1 / number2;
        //  if you want  3 decimal digits than you can do it with ToStrong method
         Console.WriteLine("division with decimal " + divisionWithDecimal.ToString("F3"));
         result = number1 % number2;
         Console.WriteLine("reminder " + result);
         Console.WriteLine("reminder " + result);
        
    
     
        
    }
}




