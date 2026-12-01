/* Context class to hold all context relevant to a session.
 */

class Context {
  private Space current;
  private bool done = false;
  public int RoomsCompleted { get; private set; }
  private Inventory inventory = new Inventory(); 
  private Space[] rooms;
  
  public Context (Space node, Space[] rooms) {
      current = node;
      this.rooms = rooms;
  }

  //Getters and setters
  public Space GetCurrent() {
    return current;
  }

  public Inventory GetInventory() {
      return inventory;
  }

  public void IncrementRooms() {
      RoomsCompleted++;
  }

  //Transition between rooms
  public void Transition (string direction) {
    Space next = current.FollowEdge(direction);
    if (next==null) {
      Console.WriteLine("You are confused, and walk in a circle looking for '"+direction+"'. In the end you give up 😩");
    } else {
      Console.Clear();
      current.Goodbye();
      current = next;
      current.Welcome();
      }
    }


  
    public void PrintStickyNote()
    {
        Dictionary<Space, string> stickyNoteItems = new()
        {
            { rooms[3], "Go to work" },
            { rooms[1], "Fix the heating" },
            { rooms[2], "Mow the grass" },
            { rooms[6], "Go shopping" },
            { rooms[5], "Buy groceries" },
            { rooms[4], "Plan the work trip" },
            { rooms[0], "Eat dinner" }
        };
    
        int previousLeft = Console.CursorLeft;
        int previousTop = Console.CursorTop;
    
        int noteWidth = 25;
        int left = Math.Max(0, Console.WindowWidth - noteWidth - 2);
        int top = Math.Max(0, Console.WindowHeight - stickyNoteItems.Count - 6);
    
        string border = "+" + new string('-', noteWidth - 2) + "+";
    
        Console.SetCursorPosition(left, top);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(border);
    
        Console.SetCursorPosition(left, top + 1);
        Console.WriteLine("|       MY TO-DO LIST   |");
    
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
        PrintStickyNote();
        double completescore = inventory.CalculateScore();
        Console.WriteLine("Your total score is: " + Math.Round(completescore, 1));
        if (completescore<15.5) {
            Console.WriteLine("That means you are a CLIMATE FORERUNNER");
        } else if (completescore>20) {
            Console.WriteLine("That means you are an AVERAGE CONSUMER");
        } else {
            Console.WriteLine("That means you are CLIMATE CONSCIOUS");
        }

        double savedTons = Math.Round(inventory.CalculateSavedCO2(), 1);
        
        Console.WriteLine();
        Console.WriteLine("The amount of saved tons of CO2e pr year if a percentage of the danish population did as you:");
        Console.WriteLine($"If 100% did as you: {savedTons:N0} tons CO2e");
        Console.WriteLine($"If 50% did as you: {savedTons*0.5:N0} tons CO2e");
        Console.WriteLine($"If 20% did as you: {savedTons*0.20:N0} tons CO2e");
        Console.WriteLine();
        done = true;
    }

    
  
  public void MakeDone () {
    done = true;
  }
  
  public bool IsDone () {
    return done;
  }
}

