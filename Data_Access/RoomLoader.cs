using System.Text.Json;

namespace Data {
  public class RoomLoader {

      //Method for loading the rooms from the JSON file into a dictionary
      public static Dictionary<string, RoomData> LoadRooms()
          {
              //gets the path to the rooms.json file
              string path = Path.Combine(AppContext.BaseDirectory, "Data_Access", "rooms.json");

              //String containing the json file as text
              string json = File.ReadAllText(path);
              
              // Convert (deserialize) the JSON string into a Dictionary of RoomData objects.
              Dictionary<string, RoomData> rooms =
                  JsonSerializer.Deserialize<Dictionary<string, RoomData>>(json, 
                      new JsonSerializerOptions
                      {
                          PropertyNameCaseInsensitive = true
                      }
                  )!;
      
              return rooms;
          } 
  }
}