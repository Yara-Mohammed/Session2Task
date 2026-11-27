using System;
namespace session2Task
{
    internal class Program
    {
        static void Task1( )
        {
            Console.Write("Enter score: ");
            int score = int.Parse(Console.ReadLine());

            if (score < 0 || score > 100)
            { Console.WriteLine("invalid score"); }
            else if (score >= 90)
            { Console.WriteLine("Grade: A"); }
            else if (score >= 80 && score < 90 )
            { Console.WriteLine("Grade: B"); }
            else if (score >= 70 && score < 80)
            { Console.WriteLine("Grade: C"); }
            else
            { Console.WriteLine("Try again"); }
        }

        static void Task2()
        {
            string day="";
            Console.Write("Enter day number: ");
            int daynumber = int.Parse(Console.ReadLine());

            switch(daynumber)
            {
                case 1:
                    day = "Saturday";
                    break;

                case 2:
                    day = "Sunday";
                    break;

                case 3:
                    day = "Monday";
                    break;

                case 4:
                    day = "Tuesday";
                    break;

                case 5:
                    day = "Wednesday";
                    break;

                case 6:
                    day = "Thursday";
                    break;

                case 7:
                    day = "Friday";
                    break;

                default:
                    day = "invalid day number";
                    break;
            }
            if (daynumber == 1 || daynumber == 7)
               { Console.WriteLine(day + " (weekend)"); }
            else
                { Console.WriteLine(day); }



        //switch expression

            string dayname = daynumber switch 
            { 
                1 => "Saturday" ,
                2 => "Sunday",
                3 => "Monday",
                4 => "Tuesday",
                5 => "Wednesday",
                6 => "Thursday",
                7 => "Friday",
                _ => "invalid day number"
            };
            if (daynumber == 1 || daynumber == 7)
            { Console.WriteLine(dayname + " (weekend)"); }
            else
            { Console.WriteLine(dayname); }
        }

         static void Task3()
        {
            Console.Write("Enter a number: ");
            int number = int.Parse(Console.ReadLine());

            for(int i =1; i<= 10;i++)
            {
                Console.WriteLine($"{number} x {i} = {number * i} ");
            }
        }
        static void Task4()
        {
            int num, sum = 0, count = 0;
            while (true)
            {
                Console.WriteLine("Enter a number (0 to stop): ");
                bool valid = int.TryParse(Console.ReadLine(), out num);

                if(!valid)
                { Console.WriteLine("Not a number , try again");
                    continue;
                }

                if(num == 0)
                { break; }
                sum += num;
                count++;
            }
            Console.WriteLine($"Sum = {sum} , Count = {count} ");
        }
        static void Task5()
        {
          string[] students = { "Ali", "Sara", "Omar", "Laila", "Mona" };
            foreach (string name in students)
            {
                if (name == "Sara") continue;
                if (name == "Laila") break;
                Console.WriteLine(name);
            }
        }
        //TASK 6
        static bool IsEven(int n)
        {
            return n % 2 == 0;
        }

        static int Max(int a,int b)
        {
            if (a > b)
                return a;
            else
                return b;
        }

