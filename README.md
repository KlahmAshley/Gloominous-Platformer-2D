**Game Engine Design & Implementation Project Final**

**Team contribution split**\
**Ashley 33%** Visual Upgrades to the game, Hat object pool, Enemy Reaction Observer, Profiler testing\
**Iris 34%** Improved replay system, fixed powerups, light gun for player bullet pool, Achievement System\
**Zach 33%** Fixed enemy factory, fixed input system, enemy pooling, UI Stats

**ADDITIONAL LINKS:**

**Google Slides:** 
https://docs.google.com/presentation/d/1YVyPqht4XI8UufvScDsH5wjyn_QwuEP1x0EkGmlwSgQ/edit?usp=sharing


**Enemy Reaction Video:**
https://drive.google.com/file/d/1bID0ELW2QZ5L3F6kP3qhbknisBp49Nsx/view?usp=sharing

--------------------------------------
**Game Design Pattern improvements/General Game Improvements:**

By: Ashley 

Explanation:
My improvements between the check in and the final mainly focused on art and the visuals to our game with: animations, particles, tile map and tile screen. I improved my command pattern as well which i will go into depth in the optimization section of this ReadMe.

Screenshots:

<img width="582" height="325" alt="Screenshot 2026-12-03 191442" src="https://github.com/user-attachments/assets/3201064b-f05a-4445-9a54-00a61b7fe424" />
<img width="128" height="144" alt="BasicSpriteshged" src="https://github.com/user-attachments/assets/b9b60b90-cc86-4de9-8664-2c201785d203" />
<img width="456" height="218" alt="Screenshot 2026-12-03 201110" src="https://github.com/user-attachments/assets/4e46f7d3-1cad-48bd-a21d-c5f4f61261f2" />
<img width="491" height="225" alt="Screenshot 2026-12-03 192022" src="https://github.com/user-attachments/assets/10428b51-54a1-42a2-8414-47035dfc1e09" />
<img width="488" height="225" alt="Screenshot 2026-12-03 191935" src="https://github.com/user-attachments/assets/65067c93-5ebf-46f3-9090-5f8fdfa709bf" />\


By: Iris

Explanation:

The replay system was modified to run all input handling on FixedUpdate instead of splitting them between Update and FixedUpdate. This was done because originally if the framerate was different between the actual attempt and the replay then it would desync extremely easily, making the replay functionally useless if the framerate changed at all. This issue was fixed by recording player inputs in Update, since it's the only function that can appropriately capture inputs. Then in FixedUpdate it then executes on whatever recorded inputs were added (and then cleansing the buffer), to ensure consistency between gameplay and replay. During the replay inputs are all done in FixedUpdate, going through a list of all inputs which were recorded every FixedUpdate cycle during the player's attempt. The benefit to this system is that the replay now accurately represents what the player did regardless of framerate, since the input execution is now all handled by FixedUpdate, which is agnostic to framerate.


Screenshots:


<img width="563" height="562" alt="gbsfdgenfhj,ghgfgd" src="https://github.com/user-attachments/assets/22802c54-088b-4e12-b3de-6db0fd4ea426" />

By: Zach

Explanation:
the factory has been modified to be a proper pattern implementation, and is set up to be a scriptable object made with modularity as its core intent. this was done because it was firstly not correctly implemented before, and secondly because under normal circumstances, a factory is most effective as a modular structure able to create variable types of objects on demand.

Screenshots:

<img width="548" height="176" alt="image" src="https://github.com/user-attachments/assets/f1a23511-347d-4c73-a86f-10c8a09467dc" />


**Optimization GDP**

**Implementation 1 : Object Pooling for Hat Command Pattern**

By: Ashley 

<img width="143" height="376" alt="Screenshot 2026-12-03 192311" src="https://github.com/user-attachments/assets/c4de9eb4-070d-41e9-bc65-ffce39b0397d" />

Explanation:

