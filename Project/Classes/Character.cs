using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Classes
{
    // Represents a playable or AI character with stats, abilities, and combat actions
    public class Character
    {
        // Backing fields
        // Character's statistics
        private string _name;
        private int _maxHp = 100;
        private int _currentHp = 100;
        private int _attack;
        private int _defense;
        private int _critChance;
        private int _maxStamina = 6;
        private int _currentStamina = 0;
        private IAbility _currentAbility;
        private Random rng = new Random();

        // Total stats count, includes only attack defense and crit chance
        private int _totalStatPoints;

        // Variable to check if the other character is blocking during the attack
        private bool isBlocking = false;

        private int maxStatPoints = 50;

        // properties
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int MaxHp
        {
            get { return _maxHp; }
            private set { _maxHp = value; }
        }
        public int CurrentHp
        {
            get { return _currentHp; }
            set 
            { 
                if (value < 0 || value > MaxHp )
                    throw  new ArgumentOutOfRangeException($"ERROR: current hp cannot be negative or above {MaxHp}");
                _currentHp = value;
            }
        }
        public int Attack
        {
            get { return _attack; }
            set 
            { 
                if (value < 0)
                    throw new ArgumentOutOfRangeException("ERROR: Attack must be a positive number");
                _attack = value; 
            }
        }
        public int Defense
        {
            get { return _defense; }
            set 
            { 
                if (value < 0)
                    throw new ArgumentOutOfRangeException("ERROR: Defense must be a positive number");
                _defense = value; 
            }
        }
        public int CritChance
        {
            get { return _critChance; }
            set 
            { 
                if (value < 0)
                    throw new ArgumentOutOfRangeException("ERROR: Crit Chance must be a positive number");
                _critChance = value; 
            }
        }
        public int TotalStatPoints
        {
            get { return _totalStatPoints; }
            private set 
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("ERROR: Crit Chance must be a positive number");
                _totalStatPoints = value; 
            }
        }
        public int MaxStamina
        {
            get { return _maxStamina; }
            private set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException("ERROR: Max stamina must be a positive number");
                _maxStamina = value;
            }
        }
        public int CurrentStamina
        {
            get { return _currentStamina; }
            private set
            {
                if (value > MaxStamina || value < 0)
                    throw new ArgumentOutOfRangeException($"ERROR: Current stamina must be a positive number below {MaxStamina}");
                _currentStamina = value;
            }
        }
        public IAbility CurrentAbility
        {
            get { return _currentAbility; }
            set 
            { 
                if (value == null)
                    throw new ArgumentNullException("ERROR: Ability cannot be null.");
                _currentAbility = value; 
            }
        }

        // constructor
        public Character(string name, int atk, int def, int crit, IAbility ability)
        {
            Name = name;
            Attack = atk;
            Defense = def;
            CritChance = crit;
            CurrentAbility = ability;

            if (!EnoughStats())
            {
                throw new ArgumentException($"ERROR: Went over the stat limit of {maxStatPoints}");
            }
        }


        // Attack another character, calculates crit and damage
        public void DoAttack(Character target)
        {
            
            bool crit = rng.Next(100) <= CritChance;
            int damage = Math.Max(1, Attack - Defense);
            if (crit)
                damage *= 2;

            target.TakeDamage(damage);
            GainStamina();
        }
        // Sets character to blocking, reduces next damage by half
        public void Block()
        {
            isBlocking = true;
            GainStamina();
        }
        // Receives damage, reduces by half if blocking
        public void TakeDamage(int dmg)
        {
            if (isBlocking)
            {
                dmg /= 2;
                isBlocking = false;
            }
            CurrentHp = Math.Max(0, CurrentHp-dmg);
        }
        // Calculates total stats
        public void CalculateStats()
        {
            TotalStatPoints = Defense + Attack + CritChance;
        }
        // Checks if the character has the right amount of stats
        public bool EnoughStats()
        {
            CalculateStats();
            if (TotalStatPoints > maxStatPoints)
                return false;
            return true;
        }
        // Gains Stamina
        public void GainStamina()
        {
            CurrentStamina = Math.Min(MaxStamina, CurrentStamina + 1);
        }
        // Spends stamina, true if enough
        public bool SpendStamina(int cost)
        {
            if (CurrentStamina >= cost)
            {
                CurrentStamina -= cost;
                return true;
            }
            return false;
        }
    }
}
