using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes.Abilities
{
    // HealingHand ability: heals the user by a fixed amount of HP.
    public class HealingHand : IAbility
    {
        // Backing fields
        private static int healAmount = 20;

        private string _name = "HealingHand";
        private string _description = $"Heal yourself for {healAmount}";
        private int _staminaCost = 5;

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
        // heals the user by healAmount if they have enough stamina.
        public void Use(Character user, Character target)
        {
            if (!user.SpendStamina(StaminaCost)) return;
            user.CurrentHp += healAmount; 
        }
    }
}
