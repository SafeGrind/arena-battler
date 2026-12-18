using Project.Classes;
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
    /// handle player vs ai battle
    /// </summary>
    public partial class Battle : Window
    {
        // Backing Fields
        private Character playerChar;
        private AiCharacter aiChar;
        private Random rng = new Random();
        private const int MaxHpBarWidth = 750;
        // Initialized the window
        public Battle()
        {
            InitializeComponent();
            InitializeBattle();
        }
        // Initializes the player and ai stats and ui
        private void InitializeBattle()
        {
            // make a copy of the player so stats don't save
            Character selected = Player.SelectedCharacter;
            playerChar = new Character(selected.Name, selected.Attack, selected.Defense, selected.CritChance, selected.CurrentAbility);

            // choose a random ai character
            List<Character> allCharacters = CharacterStorage.LoadCharacters("../../../CharacterStorage.txt");
            Character aiChoice = allCharacters[rng.Next(allCharacters.Count())];
            aiChar = new AiCharacter(aiChoice.Name, aiChoice.Attack, aiChoice.Defense, aiChoice.CritChance, aiChoice.CurrentAbility);

            updateUI();
        }

        // initializes the ui for both of the characters
        private void updateUI()
        {
            // names
            txtPlayer.Text = playerChar.Name;
            txtAi.Text = aiChar.Name;

            // profiles
            imgPlayer.Source = new BitmapImage(new Uri($"Images/{playerChar.Name}.png", UriKind.Relative));
            imgAi.Source = new BitmapImage(new Uri($"Images/{aiChar.Name}.png", UriKind.Relative));

            // health values
            txtPlayerHp.Text = $"{playerChar.CurrentHp}/{playerChar.MaxHp}";
            txtAiHp.Text = $"{aiChar.CurrentHp}/{aiChar.MaxHp}";

            // classes
            txtPlayerClass.Text = $"Class: {playerChar.CurrentAbility.Name}";
            txtAiClass.Text = $"Class: {aiChar.CurrentAbility.Name}";

            // health bars
            brdPlayerHp.Width = MaxHpBarWidth * playerChar.CurrentHp / playerChar.MaxHp;
            brdAiHp.Width = MaxHpBarWidth * aiChar.CurrentHp /aiChar.MaxHp;

            // stamina bars
            pnlPlayerStamina.Children.Clear();
            for (int i = 0; i < playerChar.CurrentStamina; i++)
            {
                Border b = new Border
                {
                    Background = Brushes.Yellow,
                    Width = 100,
                    Height = 20,
                    Margin = new Thickness(2, 0, 2, 0)
                };
                pnlPlayerStamina.Children.Add(b);
            }
            pnlAiStamina.Children.Clear();
            for (int i = 0; i < aiChar.CurrentStamina; i++)
            {
                Border b = new Border
                {
                    Background = Brushes.Yellow,
                    Width = 100,
                    Height = 20,
                    Margin = new Thickness(2, 0, 2, 0)
                };
                pnlAiStamina.Children.Add(b);
            }
        }

        // Checks for the end of battle
        private bool CheckForEnd()
        {
            // player losses
            if (playerChar.CurrentHp <= 0)
            {
                Player.Losses++;
                return true;
            }
            // player wins
            if (aiChar.CurrentHp <= 0)
            {
                Player.Wins++;
                return true;
            }
            return false;
                
        }
        // event listeners
        // Attack - Attack the ai and pass the turn
        private void Attack_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                playerChar.DoAttack(aiChar);
                aiChar.TakeTurn(playerChar);
                updateUI();
                if (CheckForEnd())
                {
                    MainWindow window = new MainWindow();
                    window.Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // Block - Block the next attack and pass the turn
        private void Block_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                playerChar.Block();
                aiChar.TakeTurn(playerChar);
                updateUI();
                if (CheckForEnd())
                {
                    MainWindow window = new MainWindow();
                    window.Show();
                    this.Close();
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        // Ability - Use your ability and pass the turn
        private void Ability_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (playerChar.CurrentStamina < playerChar.CurrentAbility.StaminaCost)
                    return;
                playerChar.CurrentAbility.Use(playerChar, aiChar);
                aiChar.TakeTurn(playerChar);
                updateUI();
                if (CheckForEnd())
                {
                    MainWindow window = new MainWindow();
                    window.Show();
                    this.Close();
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }


    }
}
