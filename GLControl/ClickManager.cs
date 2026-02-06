using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.Design;

namespace GLControl
{
    internal class ClickManager
    {
        private SoundPlayer player;
        public ClickManager()
        {
            player = new SoundPlayer();
            player.SoundLocation = "Sounds/buttonClick.wav";
        }

        public void PlayClick()
        {
            try
            {
                player.Play();
            }
            catch (Exception)
            {
            }
        }
    }
}
