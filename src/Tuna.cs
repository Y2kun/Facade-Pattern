namespace Facade.src
{
    internal class Tuna : Animal
    { 
        public Tuna() { }

        override
        public void Move()
        {
            Console.WriteLine("Tuna swims");
        }

        override
        public void MakeNoise()
        {
            Console.WriteLine("Blob Blob");
        }
    }
}
