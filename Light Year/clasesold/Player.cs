using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Light_Year
{
    public class Player
    {
        public float X;
        public float Y;
        public float VelocityY;
        public bool DoubleJumpEnabled;
        public int DoubleJumpsLeft;
        public Image Sprite;

        public const float Gravity = 0.5f;
        public const float JumpForce = -12f;
        public const float DoubleJumpForce = -16f;

        public Player(Image sprite, int startX, int startY)
        {
            Sprite = sprite;
            X = startX;
            Y = startY;
        }

        public void Update()
        {
            VelocityY += Gravity;
            Y += VelocityY;
        }

        public void Jump()
        {
            // Salto normal
            VelocityY = JumpForce;
        }

        public void DoubleJump()
        {
            if (DoubleJumpsLeft > 0)
            {
                VelocityY = DoubleJumpForce;
                DoubleJumpsLeft--;
            }
        }

        public Rectangle Bounds =>
            new Rectangle((int)X, (int)Y, Sprite.Width, Sprite.Height);
    }
}
