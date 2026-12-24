namespace Facade.src
{
    internal class Pigeon : Animal
    {
        public Pigeon() { }

        override
        public void move()
        {
            Console.WriteLine("Pigeon walks");
        }

        override
        public void makeNoise()
        {
            Console.WriteLine("Coo Coo");
        }
    }
}
