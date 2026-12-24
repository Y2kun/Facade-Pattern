namespace Facade.src
{
	public class FacadeSea
	{
	    private Animal tuna;
	    private Animal salmon;

	    public FacadeSea()
	    {
	        tuna = new Tuna();
	        salmon = new Salmon();
	    }

	    // Simplified method for sea animals to make noise
	    public void MakeSeaAnimalsNoise()
	    {
	        tuna.MakeNoise();
	        salmon.MakeNoise();
	    }

	    // Simplified method for sea animals to move
	    public void MoveSeaAnimals()
	    {
	        tuna.Move();
	        salmon.Move();
	    }
	}
}
