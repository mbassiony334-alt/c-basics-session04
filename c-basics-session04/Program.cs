using static System.Runtime.InteropServices.JavaScript.JSType;

namespace c_basics_session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
                the second price (index 1).*/
            double [] price= { 25.5, 40.0, 33.75 };

            Console.WriteLine(price[1]);

            /*Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
                        shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0.*/
           int[,] shelfCopies =
                     {
                        { 3, 5 },
                        { 1, 4 }
                    };

            Console.WriteLine(shelfCopies[1, 0]);
            PrintWelcomeMessage();
            PrintBookTitle("Dont care");



            //pass by value
            int pages = 400;
            AddBonusPages(pages);//450 
            Console.WriteLine(pages);//print 400 because send it by value cant change 

            //pass by ref
            double[] pp = { 1, 2, 3, 4, 5, 6, 7, };
            ApplyDiscount(pp);//-4
            Console.WriteLine(pp[0]);//-4 change wiil affect on orignal array because she point to same refrence in heap


            //pass by refrence of vlaue when any changed in func will also change in origin variable
           
            AddBonusPages(ref pages);//450 
            Console.WriteLine(pages);//print 450 

            //pass refrence type but his ref when function reign new array the prigin array will point to same new array
            ReplaceArray(ref pp);//10
            Console.WriteLine(pp[0]);//10 this point to same address

            double prices;//by out when acces func he will take value when acc function

            if (TryGetPrice("Clean Code", out prices))
            {
                Console.WriteLine(prices);
            }
            else
            {
                Console.WriteLine("Book not found");
            }

            PrintBookInfo("data");//will take pages default value 300
            PrintBookInfo("data",250);//will take new page
            PrintBookInfo(pages:250,title:"data");// use parm name to change sort

            PrintAllTitles("data", "system design", "algorithm");

        }
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("welcome king");
        }
        static void PrintBookTitle(string title) {
            Console.WriteLine($"Book {title}");
        }
        static void AddBonusPages(int p)
        {
            p += 50;
            Console.WriteLine(p);
        }
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
            Console.WriteLine(prices[0]);
        }
        static void AddBonusPages(ref int p)
        {
            p += 50;
            Console.WriteLine(p);
        }
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
            Console.WriteLine(prices[0]);
        }

        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }

        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book {title } and his pages Num: {pages}");
        }
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string s in titles)
            {
                Console.WriteLine($"Book {s} ");
            }
        }
    }
}
