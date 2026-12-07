# World colonizer
A mobile game based on factory games like factorio and mindustry
Unique idea was to have creatures, that can work for you, like arc: survival evolved or palworld 

Character Running and general scenery
![running around](GithubImages/RunningAround.png)

Character Build menu and inventory
![Building menu](GithubImages/BuildingMenu.png)

Character at a research bench
![Researchmenu](GithubImages/ResearchBench.png)

## What needs to be done refined Checklist part 1
* Tiles - Have more variety
* Tiles - Have a single built map | Atleast it's now enclosed
* Tiles - Have textures work properly | A simple system now works where i can easily change and modify tiles
* Tiles - Some should block movement | added a lot of stone tiles that block movement
* UI - Have UI design | Some Ui is imported to not only have transparent background
* Build menu - Better icons and more readability
* Grid - Refine tilemap editor for easier usability | Done
* Player - Add more animations for different states | Added running animations
* Player - Add more stats like health and death
* Player - Add a way to attack, probably autodefense like vampire survivor game
* Enemies
* Resource gathering - Add more effects | added a sound effect and a fleeing particle effect of gathered resource
* Resource gathering - Add more resources
* Technology tree - Add more technologies and research options
* Technology tree - Expand UI to be more user friendly and informative | UI now autogenerates on tech available and has information panel
* Multiplayer - Add a way to play offline for single player
* Multtiplayer - Sync more stuff together
* Sound effects - | added some sound effect to clicking buttons
* Particle effects

## Known Bugs
* Client movement lags behind, Might be because no movement prediction
* Network relay doesnt seem to catch incorrect player amount error
* A lot of multiplayer sync issues

# Notes
* Use Hash128 to uniquely identify a piece of data. A 128-bit hash value has an extremely low probability of hash collisions, which is quite funny
