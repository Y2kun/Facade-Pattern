namespace Facade.src
{
	public class FacadeSea : AnimalFacade
	{
	    public FacadeSea() : base(new Tuna(), new Salmon()) { }

	    // Simplified method for sea animals to make noise
	    public void MakeSeaAnimalsNoise() => MakeNoise();

	    // Simplified method for sea animals to move
	    public void MoveSeaAnimals() => Move();
	}
}
