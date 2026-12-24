using Facade.src;
using Xunit;

namespace Facade.Tests
{
    // All tests redirect Console.Out, so they stay in one class: xUnit runs those one by one.
    public class FacadeTests
    {
        [Fact]
        public void Land_facade_makes_every_land_animal_noisy() =>
            Assert.Equal(["Meow", "Woof Woof"], Capture(new FacadeLand().MakeLandAnimalsNoise));

        [Fact]
        public void Land_facade_moves_every_land_animal() =>
            Assert.Equal(["Cat runs", "Dog walks"], Capture(new FacadeLand().MoveLandAnimals));

        [Fact]
        public void Sea_facade_makes_every_sea_animal_noisy() =>
            Assert.Equal(["Blob Blob", "Blub Blub"], Capture(new FacadeSea().MakeSeaAnimalsNoise));

        [Fact]
        public void Sea_facade_moves_every_sea_animal() =>
            Assert.Equal(["Tuna swims", "Salmon swims"], Capture(new FacadeSea().MoveSeaAnimals));

        [Fact]
        public void Air_facade_makes_every_air_animal_noisy() =>
            Assert.Equal(["Caw Caw", "Coo Coo"], Capture(new FacadeAir().MakeAirAnimalsNoise));

        [Fact]
        public void Air_facade_moves_every_air_animal() =>
            Assert.Equal(["Crow flies", "Pigeon walks"], Capture(new FacadeAir().MoveAirAnimals));

        private static string[] Capture(Action action)
        {
            var original = Console.Out;
            using var writer = new StringWriter();
            Console.SetOut(writer);

            try
            {
                action();
            }
            finally
            {
                Console.SetOut(original);
            }

            return writer.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
        }
    }
}
