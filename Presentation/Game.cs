/* Main class for launching the game
 */

using Domain;
 
namespace Presentation {
    class Game {
    static World    world    = new World();
    static Context context = new Context(world.GetEntry(), world.GetRooms());
    
    static void Main (string[] args) {
        Console.Clear();
        Console.WriteLine("Velkommen til Klima GO-GETTERS!");
        Console.WriteLine("Her er kommandoerne:");
        Console.WriteLine(" - luk  Lukker for programmet");
        Console.WriteLine(" - gå 'rum navn'  Følger en udgang");
        Console.WriteLine(" - 1, 2, 3   For at tage et valg");
        Console.WriteLine(" - hjælp     Viser denne besked");
        Console.WriteLine("");
        Console.WriteLine("Tryk 'Enter' for at forsætte");
        while (true){
            Console.ReadLine();
            break;
        }
        context.GetCurrent().Welcome();
        context.PrintStickyNote();
        
        while (context.IsDone()==false) {
        Console.Write("> ");
        string? line = Console.ReadLine();
        if (line==null) continue;
        line=line.ToLower();
        // parse line
        string[] elements = line.Split(" ");
        string command = elements[0];
        string[] parameters = GetParameters(elements);
        if(int.TryParse(command, out int choice)) {
            Item? chosen = context.GetCurrent().FindItem(choice);
            if(chosen!=null)
            {
                if (context.GetCurrent().HaveCompleted) {
                    Console.WriteLine("Der er ikke flere valg i dette rum");
                    } else 
                    {
                        
                    Console.Clear();
                    chosen.roomName = context.GetCurrent().GetName();
                    context.GetInventory().AddItemToInventory(chosen);
                    Console.WriteLine("Du valgte '" + chosen.Name + "'");
                    context.GetCurrent().Complete(chosen);
                    context.IncrementRooms();
                    context.PrintStickyNote();
                    //Checks if rooms completed is equal to total rooms
                    if (context.RoomsCompleted == Space.TotalRooms) {
                        //Calls the gamecomplete method
                        context.GameComplete();
                    }
                }
            }
            else
            {
                Console.WriteLine("Dette er ikke en mulighed?");
            }
        } else {
        switch (command) {
            case "luk":
            context.MakeDone();
            break;
            case "gå":
            if (context.GetCurrent().HaveCompleted) {
                if (parameters.Length!=1) {
                    Console.WriteLine("Jeg ved vist ikke, hvor det er 🤔");
                    break; //Changed a return to a break (return closed the game)
                }
                try {
                    context.Transition(parameters[0]);
                    context.PrintStickyNote();
                } catch (KeyNotFoundException) {
                    Console.WriteLine("Du kan ikke gå der.");
                }
            } else {
                Console.WriteLine("Du har ikke færdiggjort rummet endnu");
            }
            break;
            case "hjælp":
                Console.WriteLine("Her er kommandoerne:");
                Console.WriteLine(" - luk  Lukker for programmet");
                Console.WriteLine(" - gå 'rum navn'  Følger en udgang");
                Console.WriteLine(" - 1, 2, 3   For at tage et valg");
                Console.WriteLine(" - hjælp     Viser denne besked");
            break;
            default:
            Console.WriteLine("Hovsa, jeg forstår ikke '"+command+"' 😕");
            break;
        }
        }
        }
    
        //Console.WriteLine("Game Over 😥");
    }
    
    private static string[] GetParameters (string[] input) {
        string[] output = new string[input.Length-1];
        for (int i=0 ; i<output.Length ; i++) {
        output[i] = input[i+1];
        }
        return output;
    }
    }
}