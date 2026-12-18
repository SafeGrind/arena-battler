using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes.Abilities
{
    // Berserk ability: doubles the user's attack but sets defense to 0 (permanent)
    public class Berserk : IAbility
    {
        // backing fields
        private string _name = "Berserk";
        private string _description = "Double your attack, lose your defense (permanent)";
        private int _staminaCost = 3;
        
        // properties
        public string Name
        {
            get { return _name; }
        }
        public string Description
        {
            get { return _description; }
        }
        public int StaminaCost
        {
            get { return _staminaCost; }
        }
        // sets user's attack to double at the cost of defense
        public void Use(Character user, Character target)
        {
            if (!user.SpendStamina(StaminaCost)) return;
            user.Attack *= 2;
            user.Defense = 0;
        }
    }
}
