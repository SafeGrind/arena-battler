using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Project.Classes.Abilities
{
    // deals damage equal to the user's attack, ignoring the target's defense.
    public class PiercingShot : IAbility 
    {
        // Backing fields
        private string _name = "PiercingShot";
        private string _description = "Attack the enemy while ignoring his defense";
        private int _staminaCost = 4;

        // Properties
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
        // deals damage equal to user's attack while ignoring target's defense
        public void Use(Character user, Character target)
        {
            if (!user.SpendStamina(StaminaCost)) return;
            target.TakeDamage(user.Attack); // does Damage ignoring defense
        }
    }
}
