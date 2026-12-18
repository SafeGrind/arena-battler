using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes.Abilities
{
    //deals damage to the target equal to twice the user's defense.
    public class ShieldBash : IAbility
    {
        // Backing fields
        private string _name = "ShieldBash";
        private string _description = "Deal damage that is equal 2x your defense";
        private int _staminaCost = 3;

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
        //deals damage equal to twice the user's defense to the target if enough stamina
        public void Use(Character user, Character target)
        {
            if (!user.SpendStamina(StaminaCost)) return;
            target.TakeDamage(user.Defense * 2);
        }
    }
}