For my optimization pattern i decided to implement a Object Pool for the hats in my command pattern. Originally the Hat Command was enabling and disabling a singular hat on top of the players head. With the implementation of the Object Pool hats are now spawned on top of the players head and when removed the hat is placed into the object pool. When clicking L the hat command is executed creating a new hat component, changing the height in relation to the player and any another hats and is pushed into the stack. The max amount of hats allowed in a stack is 25 hats. When H is pressed Hat off is executed/ the undo command is invoked. Hat off pops the last hat added to the queue and returns it to the object pool.

Flowchart/UML/Pseudocode:

<img width="259" height="294" alt="Screenshot 2026-12-03 204601" src="https://github.com/user-attachments/assets/d9b576e5-2027-4de9-86b0-72b128885e9d" />


**Implementation 2 : Bullet Pool for Player**
By: Iris

Explanation:
The bullet spawner object, which is responsible for managing the bullet object pool, starts by instantiating 3 bullet objects, all of which start by disabling themselves. The 3 initial bullets are the only ones that are instantiated for the level's lifetime. Whenever the player shoots a bullet, it takes the next bullet in the queue, triggers the spawn script, then adds it back at the end of the queue. If the bullet it takes is already active, it is despawned to use, which is fine in most circumstances because the player will rarely have more than 3 projectiles out at once. Using object pooling is better for performance since it means new objects do not need to be constantly instantiated, instead the already existing objects are enabled and disabled when applicable. Theoretically, if the game handled a lot more projectiles then the optimization would be more substantial.

Pseudocode: 

Bullet spawner object\
On start:\
   &nbsp;Repeat 3 times:\
     &nbsp; &nbsp;    Get bullet object\
      &nbsp; &nbsp;   Tell bullet who the player is\
    &nbsp; &nbsp;     Add bullet to queue\
On shoot:\
  &nbsp;   Take next bullet in queue\
  &nbsp;   Despawn it (in case it's already enabled)\
  &nbsp;   Enable it\
  &nbsp;   Add bullet to end of queue\
 &nbsp;    Send bullet fired signal (for achievement manager)\

Bullet object\
On spawn:\
   &nbsp;  Set active\
  &nbsp;Set position at player's position\
  &nbsp;   Set sprite to player's colour\
  &nbsp;   Set direction to player's current facing direction\
 &nbsp;    Add velocity\
  &nbsp;   Trigger despawn function in 3 seconds\
On despawn:\
  &nbsp;   Stop despawn coroutine (so it doesn't stack from multiple despawn triggers)\
   &nbsp;  Set inactive\
   &nbsp;  Reset velocity

**Implementation 3 : Enemy Pooling**

By: Zach

Explanation:

I added some simple optimization using a pool for all enemy objects, also tying my object pool directly to the factory to hopefully allow it to be totally modular in what it can store. initially my object pool was designed to pool the "zachEnemy" bullets to optimize in case the somewhat consistent instantiation and destruction was disruptive, but I modified it to be usable with any prefab and properly pool and create wherever necessary. of course, given the actual scale of our game, this change is mostly unnecessary and the profiler sees little change from it, but assuming the game were larger it would certainly have greater impact.

Flowchart/UML/Pseudocode:

Generic Object Pool\
Update:\
&nbsp;   toggle Badmode
on GetObject:\
&nbsp;   if object in pool:\
&nbsp;      remove from pool\
&nbsp;      set active\
   if no object available:\
  &nbsp;    call factory
on ReturnObject
&nbsp;   if not badmode:\
&nbsp;      set object inactive
 &nbsp;     add to pool
   if badmode:\
      destroy it
   
-------------------------------------------------------------------------------------------
**Observer & State**

**Implementation 1 : Enemy Reaction (Observer)**

By: Ashley 

Explanation:

For my observer pattern I made it so when 5 orbs are collected the enemies sprite changes to a different reaction. I made Enemy the observer class by adding an additional Notify method that each enemy inherits. Within the enemies they each are now effected by the subject when NotifyObserver is called. This makes the isEnemyReactionOn bool true and the enemies will subsequently change to their reaction sprite. Orb Collision inherits from Subject, and is what the observers subscribe too. The Orb Collision script checks if the react amount of orbs have been collected (5) and notifies the observers when it does causing the reaction change. 

