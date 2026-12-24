namespace Facade.src
{
    internal class Crow : Animal
    {
        public Crow() { }

        override
        public void Move()
        {
            Console.WriteLine("Crow flies");
        }

        override
        public void MakeNoise()
        {
            Console.WriteLine("Caw Caw");
        }
    }
}
