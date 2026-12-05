/* Space class for modeling spaces (rooms, caves, ...)
 */
 using Data;

 namespace Domain {
    class Space : Node
    {
        private bool haveVisited; //Tracks whether a space has been visited
        public bool HaveCompleted {get; private set;} //HaveCompleted tracks whether the player has made a choice in a space
        private List<Item> items = new List<Item>(); //Attribute to contain all items in any given space
        public IReadOnlyCollection<Item> Items => items; //A list of items that can only be read
        private string roomMessage; //Message for each room

        //Constructor
        public Space(string name, RoomData data) : base(name)
        {
            roomMessage = data.roomMessage;
        
            foreach (ItemData item in data.items)
            {
                AddItem(new Item(item.option, item.pointValue, item.itemMessage));
            }
            
        }

        //Welcome method
        public void Welcome () {
            Console.WriteLine("Du er nu ved: "+name);
            if (!haveVisited)
            {
                Console.WriteLine(roomMessage);
                Console.WriteLine();
                //prints all options/items in a given room
                int itemcounter = 1;
                foreach (Item option in items)
                {
                    Console.WriteLine(itemcounter + ". " + option.Name);
                    itemcounter++;
                }
                haveVisited = true;
            } else {
                Console.WriteLine("- Dette rum er allerede blevet besøgt og der er intet tilbage at se");
                Console.WriteLine();
                Console.WriteLine("Mulige udgange er:");
                foreach (String exit in edges.Keys) { //Has access to edges.Keys as space is a child class of node
                    Console.WriteLine(" - "+exit);
                    }
                }
        }
        
        //Method to complete a room
        public void Complete (Item choice) {
            if (!HaveCompleted){ //Guard so a room can only be completed once
                HaveCompleted = true;
                //Check if pointvalue is zero, negative or positive (Currently no positive values)
                if (choice.PointValue > 0) {
                     Console.WriteLine("Dit valg forøgede din udledning med "+choice.PointValue+" kg CO\u2082e");
                }
                if (choice.PointValue == 0) {
                Console.WriteLine("Dit valg sparede "+choice.PointValue+" kg CO\u2082e");
                }
                if (choice.PointValue < 0) {
                    Console.WriteLine("Dit valg sparede "+-choice.PointValue+" kg CO\u2082e");
                }
                Console.WriteLine(choice.ItemMessage);
                Console.WriteLine("Mulige udgange er:");
                foreach (String exit in edges.Keys) { //Has access to edges.Keys as space is a child class of node
                Console.WriteLine(" - "+exit);
                }
            }
        }
    

        //Mehtod for adding an item to inventory/items
        public void AddItem (Item item) {
            items.Add(item);
        }
        
        //Method for following edge/changing position
        public override Space FollowEdge (string direction) {
            return (Space) (base.FollowEdge(direction));
        }
    
        //getters
        public bool GetHaveVisited() {
            return haveVisited;
        }
    
        //returns a specific item given its name
        public Item? FindItem(string name) { 
            foreach (Item item in items) {
                if (item.Name == name) {
                    return item;
                }
            }
            return null;
        }

        //Returns a specific item given its position in the list
        public Item? FindItem(int number)
        {
            if (number < 1 || number > items.Count)
                return null;
            return items[number - 1];
        }
    }
 }