Flowchart/UML/Pseudocode:

<img width="485" height="338" alt="Screenshot 2026-12-03 225528" src="https://github.com/user-attachments/assets/498b9123-0684-4ad1-a0c5-974b390a4107" />


**Implementation 2 : Achivement System (Observer)**
By: Iris

Explanation:

The UML diagram shows only the necessary information for the AchievementManager. The invoke actions written in the publisher triggers the corresponding function in Achievement Manager.
The publishers invoke the signals when their respective action occurs, for instance in an enemy's death function, it also invokes Death(), which the AchievementManager is subscribed to, and triggers EnemyKilled(). This is useful because the observer doesn't care about the objects until they send their signals, at which point the AchievementManager checks if the player is now eligible for the corresponding achievements. This is good for optimization because the objects do not have references to each other, the publishers just send a signal which the AchievementManager is listening for, reducing the number of operations that need to be done.

Flowchart/UML/Pseudocode:

<img width="318" height="361" alt="dvsvsvdsvfdvd" src="https://github.com/user-attachments/assets/16e62ccf-d401-4086-9156-21537d00b9d4" />

**Implementation 3 : Stats Ui**

By: Zach

Explanation:

this implementation is substantially simpler than others, the orb tracker and stat tracker each subscribe to the playerMovement and then respectively Orbcollision and PowerupCollider, then listen for when the player picks up or loses any orbs or powerups, in either case, the respective publisher invokes the event and the observer updates the respective UI text.

Flowchart/UML/Pseudocode:

<img width="1307" height="473" alt="image" src="https://github.com/user-attachments/assets/d324234f-d862-44c3-9717-1ac269c60678" />

--------------------------------------------------------------

Profiling:

For the profiling we had set up both the Hat Pool and Bullet Pool (Enemy) to switch to a poorly optimized version of its function when B is pressed. Instead of having the objects correctly instantiated then returned to the pool, this poor version would instead instantiate the bullet or hat then destroy it when finished instead of pooling. Due to the small nature of the game we did not see any significant changes in the profiler. 

With Pooling:

<img width="949" height="251" alt="GoodPoolProfiler" src="https://github.com/user-attachments/assets/3d953251-6f56-4af6-992d-492536dba13a" />

Without Pooling:

<img width="950" height="248" alt="BadPoolProfiler" src="https://github.com/user-attachments/assets/f8af95d2-45e2-4b52-acde-e905676b0e0c" />

Related Code:

<img width="605" height="540" alt="Screenshot 2026-12-03 230533" src="https://github.com/user-attachments/assets/ef948164-613c-46cd-8351-505a31401c15" />
<img width="362" height="520" alt="Screenshot 2026-12-03 230606" src="https://github.com/user-attachments/assets/22802904-36b1-4ada-81e5-b15d66610ff6" />\


Any Third Party content is cited within its respective script.


-----------------------------------------------------------------------


**Game Engine Design & Implementation Project Check-In**
--------------------------------------
**Group Formation:**

**Our strategies for creating the group**                                                                                                  
For creating our group we strategized by teaming up with our GDW group. Originally we planned on using our GDW game,
but due to its lack of playability progress, discomfort in using Unreal engine and working on past in-class activities 
in different engines, we decided to create a new game in Unity for this project. The pros of this is that we have worked
before in 2nd year as a GDW team, understand each other's workflows and have already established communication between members.
We hope to sharpen these skills in Unity and get the concepts solid before venturing into using them with Unreal Engine.


**Ashley 35%** 	
Audio Manager,
Orb Factory,
Hat Command Pattern,
Any Art/Visuals, and
Documentation (Aside from each persons individual)

**Iris 35%**
Gameplay programming,
Scene Manager,
Power Ups Factory,
Death Replay System, and
Implementing DLL 

**Zach 30%**
Gameplay programming,
Game Manager,
Enemy Factory, and
Button Remapping

