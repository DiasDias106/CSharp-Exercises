using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;

namespace music2.controller
{
    internal class controller:UIElement
    {
            public Cmd cmdMusic { get; set; }

            public controller()
            {
                cmdMusic = new Cmd(Music, CanPlayMusic);
            }

            public bool CanPlayMusic(object parameter)
            {
                return true;
            }
            public void Music(object parameter)
            {
                MediaPlayer player = new MediaPlayer();

                player.Open(new Uri(@"music\MONTAGEM - ASSOMBRA MATRIX 2 [ ÁLBUM BONES ].mp4", UriKind.Relative));

                VideoDrawing aVideoDrawing = new VideoDrawing();

                aVideoDrawing.Rect = new Rect(0, 0, 300, 300);

                aVideoDrawing.Player = player;
                player.Play();
            }
        }
    }
