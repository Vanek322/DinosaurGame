using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DinosaurGame.Classes
{
    internal class Clouds : Figure
    {
        public override float DrawScale => 1f;
        public override Image Sprite => Properties.Resources.cloud;

        public float speed = 3;
        private const float groundY = 210;
        public Clouds(int startX, int startY)
        {
            X = startX;
            Y = startY;
        }

        public void Update()
        {
            X -= speed;
        }
    }
}
