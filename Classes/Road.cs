using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DinosaurGame.Classes
{
    internal class Road : Figure
    {
        public override Image Sprite => Properties.Resources.land;
        public override float DrawScale => 1;
        public float speed = 8;
        private const float groundY = 260;

        public Road(int startX)
        {
            Y = groundY;
            X = startX;
        }

        public void Update()
        {
            X -= speed;
        }
    }
}
