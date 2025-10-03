using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Windows;
using System.Windows.Input;

namespace MusicStreamingProject
{
    public partial class MainWindow
    {
        /*
        private void SliderVolume_PreviewMouseLeftButtonDown(object sender, MouseEventArgs e)
        {
            double volumeVal = e.MouseDevice.GetPosition(SliderVolume).X / SliderVolume.ActualWidth;
            musicPlayer.player.Volume = volumeVal;
            SliderVolume.Value = volumeVal * 100;
        }
        private void SliderVolume_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            musicPlayer.player.Volume = SliderVolume.Value / 100;
        }

        private void SliderSongProgress_PreviewMouseLeftButtonDown(object sender, MouseEventArgs e)
        {
            double proportion = e.MouseDevice.GetPosition(SliderSongProgress).X / SliderSongProgress.ActualWidth;
            double pointToJumpTo = proportion * musicPlayer.currentSong.Duration.TotalSeconds;
            musicPlayer.Seek(TimeSpan.FromSeconds(pointToJumpTo));
            SliderSongProgress.Value = pointToJumpTo;
        }

        private void SliderSongProgress_DragStarted(object sender, DragStartedEventArgs e)
        {
            isDragging = true;
            musicPlayer.PauseSong();
        }

        private void SliderSongProgress_DragCompleted(object sender, DragCompletedEventArgs e)
        {
            musicPlayer.Seek(TimeSpan.FromSeconds(SliderSongProgress.Value));
            musicPlayer.PlaySong();
            SetSlider();
            isDragging = false;
        }
        */
    }
}
