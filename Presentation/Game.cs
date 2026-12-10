/* Main class for launching the game
 */

using Domain;
 
namespace Presentation {
    class Game {
    static World world = new World(); //Static world belonging to the class game
    static Context context = new Context(world.GetEntry(), world.GetRooms()); //creating the context for the game
    
    static void Main (string[] args) {
        Console.InputEncoding = System.Text.Encoding.UTF8; //Makes sure that text encoding follows UTF8
        Console.OutputEncoding = System.Text.Encoding.UTF8; //Makes sure that text encoding follows UTF8

        //Game introduction
        Console.Clear();
        Console.WriteLine("Velkommen til Klima GO-GETTERS!");
        Console.WriteLine("Her er kommandoerne:");
        Console.WriteLine(" - luk  Lukker for programmet");
        Console.WriteLine(" - gå 'rum navn'  Følger en udgang");
        Console.WriteLine(" - 1, 2, 3   For at tage et valg");
        Console.WriteLine(" - hjælp     Viser denne besked");
        Console.WriteLine("");
        Console.WriteLine("Tryk 'Enter' for at fortsætte");

        //Waits for player to input "Enter" to start the game and confirming having read the guidelines
        while (true) {
            string? input = Console.ReadLine();
            if (input == null) return;
            if (input == "") break;

            Console.WriteLine("Tryk 'Enter' for at fortsætte");
        }
        
        //Displays welcome message of current room and prints To-do list
        context.GetCurrent().Welcome();
        context.PrintStickyNote();

        //Gameloop, the loop continues as long as the game has not been marked as done
        while (context.IsDone()==false) {
            Console.Write("> ");
            string? line = Console.ReadLine();
            if (line == null) break;
            line=line.Trim().ToLower();
            
            //Parsing input
            string[] elements = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            if (elements.Length == 0) continue;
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
                        Console.WriteLine("Du valgte '" + chosen.Name + "'");
                        context.RoomComplete(chosen);   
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
                        break; 
                    }
                    try {
                        context.Transition(parameters[0]);
                        context.PrintStickyNote();
                    } catch (KeyNotFoundException) { //Should be moved into domain
                        Console.WriteLine("Du kan ikke gå derhen");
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