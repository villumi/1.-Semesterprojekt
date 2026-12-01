
class World {
    Space entry;
    private Space[] rooms;

    public World () {
        Space room = new Space("Room");
        Space home = new Space("Home");
        Space garden = new Space("Garden");
        Space driveway = new Space("Driveway");
        Space workplace = new Space("Workplace");
        Space supermarket = new Space("Supermarket");
        Space shopping = new Space("Shopping");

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

        room.AddEdge("home", home);
        home.AddEdge("room", room);
        home.AddEdge("driveway", driveway);
        home.AddEdge("garden", garden);
        garden.AddEdge("home", home);
        driveway.AddEdge("home", home);
        driveway.AddEdge("workplace", workplace);
        driveway.AddEdge("supermarket", supermarket);
        driveway.AddEdge("shopping", shopping);
        workplace.AddEdge("driveway", driveway);
        workplace.AddEdge("shopping", shopping);
        workplace.AddEdge("supermarket", supermarket);
        shopping.AddEdge("driveway", driveway);
        shopping.AddEdge("supermarket", supermarket);
        supermarket.AddEdge("driveway", driveway);
        supermarket.AddEdge("shopping", shopping);

        entry = room;
    }

    public Space GetEntry() {
        return entry;
    }

    public Space[] GetRooms() {
        return rooms;
    }
}
