using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    // tracks selected character, wins and losses
    public static class Player
    {
        // Backing Fields
        private static Character _selectedCharacter;
        private static int wins = 0;
        private static int losses = 0;
        // Properties
        public static Character SelectedCharacter 
        { 
            get { return _selectedCharacter; } 
            set { _selectedCharacter = value; }
        }

        public static int Losses { get => losses; 
            set 
            {
                if (value < 0)
                    throw new ArgumentException("ERROR: Losses cannot be negative");
                losses = value; 
            } 
        }
        public static int Wins
        {
            get => wins;
            set
            {
                if (value < 0)
                    throw new ArgumentException("ERROR: Wins cannot be negative");
                wins = value;
            }
        }
    }
}
