using System;

public class Calculator
{
        static int GetValidInt(string message)
        {
         while(true)
            {
            Console.WriteLine(message);
            string input = Console.ReadLine() ?? "";
            
                if(int.TryParse(input, out int number))
                {
                    return number;
                }
                   Console.WriteLine("X invalid input please enter a correct value");
            }
        }
        
        static char GetValidOperator(string message)
        {
            while(true)
             {
                Console.WriteLine(message);
                string Input = Console.ReadLine() ?? "";
                
                if(Input.Length == 1 && "+, -, *, /".Contains(Input))
                {
                    return Input[0];
                }
                    Console.WriteLine("Please input a valid value!!");
             }
        }     
         
    public static void Main(string[] args)
    {
            
        Console.WriteLine("--WELCOME TO CALCULATOR--");
            
        while(true)
        {
                int num1 = GetValidInt("Enter 1st number:");
                int num2 = GetValidInt("Enter 2nd number:");
                char op = GetValidOperator("Enter an operation (+, -, *, /) ");
          
            switch(op)
            {
                    case '+':
                    Console.WriteLine($"Result {num1} + {num2} = {num1 + num2}");
                    break;
                     case '-':
                    Console.WriteLine($"Result {num1} - {num2} = {num1 - num2}");
                    break;
                     case '*':
                    Console.WriteLine($"Result {num1} * {num2} = {num1 * num2}");
                    break;
                    case '/':
                    if(num2 == 0)
                    {
                        Console.WriteLine("Cannot divide by zero!!");
                    }
                    else
                    {
                    Console.WriteLine($"Result {num1} / {num2} = {(double)num1 / num2}");
                    }
                    break;
                    
                default:
                    Console.WriteLine("Please select a valid operator!!");
                    break;
            }
            
            Console.WriteLine("\nDo you want to continue another calculation?");
            string choice = Console.ReadLine() ?? "";
            
            if(choice.ToUpper() != "Y" && choice.ToUpper() != "YES")
            {
                Console.WriteLine("Thank you....");
                break;
            }
                Console.WriteLine();
        }
    }
}
