namespace DinosaurGame.Classes
{
    internal class Figure
    {
        public virtual float X { get; set; }
        public virtual float Y { get; set; }
        public virtual Image Sprite { get; set; }
        public int Width => Sprite.Width;
        public int Height => Sprite.Height;
        public virtual float DrawScale { get; set; }
        public int DrawWidth => (int)(Width * DrawScale);
        public int DrawHeight => (int)(Height * DrawScale);
    }
}
