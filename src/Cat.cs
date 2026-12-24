namespace Facade.src
{
    internal class Cat : Animal
    {
        public Cat() { }

        override
        public void Move()
        {
            Console.WriteLine("Cat runs");
        }

        override
        public void MakeNoise()
        {
            Console.WriteLine("Meow");
        }
    }
}
