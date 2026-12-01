using Data;

namespace Domain {
    class World {
    Space entry;
    private Space[] rooms;
    
    
        public World() {
            Dictionary<string, RoomData> roomData = RoomLoader.LoadRooms();
            Space room = new Space("Værelse",roomData["Værelse"]);
            Space home = new Space("Hjem", roomData["Hjem"]);
            Space garden = new Space("Have", roomData["Have"]);
            Space driveway = new Space("Indkørsel", roomData["Indkørsel"]);
            Space workplace = new Space("Arbejde", roomData["Arbejde"]);
            Space supermarket = new Space("Supermarked", roomData["Supermarked"]);
            Space shopping = new Space("Butik", roomData["Butik"]);
        
            room.AddEdge("hjem", home);
            home.AddEdge("værelse", room);
            home.AddEdge("indkørsel", driveway);
            home.AddEdge("have", garden);
            garden.AddEdge("hjem", home);
            driveway.AddEdge("hjem", home);
            driveway.AddEdge("arbejde", workplace);
            driveway.AddEdge("supermarked", supermarket);
            driveway.AddEdge("butik", shopping);
            workplace.AddEdge("indkørsel", driveway);
            workplace.AddEdge("butik", shopping);
            workplace.AddEdge("supermarked", supermarket);
            shopping.AddEdge("indkørsel", driveway);
            shopping.AddEdge("supermarked", supermarket);
            supermarket.AddEdge("indkørsel", driveway);
            supermarket.AddEdge("butik", shopping);
        
            this.entry = room;
        
        // Store all rooms in the array
        rooms = new Space[]
        {
            room,
            home,
            garden,
            driveway,
            workplace,
            supermarket,
            shopping
        };
        
        }
    
        public Space GetEntry() {
            return entry;
        }
        
        public Space[] GetRooms() {
            return rooms;
        }
    }
}