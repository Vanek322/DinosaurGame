namespace DinosaurGame.Classes
{
    internal class Dino : Figure
    {
        public override float X => 300;
        
        public override float DrawScale => 0.06f;
        public override Image Sprite => dinoFrames[currentFrameIndex];

        // Физика
        private float velocityY = 0;
        private const float gravity = 1.2f;
        private const float jumpPower = -18.5f;
        private const float groundY = 215;
        private bool isJumping = false;

        // Анимация бега
        private readonly Image[] dinoFrames = new Image[]
        {
            Properties.Resources.DinoRunning1,
            Properties.Resources.DinoRunning2,
        };
        private int currentFrameIndex = 0;
        private DateTime lastFrameSwitch = DateTime.Now;
        private const double frameDurationMs = 120;

        public Dino()
        {
            Y = groundY;
        }

        public void Jump()
        {
            if (!isJumping)
            {
                velocityY = jumpPower;
                isJumping = true;
            }
        }

        public void Update()
        {
            if (!isJumping)
            {
                double elapsed = (DateTime.Now - lastFrameSwitch).TotalMilliseconds;
                if (elapsed >= frameDurationMs)
                {
                    currentFrameIndex = (currentFrameIndex + 1) % dinoFrames.Length;
                    lastFrameSwitch = DateTime.Now;
                }
            }

            if (isJumping)
            {
                Y += velocityY;
                velocityY += gravity;
                if (Y >= groundY)
                {
                    Y = groundY;
                    velocityY = 0;
                    isJumping = false;
                }
            }
        }
        
    }
}
