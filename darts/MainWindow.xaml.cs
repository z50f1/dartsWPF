using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace darts
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClient _httpClient = new HttpClient();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async Task LoadDartsDataAsync()
        {
            const string url = "https://darts.sulla.hu/darts";

            try
            {
                var players = await _httpClient.GetFromJsonAsync<List<DartsPlayer>>(url);
                PlayersListBox.ItemsSource = players;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba az adatok lekérésekor: {ex.Message}");
            }
        }

       
        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PlayersListBox.SelectedItem != null)
            {
                DetailsPanel.DataContext = PlayersListBox.SelectedItem;
                DetailsPanel.Visibility = Visibility.Visible;
            }
            else
            {
                DetailsPanel.Visibility = Visibility.Collapsed;
            }


            if (PlayersListBox.SelectedItem is DartsPlayer selectedPlayer)
            {
                
                NameTextBox.Text = selectedPlayer.Name;
                BirthDateTextBox.Text = selectedPlayer.BirthDate;
                WorldChWonTextBox.Text = selectedPlayer.WorldChWon.ToString();
                ImageUrlTextBox.Text = selectedPlayer.ImageUrl;

                
                DetailsPanel.DataContext = selectedPlayer;
                DetailsPanel.Visibility = Visibility.Visible;
            }
        }

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            await LoadDartsDataAsync();
            
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            const string url = "https://darts.sulla.hu/darts";

            try
            {
                DartsPlayer player = new DartsPlayer();

                player.Name = NameTextBox.Text;
                player.BirthDate = BirthDateTextBox.Text;
                player.WorldChWon = int.Parse(WorldChWonTextBox.Text);
                player.ImageUrl = ImageUrlTextBox.Text;

                var response = await _httpClient.PostAsJsonAsync(url, player);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Sikeres hozzáadás!");

                    NameTextBox.Clear();
                    BirthDateTextBox.Clear();
                    WorldChWonTextBox.Clear();
                    ImageUrlTextBox.Clear();

                    await LoadDartsDataAsync();
                }
                else
                {
                    MessageBox.Show("Sikertelen hozzáadás: " + response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (PlayersListBox.SelectedItem is DartsPlayer selectedPlayer)
            {
                const string url = "https://darts.sulla.hu/darts";

                try
                {
                    if (!int.TryParse(WorldChWonTextBox.Text, out int wins))
                    {
                        MessageBox.Show("A világbajnoki győzelmek száma csak szám lehet!");
                        return;
                    }

                    selectedPlayer.Name = NameTextBox.Text;
                    selectedPlayer.BirthDate = BirthDateTextBox.Text;
                    selectedPlayer.WorldChWon = wins;
                    selectedPlayer.ImageUrl = ImageUrlTextBox.Text;

                    var response = await _httpClient.PutAsJsonAsync(
                        $"{url}/{selectedPlayer.Id}", selectedPlayer);

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Sikeres módosítás!");
                        await LoadDartsDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("Sikertelen módosítás: " + response.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Először válassz ki egy játékost!");
            }
        }



        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

            if (PlayersListBox.SelectedItem is DartsPlayer selectedPlayer)
            {
                const string url = "https://darts.sulla.hu/darts";
                try
                {
                    var response = _httpClient.DeleteAsync($"{url}/{selectedPlayer.Id}").Result;
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Sikeres törlés!");
                        LoadDartsDataAsync();
                    }
                    else
                    {
                        MessageBox.Show("Sikertelen törlés: " + response.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }
    }
}