namespace Facade.src
{
    internal class Dog : Animal
    {
        public Dog() { }

        override
        public void Move()
        {
            Console.WriteLine("Dog walks");
        }

        override
        public void MakeNoise()
        {
            Console.WriteLine("Woof Woof");
        }
    }
}
