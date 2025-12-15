using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DinosaurGame.Classes
{
    internal class Cactus : Figure
    {
        private static readonly Random rand = new Random();
        public override float DrawScale => 0.24f;
        public override Image Sprite { get => base.Sprite; set => base.Sprite = value; }
        private readonly Image[] cactusImages = new Image[]
        {
                Properties.Resources.cactus_long1,
                Properties.Resources.cactus_long2,
                Properties.Resources.cactus_long_double1,
                Properties.Resources.cactus_short1,
                Properties.Resources.cactus_short2,
                Properties.Resources.cactus_short3,
                Properties.Resources.cactus_short4,
                Properties.Resources.cactus_short5,
                Properties.Resources.cactus_short6,
        };

        public float speed = 8;
        private const float groundY = 210;
        public Cactus(int startX)
        {
            int cactusImageIndex = rand.Next(cactusImages.Length);
            if (cactusImageIndex >= 3)
            {
                Y = groundY;
            }
            else
            {
                Y = groundY - 16;
            }

            X = startX;
            Sprite = cactusImages[cactusImageIndex];
        }

        public void Update()
        {
            X -= speed;
        }
    }
}
