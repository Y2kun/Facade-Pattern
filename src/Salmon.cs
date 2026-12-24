namespace Facade.src
{
    internal class Salmon : Animal
    {
        public Salmon() { }

        override
        public void Move()
        {
            Console.WriteLine("Salmon swims");
        }

        override
        public void MakeNoise()
        {
            Console.WriteLine("Blub Blub");
        }
    }
}
