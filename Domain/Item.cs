/* Item class for various interachtable items
*/

namespace Domain {
    public class Item {
        private string name;
        private string roomName = ""; //Saves choice by room
        private double pointValue; 
        private string itemMessage;
    
        //Constructor
        public Item (string name, double pointValue, string itemMessage) {
            this.name = name;
            this.pointValue = pointValue;
            this.itemMessage = itemMessage;
            
        }
        
        //Getters and setters 
        public string Name {
            get { return name; }
        }
    
        public double PointValue {
            get { return pointValue; }
        }
    
        public string ItemMessage {
            get { return itemMessage; }
        }

        public string RoomName {
            get { return roomName; }
             set { roomName = value; }
        }
    }
}