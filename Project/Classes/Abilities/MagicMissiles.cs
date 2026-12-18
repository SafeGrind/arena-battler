using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes.Abilities
{
    // performs two consecutive attacks on the target.
    internal class MagicMissiles : IAbility
    {
        // Backing fields
        private string _name = "MagicMissiles";
        private string _description = "Hit the enemy with your attack twice";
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
        // performs two attacks on the target if enough stamina
        public void Use(Character user, Character target)
        {
            if (!user.SpendStamina(StaminaCost)) return;
            user.DoAttack(target);
            user.DoAttack(target);
        }
    }
}
