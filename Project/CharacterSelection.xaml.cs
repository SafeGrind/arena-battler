using Project.Classes;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// allows the player to choose, create or delete characters
    /// </summary>
    public partial class CharacterSelection : Window
    {
        // selected button and character
        private Character _selectedCharacter;
        private Button _selectedButton;

        private List<Character> characters;
        
        // initialized the window
        public CharacterSelection()
        {
            InitializeComponent();
            LoadCharacters();
        }
        // Event Handlers
        // selects character on click
        private void Character_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button btn = sender as Button;
                Character character = (Character)btn.Tag;

                // reset the previous selected buttons
                if (_selectedButton != null)
                {
                    _selectedButton.Background = Brushes.LightGray;
                }

                _selectedButton = btn;
                _selectedCharacter = character;
                _selectedButton.Background = Brushes.LightBlue;

                Player.SelectedCharacter = character;

                UpdateDetails();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        // changes window to the create screen
        private void Create_Click(object sender, RoutedEventArgs e)
        {
            CharacterCreation window = new CharacterCreation();
            window.Show();
            this.Close();
        }

        // Deletes the selected character
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_selectedCharacter == null)
                    throw new ArgumentException("ERROR: Must select a character before deleting");

                // removes from list
                characters.Remove(_selectedCharacter);

                // removes from file
                StreamWriter sw = new StreamWriter("./Characters.txt");
                foreach (Character character in characters)
                {
                    sw.WriteLine($"{character.Name},{character.Attack},{character.Defense},{character.CritChance},{character.CurrentAbility.Name}");
                }
                sw.Close();

                // unselect everything after removal
                Player.SelectedCharacter = null;

                _selectedCharacter = null;
                _selectedButton = null;

                LoadCharacters();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // goes back to main screen
        private void Back_Click(object sender, RoutedEventArgs e)
        {
            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }

        // methods
        // visually load the character from the file
        private void LoadCharacters()
        {
            // clears the previous characters (on deletion)
            pnlCharacters.Children.Clear();

            characters = CharacterStorage.LoadCharacters("./Characters.txt");
            foreach (Character character in characters)
            {
                // hitbox
                Button btn = new Button
                {
                    Content = character.Name,
                    Width = 250,
                    Height = 250,
                    Tag = character
                };
                // alignment
                StackPanel sp = new StackPanel
                {
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                // visual
                Image img = new Image
                {
                    Source = new BitmapImage(new Uri($"Images/{character.Name}.png", UriKind.Relative)),
                    MaxWidth = 150,
                    MaxHeight = 150,
                };
                // name
                TextBlock tb = new TextBlock
                {
                    Text = character.Name,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    FontSize = 50,
                };
                sp.Children.Add(img);
                sp.Children.Add(tb);
                btn.Content = sp;

                btn.Click += Character_Click;
                pnlCharacters.Children.Add(btn);
                

            }
        }
        // visually updates the stats of the selected character
        private void UpdateDetails()
        {
            txtName.Text = _selectedCharacter.Name;
            imgProfile.Source = new BitmapImage(new Uri($"Images/{_selectedCharacter.Name}.png", UriKind.Relative));
            txtHp.Text = "HP\t\t\t" + _selectedCharacter.MaxHp;
            txtDefense.Text = "DEFENSE\t\t\t" + _selectedCharacter.Defense;
            txtAttack.Text = "ATTACK\t\t\t" + _selectedCharacter.Attack;
            txtCritChance.Text = "Crit Chance\t\t" + _selectedCharacter.CritChance;
            txtAbility.Text = "ABILITY - " + _selectedCharacter.CurrentAbility.Name;
            txtAbilityDescription.Text = _selectedCharacter.CurrentAbility.Description;
        }
    }
}
