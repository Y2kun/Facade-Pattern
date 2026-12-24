# Class diagram

GitHub renders this diagram directly. The original Visual Paradigm project is [`Facade.vpp`](../Facade.vpp).

```mermaid
classDiagram
    direction TB

    class Program {
        +Main(args)$
    }

    class AnimalFacade {
        <<abstract>>
        -Animal[] animals
        #MakeNoise()
        #Move()
    }
    class FacadeLand {
        +MakeLandAnimalsNoise()
        +MoveLandAnimals()
    }
    class FacadeSea {
        +MakeSeaAnimalsNoise()
        +MoveSeaAnimals()
    }
    class FacadeAir {
        +MakeAirAnimalsNoise()
        +MoveAirAnimals()
    }

    class Animal {
        <<abstract>>
        +MakeNoise()*
        +Move()*
    }

    Program ..> FacadeLand
    Program ..> FacadeSea
    Program ..> FacadeAir

    AnimalFacade <|-- FacadeLand
    AnimalFacade <|-- FacadeSea
    AnimalFacade <|-- FacadeAir
    AnimalFacade o-- Animal

    FacadeLand ..> Cat : creates
    FacadeLand ..> Dog : creates
    FacadeSea ..> Tuna : creates
    FacadeSea ..> Salmon : creates
    FacadeAir ..> Crow : creates
    FacadeAir ..> Pigeon : creates

    Animal <|-- Cat
    Animal <|-- Dog
    Animal <|-- Tuna
    Animal <|-- Salmon
    Animal <|-- Crow
    Animal <|-- Pigeon
```

`Program` only knows the three facades. It never touches an animal class directly.
