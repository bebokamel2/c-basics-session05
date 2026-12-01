namespace task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q1
            Book book = new Book();
            //Console.WriteLine(book.passWord); 
            // it cannot happen because it private

            //Q2
            Console.WriteLine(book.copieslnStock);
            // it will print because its internel and we still in same program

            //Q3
            Console.WriteLine(book.Title);
            // it will print too because its public and you can reach from anywhere

            //Q4
            Console.WriteLine(book.property);
            // here is here  i had to back to book class to add publice because it will not show if you add just genre 

            // Q5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            // Q6
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;

            //Q7
            Genre genre1 = Genre.Fiction;
            Console.WriteLine(genre1.ToString());

            // Q8
            string genreText = "Science";
            Genre genre2 = (Genre)Enum.Parse(typeof(Genre) ,genreText);

            // Q9
            string genreText2 = "Mystery";
            if(Enum.TryParse<Genre>(genreText2, out Genre genre3))
            {
                Console.WriteLine(genre3);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
        }
    }
}
