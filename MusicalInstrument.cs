namespace InheritancePolymorphism
{
    public abstract class MusicalInstrument
    {
        protected string Name;
        protected string Description;
        protected string HistoryText;
        protected int SoundFrequency;

        protected MusicalInstrument(string name, string description,
                                    string history, int frequency)
        {
            Name = name;
            Description = description;
            HistoryText = history;
            SoundFrequency = frequency;
        }

        public virtual void Sound()
        {
            Console.Beep(SoundFrequency, 500);
        }

        public virtual void Show()
        {
            Console.WriteLine($"Інструмент: {Name}");
        }

        public virtual void Desc()
        {
            Console.WriteLine($"Опис: {Description}");
        }

        public virtual void History()
        {
            Console.WriteLine($"Історія: {HistoryText}");
        }
    }
}