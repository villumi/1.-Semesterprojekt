# 1.-Semesterprojekt
Læringsspil baseret på World of Zuul

## Program specifikation

Spilleren starter i sit hjem, herfra bevæger spilleren sig igennem en dagligdag ved at gå fra lokation til lokation. Ved hver given lokation bliver spilleren præsenteret med et valg, hvert valg har en effekt på spillerens klimaaftryk. Spilleren bliver informeret om denne effekt efter hvert valg. Bevægelse og valg foregår via skriftligt kommando input. Programmet læser spillerens kommandoer og holder styr på hvilke valg spilleren har taget, samt hvor de har været. Når alle valg er taget, slutter spillet og spilleren for at vide hvad deres endelige score er.

### UML Diagram



```mermaid
classDiagram
    namespace Presentation {
        class Game {
            -World world$
            -Context context$-Main(string[] args)$ void
            -GetParameters(string[] input)$ string[]
        }
    }

    namespace Domain {
        class World {
            -Space entry
            -Space[] rooms
            +World()
            +GetEntry() Space
            +GetRooms() Space[]
        }

        class Context {
            -Space current
            -bool done
            +int RoomsCompleted
            -Inventory inventory
            -Space[] rooms
            +Context(Space node, Space[] rooms)
            +Transition(string direction) void
            +RoomComplete(Item chosen) void
            +PrintStickyNote() void
            +GameComplete() void
            +GetCurrent() Space
            +GetInventory() Inventory
            +MakeDone() void
            +IsDone() bool
            +IncrementRooms() void
        }

        class Node {
            #string name
            #Dictionary~string, Node~ edges
            +Node(string name)
            +GetName() string
            +AddEdge(string name, Node node) void
            +FollowEdge(string direction) Node
        }

        class Space {
            -bool haveVisited
            +bool HaveCompleted
            -List~Item~ items
            +IReadOnlyCollection~Item~ Items
            -string roomMessage
            +Space(string name, RoomData data)
            +Welcome() void
            +Complete(Item choice) void
            +AddItem(Item item) void
            +FollowEdge(string direction) Space
            +GetHaveVisited() bool
            +FindItem(string name) Item
            +FindItem(int number) Item
        }

        class Inventory {
            -List~Item~ items
            +Inventory()
            +AddItemToInventory(Item item) void
            +GetItems() void
            +CalculateScore() double
            +CalculateSavedCO2() double
        }

        class Item {
            -string name
            -string roomName
            -double pointValue
            -string itemMessage
            +string Name
            +double PointValue
            +string ItemMessage
            +string RoomName
            +Item(string name, double pointValue, string itemMessage)
        }
    }

    namespace Data {
        class RoomLoader {
            +LoadRooms()$ Dictionary~string, RoomData~
        }

        class RoomData {
            +string roomMessage
            +List~ItemData~ items
        }

        class ItemData {
            +string option
            +double pointValue
            +string itemMessage
        }
    }

    Node <|-- Space
    Game --> World
    Game --> Context
    Game --> Space
    Game --> Item
    World --> Space
    World --> RoomLoader
    World --> RoomData
    Context --> Space
    Context --> Inventory
    Context --> Item
    Space --> Item
    Space --> RoomData
    Space --> ItemData
    Inventory --> Item
    RoomLoader --> RoomData
    RoomData --> ItemData
```

