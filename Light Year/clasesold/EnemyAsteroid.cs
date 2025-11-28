using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Light_Year
{
    public class EnemyAsteroid
    {
        public float X;
        public float Y;
        public float Speed;
        public Image Sprite;

        public EnemyAsteroid(Image sprite, float x, float y, float speed)
        {
            Sprite = sprite;
            X = x;
            Y = y;
            Speed = speed;
        }

        public void Update()
        {
            X += Speed;

            if (X > 480) X = -100;
        }

        public Rectangle Bounds =>
            new Rectangle((int)X, (int)Y, Sprite.Width, Sprite.Height);
    }
}
