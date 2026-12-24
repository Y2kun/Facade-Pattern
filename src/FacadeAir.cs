namespace Facade.src
{
	public class FacadeAir : AnimalFacade
	{
	    public FacadeAir() : base(new Crow(), new Pigeon()) { }

	    // Simplified method for air animals to make noise
	    public void MakeAirAnimalsNoise() => MakeNoise();

	    // Simplified method for air animals to move
	    public void MoveAirAnimals() => Move();
	}
}
