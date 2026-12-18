# [DEVCON 3: Sorting Shortage]

> Video Link: 
https://youtu.be/c7tUyXJEHGo

## Objective 

> The objective of the game is to efficiently sort incoming objects moving along a conveyor belt into their correct receptacles before they reach the end of the production line. Players must maintain factory flow by preventing conveyor jams, minimizing sorting mistakes, and managing an increasing number of objects as the difficulty progresses. 

## Basic Mechanics 

> Objects spawn onto a moving conveyor belt and travel toward the sorting area.  

> Correctly sorted objects increase the player's score. 

> Incorrectly sorted or missed objects result in penalties. 

> If too many unsorted objects accumulate, you lose.   

## Cut Concepts

> Objects vary in shape, size, and potentially weight. 

> Difficulty increases through faster conveyor speeds, higher spawn rates, and greater object variety. 

> Players interact with factory equipment rather than directly controlling objects. 

> Physics based tools such as paddles, ramps, gates, and pushers are used to redirect objects into the correct receptacles or a launching system for the selected boxes.

> Possible complex product orders for added difficulty

## Design Rationale 

> This concept was chosen because it places Unity's physics system at the center of the gameplay experience while keeping scripting requirements relatively straightforward. The conveyor sorting scenario naturally encourages the use of rigidbody physics, collision detection, gravity, and force based interactions. By having players manipulate machinery instead of directly controlling objects, the game emphasizes problem solving and physics experimentation. The simcade approach allows physics to remain accessible and entertaining rather than strictly realistic, creating a project that is both technically achievable and engaging for players. 


## Testing Notes - Prototype Version 1

> Payton:
> My primary concern with prototype 1 was that it did not incorporate physics into its game loop. 
> I believed that a large part of the problem was that the boxes had no opportunity to interact with one another, meaning the entire game could functionally be recreated in HTML or flash (if it were still around. 
> I suggested that the conveyor belt should simply spill out onto the factory floor. 


## Design Process - Iteration

> There were two versions created for this DevCon.
> The first version featured limited interaction between the physics objects, and as such the second version reworked the scene, the physics materials, and some scripts in order to better allow the game to fit within the "SimCade" format. 

> Early Sketches: 
![Chicken Scratch](https://github.com/SebastianP2423/Team04FactoryExperience/blob/PaytonTesting/SortingShortage/Assets/Screenshots/Sketch1.png)
![Chicken Scratchier](https://github.com/SebastianP2423/Team04FactoryExperience/blob/PaytonTesting/SortingShortage/Assets/Screenshots/Sketch2.png)

> Version 1:
![Image of Version 1](https://github.com/SebastianP2423/Team04FactoryExperience/blob/PaytonTesting/SortingShortage/Assets/Screenshots/Version1TestConveyor.png) 

> Version 2: 
![Image of Version 2](https://github.com/SebastianP2423/Team04FactoryExperience/blob/PaytonTesting/SortingShortage/Assets/Screenshots/Version2TestCubevalanche.png)


## Citations: 

> Work Listed is in order of priority/contribution. 
> Sebastian was the main programmer, with some light work and revisions done by Payton. 
> Documentation was done by Payton, with some initial writing done by Sebastian. 

> Scripting / Scene Work / Documentation by Sebastian Pineda Lanza

> Documentation / Scene Work / Scripting by Payton Bontje

> Asset Sourcing and Prefab Work         by Abby Butts 

> Design Work				 by Simon
