using Project.Classes.Abilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Project
{
    /// <summary>
    /// Allows player to create a new character
    /// </summary>
    public partial class CharacterCreation : Window
    {
        // initializes the window
        public CharacterCreation()
        {
            InitializeComponent();
        }

        // Event listeners
        // Checks if the requirements are met and creates a character
        private void Create_Click(object sender, RoutedEventArgs e)
        {
            int maxTotalPoints = 50;
            try
            {
                // Name Validation
                if (string.IsNullOrWhiteSpace(txtName.Text))
                    throw new ArgumentException("ERROR: Name cannot be empty");
                if (txtName.Text.Length > 10)
                    throw new ArgumentException("ERROR: Name cannot be longer than 10 letters");

                // Stat Validation
                if (!int.TryParse(txtAttack.Text, out int attack) || !(int.TryParse(txtDefense.Text, out int defense)) || !(int.TryParse(txtCrit.Text, out int crit)))
                    throw new ArgumentException("ERROR: All stats must be integers");

                // Total points validation
                if (attack + defense + crit > maxTotalPoints)
                    throw new ArgumentOutOfRangeException("ERROR: Max amount of point allowed is " + maxTotalPoints);

                // Ability validation
                IAbility ability = GetSelectedAbility();
                if (ability == null)
                    throw new ArgumentException("ERROR: Must select an ability");

                // Adding and saving the new character
                List<Classes.Character> characters = Classes.CharacterStorage.LoadCharacters("./Characters.txt");
                characters.Add(new Classes.Character(txtName.Text.Trim(), attack, defense, crit, ability));
                Classes.CharacterStorage.SaveCharacters(characters, "./Characters.txt");
                CharacterSelection window = new CharacterSelection();

                window.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // Goes back to Character selection on click
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            CharacterSelection window = new CharacterSelection();
            window.Show();
            this.Close();
        }

        // method, gets ability from string
        private IAbility GetSelectedAbility()
        {
            if (cmbAbility.SelectedItem is ComboBoxItem item)
            {
                switch (item.Content.ToString())
                {
                    case "Berserk":
                        return new Berserk();
                    case "HealingHand":
                        return new HealingHand();
                    case "ShieldBash":
                        return new ShieldBash();
                    case "MagicMissiles":
                        return new MagicMissiles();
                    case "PiercingShot":
                        return new PiercingShot();
                    default:
                        return null;
                }
            }
            return null;
        }
    }
}
