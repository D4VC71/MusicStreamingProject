using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Microsoft.Data.SqlClient;

namespace MusicStreamingProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        protected List<Song> songs;
        protected MusicPlayer musicPlayer;
        protected bool isDragging = false;

        public MainWindow()
        {
            InitializeComponent();
            /*
            songs = new List<Song>();
            LoadSongsFromDatabase();
            musicPlayer = new MusicPlayer(songs);
            
            ListBoxSongs.ItemsSource = songs;
            ListBoxSongs.SelectedItem = musicPlayer.currentSong;
            
            DispatcherTimer playTimer = new DispatcherTimer();
            playTimer.Interval = TimeSpan.FromMilliseconds(200);
            playTimer.Tick += (s, e) => {
                if (musicPlayer.isPlaying && !isDragging)
                {
                    LbCurrentSongPos.Content = $"{musicPlayer.player.Position.Minutes:D2}:{musicPlayer.player.Position.Seconds:D2}";
                    LbCurrentSongLength.Content = $"{musicPlayer.currentSong.Duration.Minutes:D2}:{musicPlayer.currentSong.Duration.Seconds:D2}";
                    SetSlider();
                }
            };
            playTimer.Start();
            */
        }

        /*
        private void LoadSongsFromDatabase()
        {
            string connectionString = "Server=localhost\\SQLEXPRESS;Database=MusicStreamingProject;Trusted_Connection=True; TrustServerCertificate=True;";
            SqlConnection conncetion = new SqlConnection(); 
            conncetion.ConnectionString = connectionString;
            conncetion.Open();

            string readerQuery = "SELECT SongId, Title, Artist, Genre, FilePath, Duration FROM dbo.Songs";
            SqlCommand sqlCommand = new SqlCommand(readerQuery, conncetion);
            SqlDataReader reader = sqlCommand.ExecuteReader();

            while (reader.Read())
            {
                songs.Add(new Song
                {
                    SongID = reader.GetInt32(0),
                    Title = reader.GetString(1),
                    Artist = reader.GetString(2),
                    Genre = reader.GetString(3),
                    FilePath = reader.GetString(4),
                    Duration = reader.GetTimeSpan(5)
                });
            }
        }


        protected void ChangePlayPauseIcon()
        {
            if (musicPlayer.isPlaying)
            {
                BtnPlayPause.Content = "⏸";
            }
            else
            {
                BtnPlayPause.Content = "▶";
            }
        }

        protected void ChangeReplayIcon()
        {
            if (musicPlayer.isReplaying)
            {
                BtnReplay.Content = "✔🔁";
            }
            else
            {
                BtnReplay.Content = "❌🔁";
            }
        }

        protected void ChangeShuffleIcon()
        {
            if (musicPlayer.isReplaying)
            {
                BtnReplay.Content = "✔🔀";
            }
            else
            {
                BtnReplay.Content = "❌🔀";
            }
        }

        protected void SetSlider()
        {
            SliderSongProgress.Maximum = musicPlayer.currentSong.Duration.TotalSeconds;
            SliderSongProgress.Value = Math.Min(musicPlayer.player.Position.TotalSeconds, musicPlayer.currentSong.Duration.TotalSeconds);
        }

        private void ListBoxSongs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        private void ListBoxSongs_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (musicPlayer.isReplaying)
            {
                musicPlayer.TurnOffReplaying();
                ChangeReplayIcon();
            }
            
            //musicPlayer.PlayByClick(ListBoxSongs.SelectedIndex);
            ChangePlayPauseIcon();
        }
        */
    }
}