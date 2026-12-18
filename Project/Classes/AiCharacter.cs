using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    // AI-controlled character class, inherits from Character
    public class AiCharacter : Character
    {
        // Constructor
        public AiCharacter(string name, int atk, int def, int crit, IAbility ability) : base(name, atk, def, crit, ability)
        {
        }
        // Chooses a random action: 0 = attack, 1 = block, 2 = ability
        public int ChooseAction()
        {
            Random rng = new Random();
            return rng.Next(0,3);
        }
        // uses the action according to the random num
        public void TakeTurn(Character target)
        {
            int action;
            // ensures the ai uses an action , he is able to use
            do
            {
                action = ChooseAction();
            } while (action == 2 && (CurrentStamina < CurrentAbility.StaminaCost));
            switch (action)
            {
                case 0:
                    DoAttack(target);
                    break;
                case 1:
                    Block();
                    break;
                case 2:
                    CurrentAbility.Use(this, target);
                    break;
            }
        }
    }
}
