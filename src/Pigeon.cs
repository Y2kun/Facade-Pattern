namespace Facade.src
{
    internal class Pigeon : Animal
    {
        public Pigeon() { }

        override
        public void Move()
        {
            Console.WriteLine("Pigeon walks");
        }

        override
        public void MakeNoise()
        {
            Console.WriteLine("Coo Coo");
        }
    }
}