**Gantt Chart:**

<img width="512" height="331" alt="Yellow and Purple Simple Project Timeline Gantt Chart" src="https://github.com/user-attachments/assets/29601890-d66b-4c55-b480-b84092021313" />

--------------------------------------
**Interactive Media Scenario Information:**

The purpose of this project is to create a game that best showcases the learning objectives of the Game Engine Design and Implementation
course. The game we are creating is 2D platformer based on stylistic concepts from our main GDW game. In this game the players main 
objective is to collect all the red, blue and green orbs without running into enemies.The player can pick up different powerups as well
to help them evade enemies and platform easier.There is 2 levels, the player wins when all the orbs have been collected from both levels,
the player loses if they run into an enemy, fall into the void or run out of time, the game then restarts. 

<img width="582" height="326" alt="Screenshot 2026-10-29 222609" src="https://github.com/user-attachments/assets/62594982-acfd-47fc-8b0f-2919c0931243" />

<img width="582" height="326" alt="Screenshot 2026-10-29 222542" src="https://github.com/user-attachments/assets/cc0afcd1-ba5d-4c99-a48f-2276e808cb70" />


--------------------------------------
**Singleton**

**Implementation 1 : Audio Manager**
By: Ashley 

Explanation:

My Audio Manager singleton was implemented by first inheriting from a generic singleton class which when instanced insures there is only one of those instances in a scene and destroy the rest.The audio manager has 2 methods a PlaySound and PlayMusic method. These methods are able to be called in any other class to play a sound or music from that object.  It was implemented this way for simplicity and keeping the code cleaner within the game. it benefits our game by controlling sound instances and keeping overall organization with audio. 

Flowchart:

<img width="563" height="389" alt="AudioManagerCheckInDiagram" src="https://github.com/user-attachments/assets/d3b6f709-ffc0-4bd0-ab0c-eeb429eba66e" />


**Implementation 2 : Scene Manager**
By: Iris

Explanation:

Has basic scene switching functionality as a singleton, so any object can call scene changes when it's needed. This is necessary to be in a singleton because scene switching functionality inside an object that is inside the scene itself would be awkward. This script is also responsible for loading death replays, and carries the input data so it's not cleared between scene switches.

Pseudocode:

Class SceneManager

bool isReplay = false
bool inputRecording = List of Input Data

SetSceneByInt(int scene_num): Load scene by its index

SetSceneByName(string scene_name): Load scene by its name

ReloadScene(): Load the active scene

LoadReplayScene():
    Invert the replay state
    Get reference to inputReader object
    Set inputRecording to inputReader's recorded input data
    Reload the scene


**Implementation 3 : Game Manager**
By: Zach

Explanation:

The Game Manager similarly implements and inherits from the Singleton base, protecting and isolating the class as a singleton for all scenes. it houses a simple set of boolean values as references for the current game state (paused, menu, fail state), and a Timer variable from the attached DLL which acts as a loss condition for the player, it then contains two methods to be called by other scripts, OnOrbCollected which simply attaches a gameplay effect of increasing the remaining time to the orbs, and a PauseGame method, which as it would imply, pauses the game time. the reason behind it's implementation is to maintain an easy reference object for any and all gamestate related variables to be accessed through and manage tasks related to tracking the gamestate without populating levels with redundant copies.

Pseudocode:

class GameManager

bool gamePaused
bool gameOver
bool mainMenu
Timer timer
float timeRemaining

TimerRanOut(): kill player

OrbCollected(): up timer 10 seconds

PauseGame(): 
if (unpaused)
    pause 
else 
    unpause

--------------------------------------

**Command Design Pattern**

**Implementation 1 : Hat Command Pattern**
By: Ashley 

Explanation: 

