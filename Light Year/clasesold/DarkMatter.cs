using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Light_Year
{
    public class DarkMatter
    {
        public float X;
        public float Y;
        public Image Sprite;
        public bool Active = true;

        public DarkMatter(Image sprite, float x, float y)
        {
            X = x;
            Y = y;
            Sprite = sprite;
        }

        public Rectangle Bounds =>
            new Rectangle((int)X, (int)Y, Sprite.Width, Sprite.Height);
    }
}
