public class Book
{
    public int pages;
    public string title;
    public double price;
}
namespace projectTask1
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
           object book1=new Book(); 
            System.Console.WriteLine(book1);
            System.Console.WriteLine(book1.ToString());
            System.Console.WriteLine(book1.GetHashCode());
            System.Console.WriteLine(book1.GetType());
            System.Console.WriteLine(book1.Equals(book1));
           string x1 = "mariam";///will make an syntax error so I will change to be string
            try
            {
                int a = 10;
                int bb = 0;
                int res = a / bb;

            }
            catch(DivideByZeroException ex)
            {
                Console.WriteLine("It's an error to divide by zero");
                Console.WriteLine(ex.Message);
            }
            finally
            {
                System.Console.WriteLine("Done");
            }
            Book s=new Book();
            s.pages = 300;
            double d = s.pages;
            s.price = 49.99;
            int m=(int)s.price;
            string pagesText = "464";
            System.Console.WriteLine(Convert.ToInt32(pagesText));
            string yearText = "2023";
            System.Console.WriteLine (int.Parse(yearText));
            string badText = "abc";
            bool b=int.TryParse(badText, out m);
            if (b == false)
            {
                System.Console.WriteLine("Invalid");
            }
            int pagess = 464;
           string sp= pagess.ToString();  
            System.Console.WriteLine(sp.GetType());
            int copiess = 100;
            object o1 = copiess;
            int j = (int)o1;
            System.Console.WriteLine(o1);
            System.Console.WriteLine(j);
            int? yearr = null;
            System.Console.WriteLine(yearr);
            yearr = 2023;
            System.Console.WriteLine(yearr);
            string? reviewer = null;
            System.Console.WriteLine(reviewer);
            Book? bookk = null;
            try
            {
                Console.WriteLine(bookk?.title);
            }
            catch (NullReferenceException ex1)
            {
                Console.WriteLine("try to access null value");
                Console.WriteLine(ex1.Message);
            }
            Console.WriteLine(bookk?.title ?? "Untitled");
            bookk = new Book();
            bookk.title ??= "Untitled";
            Console.WriteLine(bookk.title);
            string? name = "Ahmed";
            string confirmedName = name!;
            Console.WriteLine(confirmedName);

        }
    }
}