My Command pattern was implemented by firstly creating a command interface called ICommand that stores both execute and undo methods. I then have a concrete method that inherits from the interface to give the execute and undo methods the toggle functionality. It then goes to the toggler which gets the game object and does the setting active of the gameobject. As its not just turning the hat on and off and its actually executing and undoing there is an invoker that stores the toggling input for and stores it into a stack for the commands.Lastly the HatCommander is the input to get the toggle  and execute the invoker commands. It was implemented this way because I felt with the basics down of the single hat some changes could be made to better to to stack the hats on the players head and be able to undo with the stack in future progress. It benefits our game by being fun, It is a funny idea we have for our GDW game and I wanted to add this concept into our platformer variation. 

UML:

<img width="518" height="314" alt="CommandDiagram" src="https://github.com/user-attachments/assets/fe1f2f54-7ec0-4e3c-95bb-6b19eafa0306" />


**Implementation 2 : Death Replay System**
By: Iris

Explanation:

The command pattern is used to record all the inputs the player makes. If they die, the inputs are replayed to show the player (the replay can be ended prematurely by pressing space). The command pattern was necessary for this because otherwise it would be significantly more complicated to save the player's inputs every frame. This code is also easily expandable for more complex characters by adding new inputs to InputRoot, which will then be saved to the array and played back with no additional effort.


Flowchart:

<img width="550" height="315" alt="image" src="https://github.com/user-attachments/assets/f33b7e25-1795-4aef-b2bf-c85ffabb1a80" />



**Implementation 3 : Button Remapping**
By: Zach

Explanation:

this command pattern implements an interface called ICommandPlus, which has a bare bones execute function that takes a gameobject as parameter, a series of control commands override the execute and get a playerMovement component from the gameObject where they execute the movement and jump functions when detecting input. the inputs are detected from the inputReader in the processData function, and when appropriate values are detected inputReader calls the specific commands. the key rebinder has a set of three functions to attach to UI buttons for rebinding each control, when called the they call the secondary Rebind function, passing the inputActions binding name and a call to get the key index, the rebind function then instances the inputActions object and disables the action temporarily. then unity performs its rebinding functions, some cleanup is performed because the functions don't automatically garbage collect.

Pseudocode:
Class Rebinding

InputActions inputActions
RebindOberation rebindOperation

