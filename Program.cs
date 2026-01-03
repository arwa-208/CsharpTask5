namespace CsharpTask5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter a list of Numbers");
            string input = Console.ReadLine();

            int[] numbers = Array.ConvertAll(input.Split(' '), int.Parse);

            //call the method to remove duplicate using Distinct()
            int[] uniqueNumbers = RemoveDuplicates(numbers);


            Console.WriteLine("List the unique values:");

            //join array elements into a single string seperated by spaces
            Console.WriteLine(string.Join(" ", uniqueNumbers));
        }

        static int[] RemoveDuplicates(int[] numbers)
        {
            int[]unique=numbers.Distinct().ToArray();
            return unique;


        }




        }
    }

