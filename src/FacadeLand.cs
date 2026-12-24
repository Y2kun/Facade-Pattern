namespace Facade.src
{
	public class FacadeLand
	{
	    private Animal cat;
	    private Animal dog;

	    public FacadeLand()
	    {
	        cat = new Cat();
	        dog = new Dog();
	    }

	    // Simplified method for land animals to make noise
	    public void MakeLandAnimalsNoise()
	    {
	        cat.MakeNoise();
	        dog.MakeNoise();
	    }

	    // Simplified method for land animals to move
	    public void MoveLandAnimals()
	    {
	        cat.Move();
	        dog.Move();
	    }
	}
}
