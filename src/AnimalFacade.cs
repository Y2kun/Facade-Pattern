namespace Facade.src
{
	// Shared logic of the facades: forwards one simple call to every animal of a subsystem.
	public abstract class AnimalFacade
	{
	    private readonly Animal[] animals;

	    private protected AnimalFacade(params Animal[] animals)
	    {
	        this.animals = animals;
	    }

	    protected void MakeNoise()
	    {
	        foreach (Animal animal in animals)
	        {
	            animal.MakeNoise();
	        }
	    }

	    protected void Move()
	    {
	        foreach (Animal animal in animals)
	        {
	            animal.Move();
	        }
	    }
	}
}
