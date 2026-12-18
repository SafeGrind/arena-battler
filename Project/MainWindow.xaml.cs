using Project.Classes;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Project
{
    /// <summary>
    /// Main menu, displays losses and wins
    /// </summary>
    public partial class MainWindow : Window
    {
        // Initialization
        public MainWindow()
        {
            InitializeComponent();

            // player stats
            txtWins.Text = $"Wins: {Player.Wins}";
            txtLosses.Text = $"Losses: {Player.Losses}";
        }
        // starts a battle (need to have character selected)
        private void Play_Click(object sender,RoutedEventArgs e)
        {
            
            try
            {
                if (Player.SelectedCharacter == null)
                    throw new ArgumentException("ERROR: Cannot play without a selected character");
                Battle window = new Battle();
                window.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        // closes the program
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        // goes to character selection
        private void Characters_Click(object sender, RoutedEventArgs e)
        {
            CharacterSelection window = new CharacterSelection();
            window.Show();
            this.Close();
        }
    }
}