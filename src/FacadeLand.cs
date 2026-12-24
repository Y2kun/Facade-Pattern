namespace Facade.src
{
	public class FacadeLand : AnimalFacade
	{
	    public FacadeLand() : base(new Cat(), new Dog()) { }

	    // Simplified method for land animals to make noise
	    public void MakeLandAnimalsNoise() => MakeNoise();

	    // Simplified method for land animals to move
	    public void MoveLandAnimals() => Move();
	}
}
