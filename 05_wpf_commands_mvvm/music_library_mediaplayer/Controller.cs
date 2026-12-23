using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media;

namespace music_library
{
    internal class Controller :UIElement
    {
        public Cmd cmdMusic {  get; set; }


        public Controller()
        {
            cmdMusic = new Cmd(Music, CanPlayMusic);
        }

        public bool CanPlayMusic(object parameter)
        {
            return true;
        }
        public void Music(object parameter)
        {
            MediaTimeline mTimeline =
    new MediaTimeline(new Uri(@"sampleMedia\xbox.wmv", UriKind.Relative));

            mTimeline.RepeatBehavior = RepeatBehavior.Forever;

            MediaClock mClock = mTimeline.CreateClock();

            MediaPlayer repeatingVideoDrawingPlayer = new MediaPlayer();
            repeatingVideoDrawingPlayer.Clock = mClock;

            VideoDrawing repeatingVideoDrawing = new VideoDrawing();
            repeatingVideoDrawing.Rect = new Rect(150, 0, 100, 100);
            repeatingVideoDrawing.Player = repeatingVideoDrawingPlayer;
        }
    }
}
