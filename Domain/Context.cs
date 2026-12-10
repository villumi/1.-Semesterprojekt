/* Context class to hold all context relevant to a session.
 */

namespace Domain {
    class Context {
        private Space current; //Tracks the space the player is currently in
        private bool done = false; //Tracks whether the game is done
        public int RoomsCompleted { get; private set; } //Amount of rooms completed
        private Inventory inventory = new Inventory(); //Players inventory, for tracking player choices
        private Space[] rooms; 
    
        //Constructor
        public Context (Space node, Space[] rooms) {
            current = node;
            this.rooms = rooms;
        }
        
        //Transition between rooms
        public void Transition (string direction) {
            Space next = current.FollowEdge(direction);
            if (next==null) {
                Console.WriteLine("Du er forvirret og går rundt i en cirkel, mens du leder efter '"+direction+"'. Til sidst giver du op. 😩");
            } else {
                Console.Clear();
                current = next;
                current.Welcome();
                }
            }
    
            //Method for completing a room and changing all that needs to be changed in context
            public void RoomComplete(Item chosen) {
                chosen.RoomName = GetCurrent().GetName();
                GetInventory().AddItemToInventory(chosen);
                GetCurrent().Complete(chosen);
                IncrementRooms();
                PrintStickyNote();
                if (RoomsCompleted == rooms.Length) {
                    //Calls the gamecomplete method
                    GameComplete();
                }
            }
        

            //Method for printing sticky note containing to-do list
            public void PrintStickyNote()
            {
                Dictionary<Space, string> stickyNoteItems = new()
                {
                    { rooms[3], "Køb bil" },
                    { rooms[1], "Fiks varmen" },
                    { rooms[2], "Slå græsset" },
                    { rooms[6], "Køb tøj" },
                    { rooms[5], "Køb madvarer" },
                    { rooms[4], "Planlæg rejse" },
                    { rooms[0], "Spis frokost" }
                };
            
                int previousLeft = Console.CursorLeft;
                int previousTop = Console.CursorTop;
            
                int noteWidth = 24;
                int left = Math.Max(0, Console.WindowWidth - noteWidth - 2);
                int top = Math.Max(0, Console.WindowHeight - stickyNoteItems.Count - 6);
            
                string border = "+" + new string('-', noteWidth - 2) + "+";
            
                Console.SetCursorPosition(left, top);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(border);
            
                Console.SetCursorPosition(left, top + 1);
                Console.WriteLine("|    MIN TO-DO LIST    |");
            
                Console.SetCursorPosition(left, top + 2);
                Console.WriteLine(border);
            
                Console.ForegroundColor = ConsoleColor.White;
            
                int i = 0;
            
                foreach (var item in stickyNoteItems)
                {
                    Console.SetCursorPosition(left, top + 3 + i);
            
                    string task = item.Value;
                    
                    if (item.Key.HaveCompleted)
                    {
                        task = "\u001b[9m" + task + "\u001b[29m";
                        Console.WriteLine($"| {task,-30}|");
                    }
                    else 
                    {
                        Console.WriteLine($"| {task,-21}|");
                    }
        
                    i++;
                }
            
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.SetCursorPosition(left, top + 3 + stickyNoteItems.Count);
                Console.WriteLine(border);
            
                Console.ResetColor();
            
                Console.SetCursorPosition(previousLeft, previousTop);
            }
        
        
            //Method to call when all rooms are completed
            public void GameComplete () {
                Console.WriteLine("\nTryk Enter for at se dit resultat");
                Console.ReadLine();
                Console.Clear();
                double completescore = inventory.CalculateScore();
                Console.Clear();
                PrintStickyNote();
                Console.WriteLine("Du udledte i dag: " + Math.Round(completescore, 1) + "kg CO\u2082e." + "Gennemsnitsdanskeren udleder omkring 23.3kg CO\u2082e");
                Console.WriteLine();
                if (completescore<15.5) {
                    Console.WriteLine("Det betyder du er en klima forløber");
                } else if (completescore>20) {
                    Console.WriteLine("Det betyder at du er en gennemsnitlig forbruger");
                } else {
                    Console.WriteLine("Det betyder at du er klimabevidst");
                }

                Console.WriteLine();
                Console.WriteLine("Kategorierne er som følger:");
                Console.WriteLine("Klimaforløber: Folk som udleder mellem 0 og 15.5 kg CO\u2082e");
                Console.WriteLine("Klimabevidst: Folk som udleder mellem 15.5 og 20 kg CO\u2082e");
                Console.WriteLine("Gennemsnitlig forbruger: Folk som udleder mere end 20 kg CO\u2082e");
    
                //How much a Co2e could have been saved if a percentage of the population acted like the player
                double savedTons = Math.Round(inventory.CalculateSavedCO2(), 1);
                
                Console.WriteLine();
                Console.WriteLine("Mængden af sparede tons CO\u2082e om året, hvis en procentdel af den danske befolkning gjorde som dig:");
                Console.WriteLine($"Hvis 100% gjorde som dig: {savedTons:N0} tons CO\u2082e");
                Console.WriteLine($"Hvis 50% gjorde som dig: {savedTons*0.5:N0} tons CO\u2082e");
                Console.WriteLine($"Hvis 20% gjorde som dig: {savedTons*0.20:N0} tons CO\u2082e");
                Console.WriteLine();
                Console.WriteLine("En opsummering af dine valg:");
                inventory.PrintItems();
                Console.WriteLine();
                done = true;
            }
        
            //Getters and setters
            public Space GetCurrent() {
                return current;
            }
            
            public Inventory GetInventory() {
                return inventory;
            }    
            
            public void MakeDone () {
                done = true;
            }
            
            public bool IsDone () {
                return done;
            }
        
        //Method for incrementing rooms
        public void IncrementRooms() {
            RoomsCompleted++;
        }
    }
}