LeftRebind
    Rebind(actionName = "PlayerAction/Walk", bindIndex = GetWalkIndex("PlayerAction/Walk", "negative")
    
    
RightRebind
    Rebind(actionName = "PlayerAction/Walk", bindIndex = GetWalkIndex("PlayerAction/Walk", "positive")
    
JumpRebind
    Rebind(actionName = "PlayerAction/Jump", bindIndex = GetJumpIndex("PlayerAction/Jump")

Rebind(actionName, bindIndex)
    if rebindOperation exists or binding index isn't valid
        return
.    
    action = find action using actionName
    disable action
.
    start rebinding for bindIndex
.
    when rebinding operation completes
        re-enable action
        dispose of operation
        null rebindingOperation
    when rebinding operation stops
        re-enable action
        dispose of operation
        null rebindingOperation
.
    start rebindingOperation

GetJumpIndex(actionName)
    action = find action using actionName
.
    for each binding in action's bindings 
        if it is not a composite
            return index
.
    return invalid index

GetWalkIndex(actionName, Direction)
    action = find action using actionName
    for each binding in action's bindings
        if it is not part of a composite
            return index by direction
.
    return invalid index

--------------------------------------

**Factory Pattern**

**Implementation 1 : Orb Factory**
By: Ashley 

Explanation:

My Factory pattern was implemented by first creating a product interface IOrb that has a method that takes in a sprite renderer (from the player sprite) and the coloured sprite that it will get changed into. Each coloured orb has a concrete product class that calls this method and passes in the corresponding coloured sprite. I then implemented an abstract factory “OrbFactory” which my concrete factories for each colour would inherit from to do the actual orb calling  Finally this factory is managed by an OrbCollision script thats attached to the player, it has an OnTriggerEnter2D method, depending on which coloured orb is collided with the orbfactory creates a new corresponding coloured orb factory which then is used to call ChangeOrb with the related sprite. After that the established orb called/changed too calls the Collect method which finally sets the player sprite to the correct colour. It was implemented this way for ease of change if there is additional function we wanted to add to each orb. It benefits our game as visually it is very fun and a similar aesthetic to our GDW games mechanic of picking up orbs and changing colour, it also gives us a lot of freedom and do some other cool things with the orbs for the final if we choose too.


UML:

<img width="555" height="243" alt="FactoryMethodUML" src="https://github.com/user-attachments/assets/dff38809-b32f-45f2-a8fc-1b6ce70061bb" />


**Implementation 2 : Power-Up Factory**
By: Iris

Explanation: 

PowerupFactory is designed to get references to the three powers on Start(). From there, any script that has a reference to PowerupFactory can call create power, and inputting the powerup and the position it should go to, it's created. PowerupFactory does this using a switch case, and an Enum to determine which powerups are valid inputs. This is useful for quickly populating a level with powerups (as it's used in-game), but the modularity this script gives also allows it to be used for other purposes, and can easily be adapted to fit more powerups.

UML:

<img width="356" height="244" alt="Screenshot_2026-10-29_153451" src="https://github.com/user-attachments/assets/e9dc1278-d84a-40f7-8a6f-833a63f7df34" />


**Implementation 3 : Enemy Factory**
By: Zach

Explanation:

The factory uses a concrete factory class which works through a simple, easily modular switch case implementation. it contains an enemy constructor which intakes a provided enemy type among the EnemyType enum, and a position Vector, then instantiates an enemy of the provided specifications, while there was consideration to separate the factories further and have the switch case call a create value from those, the idea was disregarded as it seemed obtuse and would result in more complexity when modifying the factory with new enemy types. this simpler modular design is far easier for team members to manage, and was chosen for overall readability above all else.

UML:

<img width="291" height="381" alt="image" src="https://github.com/user-attachments/assets/16aa9c9b-6deb-4b23-9f90-ce681bad3665" />


--------------------------------------

**Plugin/DLL**
UML:

<img width="316" height="175" alt="DLL_UML" src="https://github.com/user-attachments/assets/5159b7bf-f321-40bb-a60c-e91ad235e063" />

Flowchart:

<img width="377" height="234" alt="Screenshot 2026-10-29 154926" src="https://github.com/user-attachments/assets/d191befb-2ce8-4033-99d0-9c6569e233e0" />

Pseudocode:

Class Timer

float timeLeft
Action TimesUp

StartTimer(float time): Sets the time left to the input number.

TimeRanOut(): Triggers the TimesUp action to any scripts listening for this event.

RaiseTimer(int increase): Increases the time left by the amount specified. Returns the time left in case the object needs it.

ReduceTimer(int decrease): Decreases the time left by the amount specified, if this causes the time left to be 0, trigger the time left. Returns the time left in case the object needs it.

Explanation:
This DLL is built to be a generic timer that can be incorporated into any project that needs a timer. Since the timer reduction only triggers by a function that needs to be called, any object that uses this plugin can modify the timer at its discretion, leaving the attached object responsible for modifying the timer. This means ReduceTimer can be called in Update, like it is for this project. But also it can be set to reduce at whatever time is convenient for the project, which also means if pause functionality is required, that can be implemented by the implementing object. We felt that for this project the implementation of this DLL made sense to run our timer and possibly plan to use it even more in the final submission to possibly control powerups, enemies spawn, etc.

--------------------------------------
Resources used: 
https://unity.com/resources/design-patterns-solid-ebook
https://reactiveprogramming.io/blog/en/design-patterns/factory-method
https://github.com/PacktPublishing/Game-Development-Patterns-with-Unity-2021-Second-Edition
https://www.youtube.com/watch?v=3EGXrJRCWLg

All audio was either made with jsfxr or found on Freesound -> Creative Commons

AI Disclaimer:
AI was used to write the first pass of CharacterMovement, InputReader, and InputRoot. InputRoot was not modified. InputReader was enhanced with the addition of the recording and playback features, as well as the rebinding. CharacterMovement was enhanced to be compatible with the recording features, and was lightly modified to feel better for our game.
