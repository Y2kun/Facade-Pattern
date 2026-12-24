# Facade-Pattern

This repository explains the **Facade pattern** with a small C# console program and a presentation.

## The idea

A facade is a class that offers a few simple methods for a more complex subsystem. The caller talks to
the facade and does not need to know which classes work behind it.

In this example the subsystem is a group of animals. Each animal can make a noise and move:

| Facade | Animals behind it | Methods |
|---|---|---|
| `FacadeLand` | `Cat`, `Dog` | `MakeLandAnimalsNoise()`, `MoveLandAnimals()` |
| `FacadeSea` | `Tuna`, `Salmon` | `MakeSeaAnimalsNoise()`, `MoveSeaAnimals()` |
| `FacadeAir` | `Crow`, `Pigeon` | `MakeAirAnimalsNoise()`, `MoveAirAnimals()` |

Without a facade, the caller has to create and call every animal:

```csharp
Animal cat = new Cat();
Animal dog = new Dog();
// ...then call the noise method of each animal, one by one
```

With the facade, two lines are enough:

```csharp
FacadeLand landFacade = new FacadeLand();
landFacade.MakeLandAnimalsNoise();
```

If another land animal is added later, only `FacadeLand` changes. The caller stays the same.

## Run it

You need the [.NET SDK](https://dotnet.microsoft.com/download) in the version named in `Facade.csproj`.

```bash
git clone https://github.com/Y2kun/Facade-Pattern.git
cd Facade-Pattern
dotnet run --project Facade.csproj
```

The program lets the land, sea and air animals make their noises and move. The output starts like this:

```text
Land Animals:
Meow
Woof Woof
Cat runs
Dog walks
```

## What is in here

| Path | Content |
|---|---|
| `Program.cs` | The caller. It only uses the three facades |
| `src/Facade*.cs` | The facades |
| `src/Animal.cs` and the other classes in `src/` | The subsystem |
| `Design-Pattern-Facade.pptx` | The presentation |
| `Facade.vpp` | The UML diagram (Visual Paradigm) |

## When to use a facade

- **Useful** when callers need only a small part of a subsystem, or when you want to hide its details.
- **Not needed** when the subsystem is a single simple class. A facade would only add another layer.

## License

BSD 3-Clause, see [LICENSE](LICENSE).
