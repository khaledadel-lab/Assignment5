namespace Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();

            #region Question 01
            //Console.WriteLine("Compile-Time Error: 'Book.password' is inaccessible due to its protection level (private).");
            #endregion

            #region Question 02
            //Console.WriteLine(book.copiesInStock);
            #endregion

            #region Question 03
            //book.Title = "Clean Code";
            //Console.WriteLine(book.Title);
            #endregion

            #region Question 04
            //book.BookGenre = Genre.Science;
            //Console.WriteLine(book.BookGenre);
            #endregion


            #region Question 05
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion

            #region Question 06
            //int genreNumber = 1;
            //Genre castedGenre = (Genre)genreNumber;
            //Console.WriteLine(castedGenre);
            #endregion

            #region Question 07
            //Genre genre = Genre.Fiction;
            //string genreString = genre.ToString();
            //Console.WriteLine(genreString);
            #endregion

            #region Question 08
            //string genreText = "Science";
            //Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(parsedGenre);
            #endregion

            #region Question 09
            string invalidGenreText = "Mystery";
            if (Enum.TryParse(invalidGenreText, out Genre tryParsedGenre))
            {
                Console.WriteLine(tryParsedGenre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
            #endregion
        }
    }
}
