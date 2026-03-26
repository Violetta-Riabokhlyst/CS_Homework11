namespace C__Homework11
{
    internal class Program
    {
        class Play : IDisposable
        {
            public string name;
            public string author;
            public string genre;
            public int year;

            public Play(string name, string author, string genre, int year)
            {
                this.name = name;
                this.author = author;
                this.genre = genre;
                this.year = year;

                Console.WriteLine("Created: " + name);
            }
            public void show()
            {
                Console.WriteLine(name + ", " + author + ", " + genre + ", " + year);
            }
            public void Dispose()
            {
                Console.WriteLine("Dispose called for: " + name);
            }
            ~Play()
            {
                Console.WriteLine("Destructor called for: " + name);
            }
        }

        static void Main(string[] args)
        {
            Play p1 = new Play("Hamlet", "Shakespeare", "Drama", 1603);
            p1.show();
            p1.Dispose();
            
            Play p2 = new Play("Romeo and Juliet", "Shakespeare", "Tragedy", 1597);
            p2.show();
            
        }
    }
}
