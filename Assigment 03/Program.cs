using System.Runtime.InteropServices;

namespace Assigment_03
{
    internal class Program
    {
        static void Main()
        {
            #region Question 1

            /*
             * Q 1
             Write a program that takes a number from the user then print yes if
             that number can be divided by 3 and 4 otherwise print no. 
            */

            /*Console.WriteLine("Enter a Number");
            int.TryParse(Console.ReadLine(), out int Number);
            
            if(Number % 3 == 0 && Number % 4 == 0)
            {
                Console.WriteLine("Yes");
            }
            else
            {
                Console.WriteLine("No");
            }
            */

            #endregion

            #region Question 2

            /*
             * Q 2
             Write a program that allows the user to insert an integer then print
             negative if it is negative number otherwise print positive.
            */
            /*
            Console.WriteLine("Enter A number");
            

        if (int.TryParse(Console.ReadLine(), out int Number))
            if (Number < 0)
            {
                Console.WriteLine("Negative");
            }
            else
            {
                Console.WriteLine("Positive");
            }
        else
            {
                Console.WriteLine("Please Enter an integer");
            }
            */

            #endregion

            #region Question 3
            /*
             * Q 4
             Write a program that takes 3 integers from the user then prints the max
             element and the min element.
             */

            /*
                Console.WriteLine("Enter 3 integers separated by spaces: ");
                string[]  input = Console.ReadLine().Split(' ');//Split Ti Separete between numbers by space
                //ensure That User Insert 3 Numbers
                if (input.Length == 3
                    && int.TryParse(input[0], out int a)
                    && int.TryParse(input[1], out int b)
                    && int.TryParse(input[2], out int c))
                {
                    int maximum = Math.Max(a, Math.Max(b, c));//compare b,c then the largest compare it with a
                    int minimum = Math.Min(a, Math.Min(b, c));//compare b,c then the smallest compare it with a

                    Console.WriteLine("Max element = " + maximum);
                    Console.WriteLine("Min element = " + minimum);
                }
                else
                {
                    Console.WriteLine("Invalid input, please enter exactly 3 integers.");
                }
            */
            #endregion

            #region Question 4

            /*
             * Q 4
             Write a program that allows the user to insert an integer number then
             check If a number is even or odd.
            */
            /*
            Console.Write("Enter an integer: ");

            if (int.TryParse(Console.ReadLine(), out int Number)) //to ensure that input is integer
            {
                if (Number % 2 == 0)
                {
                    Console.WriteLine("Even");
                }
                else
                {
                    Console.WriteLine("Odd");
                }
            }
            else
            {
                Console.WriteLine("please enter an integer ");
            }
            */
            #endregion

            #region Question 5

            /*
             * Q 5
            Write a program that takes character from the user then if it is a
            vowel chars (a,e,I,o,u) then print (vowel) otherwise print (consonant).
            */
            /*
            Console.Write("Enter a character: ");
            Char.TryParse(Console.ReadLine(),out char letter) ;   
           
            char lowerCh = char.ToLower(letter);

            if (lowerCh == 'a' || lowerCh == 'e' || lowerCh == 'i' || lowerCh == 'o' || lowerCh == 'u')
            {
                Console.WriteLine("Vowel");
            }
            else
            {
                Console.WriteLine("Consonant");
            }
           */
            #endregion

            #region Question 6
            /*
             * Q 6
            Write a program that allows the user to insert an integer then print
            all numbers between 1 to that number.
            */
            /*
            Console.Write("Enter an integer: ");

            if (int.TryParse(Console.ReadLine(), out int Number) && Number > 0)//to ensure that Number Is Integer & Number Greater Than 0
            {
                for (int i = 1; i <= Number; i++)
                {
                    if (i < Number)
                        Console.Write(i + ", ");//Separete By , -->that may waste in the memory
                    else
                        Console.Write(i);
                }
            }
            else
            {
                Console.WriteLine("please enter a +ve integer.");
            }
            */
            #endregion

            #region Question 7

            /*
             * Q 7
             Write a program that allows the user to insert an integer then
             print a multiplication table up to 12
            */
            /*
            Console.Write("Enter an integer: ");

            if (int.TryParse(Console.ReadLine(), out int num))//To ensure that input is integer
            {
                for (int i = 1; i <= 12; i++)
                {
                    Console.Write(num * i);

                    if (i < 12)
                    {
                        Console.Write(" ");
                    }
                }
            }
            else
            {
                Console.WriteLine("please enter an integer ");
            }
            */
            #endregion

            #region Question 8
            /*
             * Q 8
            Write a program that allows to user to insert number then print all
            even numbers between 1 to this number
             */
            /*
            Console.Write("Enter an integer: ");

            if (int.TryParse(Console.ReadLine(), out int Number) && Number > 1)
            {
                for (int i = 2; i <= Number; i += 2) //loop start from 2 and add 2 to i and stop when hg i more than input
                {
                    Console.Write(i + " ");
                }
            }
            else
            {
                Console.WriteLine("please enter an integer greater than 1.");
            }
            */
            #endregion

            #region Question 9
            /*
             * Q 9
             Write a program that takes two integers then prints the power.
            */

            /*
            Console.Write("Enter the base and the exponent separated by space: ");
            string[] input = Console.ReadLine().Split(' ');

            //ensure That User Insert 2 Numbers
            if (input.Length == 2 &&
                int.TryParse(input[0], out int baseNum) &&
                int.TryParse(input[1], out int exponent))
            {
                int result = 1;

                for (int i = 0; i < exponent; i++)
                {
                    result *= baseNum;
                }

                Console.WriteLine("Result = " + result);
            }
            else
            {
                Console.WriteLine("please enter two integers.");
            }

            */

            #endregion

            #region Question 10

            /*
             * Q 10
            Write a program to enter marks of five subjects and calculate total,
            average and percentage.
             */
            /*
            Console.WriteLine("Enter marks of five subjects separated by spaces: ");
            string[] input = Console.ReadLine().Split(' ');
            //ensure that user insert 5 int number
            if (input.Length == 5 &&
                int.TryParse(input[0], out int Number1) &&
                int.TryParse(input[1], out int Number2) &&
                int.TryParse(input[2], out int Number3) &&
                int.TryParse(input[3], out int Number4) &&
                int.TryParse(input[4], out int Number5))
            {
                int total = Number1 + Number2 + Number3 + Number5 + Number5;
                double average = total / 5.0;              
                double percentage = (total / 500.0) * 100; 

                Console.WriteLine("Total Marks = " + total);
                Console.WriteLine("Average Marks = " + average);
                Console.WriteLine("Percentage = " + percentage);
            }
            else
            {
                Console.WriteLine("please enter 5 integers ");
            }

            */
            #endregion

            #region Question 11
            /*
             * Q 11
            Write a program to input the month number and print the number of days
            in that month.
            */

            /*
            Console.Write("Enter month number : ");

            if (int.TryParse(Console.ReadLine(), out int month))//to ensure that input is int
            {
                int days;

                switch (month)
                {
                    case 1:  // January
                    case 3:  // March
                    case 5:  // May
                    case 7:  // July
                    case 8:  // August
                    case 10: // October
                    case 12: // December
                        days = 31;
                        break;

                    case 4:  // April
                    case 6:  // June
                    case 9:  // September
                    case 11: // November
                        days = 30;
                        break;

                    case 2:  // February
                        days = 28; 
                        break;

                    default:
                        Console.WriteLine("Invalid month number");
                        return;
                }

                Console.WriteLine("Days in Month: " + days);
            }
            else
            {
                Console.WriteLine("please enter a  number ");
            }

            */

            #endregion

            #region Question 12
            /*
             * Q 12
            Write a program to create a Simple Calculator
            */

            /*
            Console.Write("Enter first number: ");
            double Number1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Enter operator (+, -, *, /): ");
            Char.TryParse(Console.ReadLine(),out char op);

            Console.Write("Enter second number: ");
            double Number2 = Convert.ToDouble(Console.ReadLine());

            double result;

            switch (op)
            {
                case '+':
                    result = Number1 + Number2;
                    Console.WriteLine("Result = " + result);
                    break;
                case '-':
                    result = Number1 - Number2;
                    Console.WriteLine("Result = " + result);
                    break;
                case '*':
                    result = Number1 * Number2;
                    Console.WriteLine("Result = " + result);
                    break;
                case '/':
                    if (Number2 != 0)
                    {
                        result = Number1 / Number2;
                        Console.WriteLine("Result = " + result);
                    }
                    else
                    {
                        Console.WriteLine("Error ");
                    }
                    break;
                default:
                    Console.WriteLine("Error");
                    break;
            }
            */
            #endregion

            #region Question 13
            /*
             * Q 13
            Write a program to allow the user to enter a string and print the
            REVERSE of it.
             */

            /*

            Console.Write("Enter a string: ");
            string ? input = Console.ReadLine();

            string reverse = "";

            
            for (int i = input.Length - 1; i >= 0; i--)
            {
                reverse += input[i]; 
            }

            Console.WriteLine("Reversed string: " + reverse);
            */
            #endregion

            #region Question 14
            /*
             * Q 14
            Write a program to allow the user to enter int and print the REVERSED
            of it.
            */


            /*
            Console.Write("Enter an integer: ");
            int.TryParse(Console.ReadLine(), out int Number);

            
            string str = Number.ToString();//Convert Number To String

            
            if (Number < 0)//If Input Is -ve , Remove First Char (-) then return it
            {
                str = str.Substring(1);//Remove First Char (-)
                char[] arr = str.ToCharArray();//convert Char to array
                Array.Reverse(arr);//Reverse Array
                Console.WriteLine("Reversed: -" + new string(arr));
            }
            else//IF it +ve
            {
                char[] arr = str.ToCharArray();//convert Char to array
                Array.Reverse(arr);//Reverse Array
                Console.WriteLine("Reversed: " + new string(arr));
            }

          */

            #endregion

            #region Question 15
            /*
             * Q 15
            Write a program in C# Sharp to find prime numbers within a range of
            numbers
            */

            /*
            Console.Write("Input starting number of range: ");
            int.TryParse(Console.ReadLine(), out int start);    

            Console.Write("Input ending number of range: ");
            int.TryParse(Console.ReadLine(), out int end);

            Console.WriteLine($"The prime numbers between {start} and {end} are: ");

            for (int num = start; num <= end; num++)
            {
                if (num > 1) 
                {
                    bool isPrime = true;//if input greater than 1 , put variable true

                    for (int i = 2; i < num; i++)
                    {
                        if (num % i == 0) //if it  divided without remaining --> mot prime
                        {
                            isPrime = false;
                            break;
                        }
                    }

                    if (isPrime)
                        Console.Write(num + " ");
                }
            }
            */
            #endregion

            #region Question 16
            /*
             * Q 16
            Write a program in C# Sharp to convert a decimal number into binary
            without using an array
            */
            /*
            Console.Write("Enter a number to convert: ");
            int.TryParse(Console.ReadLine(), out int Number);

            string binary = "";

            while (Number > 0)
            {
                int remainder = Number % 2;            
                binary = remainder + binary; //add remainder at the start       
                Number = Number / 2;                       
            }

            Console.WriteLine($"The Binary of {Number} is {binary}.");
            */
            #endregion

            #region Question 17
            /*
             * Q 17 
             Create a program that asks the user to input three points (x1, y1),
             (x2, y2), and (x3, y3), and determines whether these points lie on a
             single straight line
            */
            /*
            Console.Write("Enter x1: ");
            double.TryParse(Console.ReadLine(),out double X1);
            Console.Write("Enter y1: ");
            double.TryParse(Console.ReadLine(), out double Y1);

            Console.Write("Enter x2: ");
            double.TryParse(Console.ReadLine(), out double X2);
            Console.Write("Enter y2: ");
            double.TryParse(Console.ReadLine(), out double Y2);

            Console.Write("Enter x3: ");
            double.TryParse(Console.ReadLine(), out double X3);
            Console.Write("Enter y3: ");
            double.TryParse(Console.ReadLine(), out double Y3);


            double result = X1 * (Y2 - Y3) +
                           X2 * (Y3 - Y1) +
                           X3 * (Y1 - Y2);

            if (result == 0)
            {
                Console.WriteLine("The points lie on the same straight line.");
            }
            else
            {
                Console.WriteLine("The points do NOT lie on the same straight line.");
            }
            */

            #endregion

            #region Question 18
            /*
             * Q 18
             Within a company, the efficiency of workers is evaluated based on the
             duration required to complete a specific task. A worker's efficiency level
             is determined as follows:
             - If the worker completes the job within 2 to 3 hours, they are considered
             highly efficient.
             - If the worker takes 3 to 4 hours, they are instructed to increase their speed.
             - If the worker takes 4 to 5 hours, they are provided with training to enhance their speed.
             - If the worker takes more than 5 hours, they are required to leave the company.
             To calculate the efficiency of a worker, the time taken for the task is
             obtained via user input from the keyboard.
            */

            /*
            Console.Write("Enter the time taken (in hours): ");
            double.TryParse(Console.ReadLine(), out double time);

            if (time >= 2 && time <= 3)
            {
                Console.WriteLine("The worker is highly efficient.");
            }
            else if (time > 3 && time <= 4)
            {
                Console.WriteLine("The worker needs to increase their speed.");
            }
            else if (time > 4 && time <= 5)
            {
                Console.WriteLine("The worker is provided with training to enhance speed.");
            }
            else if (time > 5)
            {
                Console.WriteLine("The worker is required to leave the company.");
            }
            else
            {
                Console.WriteLine("Error ");
            }
            */
            #endregion

            #region Question 19
            /*
             * Q 19
             Write a program that prints an identity matrix using for loop, in
             other words takes a value n from the user and shows the identity table of
             size n * n.
             */
            /*
            Console.Write("Enter the size of the identity matrix (n): ");
            int.TryParse(Console.ReadLine(), out int n);

            for (int i = 0; i < n; i++)  //loop on row
            {
                for (int j = 0; j < n; j++)  //loop on column
                {
                    if (i == j)
                        Console.Write("1 ");
                    else
                        Console.Write("0 ");
                }
                Console.WriteLine();
                */
            #endregion

            #region Question 20
            /*
             * Q 20
             Write a program in C# Sharp to find the sum of all elements of the array
             */

            /*
            Console.Write("Enter the number of elements in the array: ");
            int.TryParse(Console.ReadLine(), out int size);

            int[] arr = new int[size];
            int sum = 0;

            
            Console.WriteLine("Enter the elements of the array:");

            for (int i = 0; i < size; i++)
            {
                Console.Write($"Element[{i}]: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
                sum += arr[i]; 
            }

            Console.WriteLine("The sum of all elements of the array is: " + sum);
            */
            #endregion

            #region Question 21

            /*
             * Q 21
             Write a program in C# Sharp to merge two arrays of the same size
             sorted in ascending order.
             */
            /*
            Console.Write("Enter the size of the arrays: ");
            int.TryParse(Console.ReadLine(), out int Size);

            int[] arr1 = new int[Size];
            int[] arr2 = new int[Size];
            int[] merge = new int[2 * Size];

            Console.WriteLine("Enter elements of first array :");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"arr1[{i}]: ");
                int.TryParse(Console.ReadLine(), out arr1[i]);
            }

            Console.WriteLine("Enter elements of second array :");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"arr2[{i}]: ");
                int.TryParse(Console.ReadLine(), out arr2[i]);
            }

            
            for (int i = 0; i < Size; i++)
            {
                merge[i] = arr1[i];
                merge[i + Size] = arr2[i];
            }

            
            Array.Sort(merge);

            Console.WriteLine("\nMerged array in ascending order:");
            for (int i = 0; i < merge.Length; i++)
            {
                Console.Write(merge[i] + " ");
            }

            */

            #endregion

            #region Question 22
            /*
             * Q 22
            Write a program in C# Sharp to count the frequency of each element of an array.
            */

            /*

            Console.Write("Enter size of array: ");
            int.TryParse(Console.ReadLine(), out int Size);

            int[] arr = new int[Size];

            Console.WriteLine("Enter the elements of the array:");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"Element[{i}]: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            Console.WriteLine("\nFrequency of each element:");

            for (int i = 0; i < Size; i++)
            {
                bool counted = false;

                
                for (int j = 0; j < i; j++)//ensure from duplicated
                {
                    if (arr[i] == arr[j])
                    {
                        counted = true;//if duplicated number found
                        break;
                    }
                }

                if (!counted)//if element not counted
                {
                    int count = 1;
                    for (int k = i + 1; k < Size; k++)
                    {
                        if (arr[i] == arr[k])
                            count++;
                    }

                    Console.WriteLine($"{arr[i]} occurs {count} time(s).");
                }
            }
            */
            #endregion

            #region Question 23
            /*
             * Q 23
             Write a program in C# Sharp to find maximum and minimum element in an array
             */
            /*
            Console.Write("Enter the Size of array: ");
            int.TryParse(Console.ReadLine(), out int Size);

            int[] arr = new int[Size];

            Console.WriteLine("Enter the elements of the array:");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"Element[{i}]: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            int maximum = arr[0];
            int minimum = arr[0];

            for (int i = 1; i < Size; i++)
            {
                if (arr[i] > maximum)
                {
                    maximum = arr[i];
                }

                if (arr[i] < minimum)
                {
                    minimum = arr[i];
                }
            }

            Console.WriteLine($"\nMaximum element: {maximum}");
            Console.WriteLine($"Minimum element: {minimum}");
            */
            #endregion

            #region Question 24
            /*
             * Q 24
             Write a program in C# Sharp to find the second largest element in an array
             */
            /*
            Console.Write("Enter the Size of array: ");
            int.TryParse(Console.ReadLine(), out int Size);

            int[] arr = new int[Size];

            Console.WriteLine("Enter the elements of the array:");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"Element[{i}]: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            if (Size < 2)
            {
                Console.WriteLine("Array must have at least two elements ");
                return;
            }

            int first = int.MinValue;//put in the 2 variable the smallest value
            int second = int.MinValue;

            for (int i = 0; i < Size; i++)//loop on array
            {
                if (arr[i] > first)
                {
                    second = first;
                    first = arr[i];
                }
                else if (arr[i] > second && arr[i] != first)
                {
                    second = arr[i];
                }
            }

            if (second == int.MinValue)
                Console.WriteLine("all elements may be equal ");
            else
                Console.WriteLine($"The second largest element is: {second}");
            */
            #endregion

            #region Question 25
            /*
             * Q 26
             Consider an Array of Integer values with size N, having values as in this Example
             7 0 0 0 5 6 7 5 0 7 5 3
            write a program find the longest distance between Two equal cells. In this example. The
            distance is measured by the number Of cells- for example, the distance between the first and
            the fourth cell is 2 (cell 2 and cell 3).
            In the example above, the longest distance is between the first 7 and the
            10th 7, with a distance of 8 cells, i.e. the number of cells between the 1st
            And the 10th 7s.
            Note:
           - Array values will be taken from the user
           - If you have input like 1111111 then the distance is the number of
           Cells between the first and the last cell
             */

            /*
            Console.Write("Enter the size of the array: ");
            int.TryParse(Console.ReadLine(), out int Size);

            int[] arr = new int[Size];

            Console.WriteLine("Enter the elements of the array:");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"Element[{i}]: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            int maxDistance = -1;//intial values
            int value = -1;

            for (int i = 0; i < Size; i++)//first loop ..first element that we will compare other element by it
            {
                for (int j = Size - 1; j > i; j--)//second element that we will compare by it
                {
                    if (arr[i] == arr[j])//check that 2 element have same value
                    {
                        int distance = j - i - 1; //ex: i = 0, j = 9 , distance = 9 - 0 - 1 = 8
                        if (distance > maxDistance)
                        {
                            maxDistance = distance;
                            value = arr[i];
                        }
                        break; 
                    }
                }
            }

            if (maxDistance != -1)//if we found duplication , print largest distance
                Console.WriteLine($"The longest distance is {maxDistance} between two {value}'s.");
            else//if no duplicated found
                Console.WriteLine("No equal elements found in the array.");

            */
            #endregion

            #region Question 26
            /*
             * Q 26
              Given a list of space separated words, reverse the order of the words.
              Input: this is a test Output: test a is this
              Input: all your base Output: base your all
              Input: Word Output: Word
            Note :
             Check the Split Function (Member in String Class) Output will be a Single
             Console.WriteLine Statement
             */
            /*
            Console.Write("Enter a sentence: ");
            string ? input = Console.ReadLine();
            
           //split --> reverse --> separete --> Join
            Console.WriteLine(string.Join(" ", input.Split(' ').Reverse()));//Join --> Collect elements in one string and put a separetor
            */
            #endregion

            #region Question 27
            /*
             * Q 27
            Write a Program to Print One Dimensional Array in Reverse Order
             */

            Console.Write("Enter the size of the array: ");
            int.TryParse(Console.ReadLine(), out int Size);

            int[] arr = new int[Size];

            Console.WriteLine("Enter the elements of the array:");
            for (int i = 0; i < Size; i++)
            {
                Console.Write($"Element[{i}]: ");
                int.TryParse(Console.ReadLine(), out arr[i]);
            }

            Console.WriteLine("\nArray in Reverse Order:");
            for (int i = Size - 1; i >= 0; i--)
            {
                Console.Write(arr[i] + " ");
            }
            #endregion
        }
    }
}
