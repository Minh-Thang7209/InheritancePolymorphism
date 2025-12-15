namespace InheritancePolymorphism;

class Program
{
    static void Main(string[] args)
    {
         MusicalInstrument[] instruments =
            {
                new Violin(),
                new Trombone(),
                new Ukulele(),
                new Cello()
            };

        foreach (var instrument in instruments)
        {
            instrument.Show();
            instrument.Desc();
            instrument.History();
            instrument.Sound();
            Console.WriteLine(new string('-', 40));
        }
    }
}
