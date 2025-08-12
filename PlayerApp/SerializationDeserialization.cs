using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using System.Text.Json;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace PlayerApp
{
    public class SerializationDeserialization
    {
        public static void SerializeData(List<Player> player1)
        {
            string path = "SerialPath2.Json";
            string jsonstring2 = JsonConvert.SerializeObject(player1);
            File.WriteAllText(path, jsonstring2);
        }

        public static List<Player> DeserializeData()
        {
            List<Player> player2 = new List<Player>();
            string filename = "SerialPath2.Json";

            if (File.Exists(filename)) {
                string jsongstring = File.ReadAllText(filename);    
                player2 = JsonConvert.DeserializeObject<List<Player>>(jsongstring);
            }
            return player2;
        }
       

    }
}
