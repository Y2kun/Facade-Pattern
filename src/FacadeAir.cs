namespace Facade.src
{
	public class FacadeAir
	{
	    private Animal crow;
	    private Animal pigeon;

	    public FacadeAir()
	    {
	        crow = new Crow();
	        pigeon = new Pigeon();
	    }

	    // Simplified method for air animals to make noise
	    public void MakeAirAnimalsNoise()
	    {
	        crow.MakeNoise();
	        pigeon.MakeNoise();
	    }

	    // Simplified method for air animals to move
	    public void MoveAirAnimals()
	    {
	        crow.Move();
	        pigeon.Move();
	    }
	}
}