        static void PrintLine(string text)
        {
            Console.WriteLine(text);
            for (int i = 0; i < text.Length; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();

        }

//TASK 7
       
        static double add(double a , double b)
        {
            return a+b;
        }
        static double subtract(double a, double b)
                {
            return a-b;
        }
        static double multiply(double a, double b)
        {
            return a*b;
        }
        static double divide(double a, double b)
        {
            if(b==0)
            {
                Console.WriteLine("cannot divide by zero!");
                return 0;
            }
            return a /b;
        }

        static void calculate (double a,char op, double b )
        {
            
            switch (op) {

              case '+':
                 {
                    Console.WriteLine("Result:" + add(a, b));
                    break;
                 }

              case '-':
                 {
                    Console.WriteLine("Result:" + subtract(a, b));
                    break;
                 }
              case '*':
                 {
                    Console.WriteLine("Result:" + multiply(a, b));
                    break;
                 }
              case '/':
                 {
                    if (b == 0)
                    {
                     Console.WriteLine("cannot divide by zero!");
                    }
                    else
                    {
                     Console.WriteLine("Result:" + divide(a, b));   
                    }
                    break;
                 }
              default:
                    Console.WriteLine("invalid operator");
                    break;
            }
        }

  // TASK 8
       static void PrintInvoice(string customer, double amount, double taxRate = 0.14, bool showTax = true)
        {
            double tax = amount * taxRate;
            double total = amount + tax;

            if (showTax)
            {
                Console.WriteLine($"Customer: {customer} | Amount: {amount} | Tax({taxRate * 100}%): {tax} | Total: {total}");

            }
            else
            { Console.WriteLine($"Customer: {customer} | Amount: {amount} | Total: {total}"); }
        }

        //TASK 9

        static double Area(double radius)
        {
            return 3.14 * radius * radius;
        }

        static double Area(double width , double height)
        {
            return width * height;
        }
        static double Area(double a, double b, double c)
        {
            double s = (a + b + c) / 2;
            return Math.Sqrt(s * (s - a) * (s - b) * (s - c));

        }


        //TASK 10

        static int Sum(int max)
        {
            int total = 0;
            for (int i = 1; i <= max; i++)  // Changed '<' to '<=' so 'max' is included in the sum.
            {
                total += i;    //Changed '=+'  to '+=' so 'i' is added to 'total'.
            }
            return total;    //Added a return statement to return the computed sum
     
        }


        //BOUNS 1


        static int readnumber()
        {
            Console.Write("Guess the number (1-100): ");
            int number = int.Parse(Console.ReadLine());
            return number;
        }

        static void guessthenumber()
        {
            int secretnumber = new Random().Next(1, 101);
            int guess;
            int attempts = 0;

            while (true)
            {
                guess = readnumber();
                attempts++;

                if (guess > secretnumber)
                {
                    Console.WriteLine("Too high");
                }
                else if (guess < secretnumber)
                {
                    Console.WriteLine("Too low");
                }
                else
                {
                    Console.WriteLine($"Correct! You guessed it in {attempts} attempts.");
                    break;
                }
            }
        }

        // BOUNS 2

        static void FizzBuzz()
        {
            for (int i = 1; i <= 100; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                { Console.WriteLine("FizzBuzz");}

                else if (i % 3 == 0)
                {Console.WriteLine("Fizz");}

                else if (i % 5 == 0)
                {Console.WriteLine("Buzz");}

                else
                {Console.WriteLine(i); }
            }
        }

















        static void Main(string[] args)
        {
            Task1();
            Task2();
            Task3();
            Task4();
            Task5();

            //task 6
            Console.WriteLine("Is it an even number? " + IsEven(4));
            Console.WriteLine("max number is " + Max(8,16));
            Console.WriteLine("max number is " + Max(8,2));
            PrintLine("Hello");

            //task 7

            Console.WriteLine("Enter first number: ");
            double n1 = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter second number:");
            double n2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Enter operator (+ - * /):");
            char op = char.Parse(Console.ReadLine());

            calculate(n1, op, n2);

            //task 8

            PrintInvoice("Ali", 100);
            PrintInvoice("Ali", 100, 0.10);
            PrintInvoice("Ali", 100, showTax: false);
            PrintInvoice(amount: 100, showTax: true, customer: "Ali", taxRate: 0.14);

            //task 9

            double r = 3;
            double width = 4, height = 6;
            double a = 3, b = 4, c = 5;
            Console.WriteLine($"Circle (r={r}): {Area(r):F2}");
          Console.WriteLine($"Rectangle ({width} x {height}): {Area(4,8):F2}");
          Console.WriteLine($"Triangle ({a},{b},{c}): {Area(3,4,5):F2}");


            //task 10

            Console.WriteLine("sum=" + Sum(10));

            //bouns 1

            guessthenumber();

            //bouns 2

            FizzBuzz();






        }
    }
}
