using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows;
using System.Media;

namespace music.Controller
{
    internal class Controller:UIElement
    {
        public Cmd cmdMusic { get; set; }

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
            string path = AppDomain.CurrentDomain.BaseDirectory;
            int inx = path.LastIndexOf("bin");
            path = path.Substring(0, inx) + @"\video\MONTAGEM-ASSOMBRA-MATRIX-2-_-ÁLBUM-BONES-_.wav";
            SoundPlayer player = new SoundPlayer(path);
            player.Load();
            player.Play();
        }
    }
}
