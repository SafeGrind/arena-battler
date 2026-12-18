using Project.Classes.Abilities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    // Handles saving and loading characters to/from a text file
    public static class CharacterStorage
    {
        // Saves a list of characters to a file
        public static void SaveCharacters(List<Character> characters, string filePath)
        {
            StreamWriter sw = new StreamWriter(filePath);
            foreach (Character character in characters)
            {
                sw.WriteLine($"{character.Name},{character.Attack},{character.Defense},{character.CritChance},{character.CurrentAbility.Name}");
            }
            sw.Close();
        }
        // Loads characters from a file and returns as a list
        public static List<Character> LoadCharacters(string filePath)
        {
            try
            {
                List<Character> characters = new List<Character>();
                foreach (string line in File.ReadAllLines(filePath))
                {
                    // split each line into parts
                    string[] parts = line.Split(",");

                    // find ability from string
                    IAbility ability;
                    switch (parts[4])
                    {
                        case "Berserk":
                            ability = new Berserk();
                            break;
                        case "HealingHand":
                            ability = new HealingHand();
                            break;
                        case "ShieldBash":
                            ability = new ShieldBash();
                            break;
                        case "MagicMissiles":
                            ability = new MagicMissiles();
                            break;
                        case "PiercingShot":
                            ability = new PiercingShot();
                            break;
                        default:
                            throw new ArgumentException("ERROR: Must have a valid ability.");
                    }

                    // creates character
                    Character character = new Character(parts[0], StringToInt(parts[1]), StringToInt(parts[2]), StringToInt(parts[3]), ability);
                    characters.Add(character);           
                }
                return characters;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        // helper method turn strings into ints
        private static int StringToInt(string str)
        {
            if (int.TryParse(str, out int result))
                return result;
            throw new ArgumentException("ERROR: Stats must be integers");
        }
    }
}
