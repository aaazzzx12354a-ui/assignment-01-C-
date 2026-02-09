namespace assignment_02_C__
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q-01


            //Console.Write("enter your num:");
            //double num = Convert.ToDouble(Console.ReadLine());
            //Console.WriteLine(num);
            #endregion

            #region Q-02
            //string s = "132fd";
            //int i = int.Parse(s);
            //Console.WriteLine(i);

            // this will throw an exception because the string "132fd" cannot be converted to an integer.
            #endregion

            #region Q-03
            //double num1 = 10.5;
            //double num2 = 3.2;

            //double sum = num1 + num2;
            //double division = num1 / num2;

            //Console.WriteLine("Sum = " + sum);
            //Console.WriteLine("Division = " + division);
            // When performing arithmetic operations with floating-point numbers in C#, 
            //the result may not be exactly accurate due to precision limitations.
            // Floating-point numbers are stored approximately, which can cause small rounding errors.
            #endregion

            #region Q-04
            //string original = "welcome";

            //string sub = original.Substring(2, 3);
            //Console.WriteLine(sub);
            #endregion

            #region Q-05
            //int a= 5;
            //int b = a;
            //b = 10;

            //Console.WriteLine($"a={a}");
            //Console.WriteLine($"b={b}");

            //When assigning one value type variable to another in C#, a copy of the value is created. 
            //Modifying one variable does not affect the other because they are stored in separate memory locations.

            #endregion

            #region Q-06

            #endregion

            #region Q-07

            //string str1 = "Hello";
            //string str2 = "world";
            //string result = str1 + " " + str2;
            //Console.WriteLine(result);
            #endregion

            #region Q-08
            //int d;
            //d = Convert.ToInt32(!(30 < 20));

            //A value 1 will be assigned to d.


            #endregion

            #region Q-09
            //Console.WriteLine(13 / 2 + " " + 13 % 2);

            //// 6 1

            #endregion

            #region Q-10
            //int num = 1, z = 5;


            //if (!(num <= 0))
            //    Console.WriteLine(++num + z++ + " " + ++z);
            //else
            //    Console.WriteLine(--num + z-- + " " + --z);

            //7 7
            #endregion

           

        }
    }
}
