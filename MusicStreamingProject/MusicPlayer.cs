using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Threading;

namespace MusicStreamingProject
{
    public class MusicPlayer
    {
        public Song currentSong { get; private set; }
        private List<Song> playlist;
        public MediaPlayer player { get; private set; }
        public bool isPlaying { get; private set; }  = false;
        public bool isReplaying { get; private set; } = false;
        private int currentIndex = 0;
        public TimeSpan currentPosition {  get; set; }

        public MusicPlayer(List<Song> songs)
        {
            playlist = songs;
            player = new MediaPlayer();
            player.MediaEnded += (e, s) => {
                if (!isReplaying)
                {
                    Next();
                }
                else
                {
                    player.Position = TimeSpan.Zero;
                }
            };
            currentSong = playlist[currentIndex];
            OpenSong();
        }

        public void PlayPause()
        {
            if (!isPlaying)
            {
                PlaySong();
            }
            else
            {
                PauseSong();
            }
        }

        public void OpenSong()
        {
            player.Open(new Uri(playlist[currentIndex].FilePath));            
        }

        public void PlaySong()
        {
            player.Play();
            isPlaying = true;
        }
        public void PauseSong()
        {
            player.Pause();
            isPlaying = false;
        }

        public void StopSong()
        {
            player.Stop();
            isPlaying = false;
        }
        
        public void ReplaySong()
        {
            if (!isReplaying)
            {
                isReplaying = true;
            }
            else
            {
                isReplaying = false;
            }
        }

        public void TurnOffReplaying()
        {
            isReplaying = false;
        }

        public void Seek(TimeSpan position)
        {
            player.Position = position;
        }

        public void Next()
        {
            currentIndex = (currentIndex + 1) > playlist.Count-1 ? 0 : (currentIndex + 1);
            currentSong = playlist[currentIndex];
            isReplaying = false;
            OpenSong();
            PlaySong();
        }

        public void Previous()
        {
            currentIndex = (currentIndex - 1) < 0 ? playlist.Count-1 : (currentIndex - 1);
            currentSong = playlist[currentIndex];
            isReplaying = false;
            OpenSong();
            PlaySong();
        }


        public void PlayByClick(int index)
        {
            currentIndex = index;
            currentSong = playlist[currentIndex];
            OpenSong();
            PlaySong();
        }
    }
}
