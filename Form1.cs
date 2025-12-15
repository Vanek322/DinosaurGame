using System.Data.Common;
using DinosaurGame.Classes;
using Timer = System.Windows.Forms.Timer;

namespace DinosaurGame
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer gameTimer;
        private Dino dino;
        private List<Cactus> cactuses;
        private List<Road> roads;
        private List<Clouds> clouds;
        private int score;
        private int highScore;
        private Random rand;
        private bool isGameOver;
        private DateTime lastSpawnTime;
        private DateTime lastCloudSpawnTime = DateTime.Now;
        private const int MinCloudSpawnIntervalMs = 1800;
        private const int MaxCloudSpawnIntervalMs = 3500;
        private int nextCloudSpawnDelayMs = 0;


        //  Конструктор формы.
        //  Инициализирует компоненты интерфейса, включает двойную буферизацию
        //  для плавной отрисовки, создаёт игровые объекты (Dino, списки кактусов/дорог/облаков),
        //  загружает рекорд из файла и запускает основной игровой таймер.
        public Form1()
        {
            InitializeComponent();    
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer |
                          ControlStyles.AllPaintingInWmPaint, true);
            this.Text = "Dinosaur Game";
            this.ClientSize = new Size(1000, 400);
            this.KeyPreview = true;

            rand = new Random();
            dino = new Dino();
            cactuses = new List<Cactus>();
            roads = new List<Road>();
            clouds = new List<Clouds>();

            score = 0;
            isGameOver = false;
            LoadHighScore();
            gameTimer = new Timer();
            gameTimer.Interval = 10;
            gameTimer.Tick += GameLoop;
            gameTimer.Start();
            lastSpawnTime = DateTime.Now;
        }

        //  Основной игровой цикл.
        //  Вызывается каждые 10 мс.Обновляет состояние всех игровых объектов(динозавр, кактусы, дорога, облака),
        //  проверяет столкновения, увеличивает счёт и запрашивает перерисовку экрана.
        //  Если игра окончена — только перерисовывает финальный экран.
        private void GameLoop(object sender, EventArgs e)
        {
            if (isGameOver) 
            {
                Invalidate();
                return;
            }

            dino.Update();
            UpdateRoads();
            UpdateCactuses();
            UpdateClouds();
            CheckCollisions();
            score++;
            Invalidate();
        }

            
        //  Сохраняет текущий рекорд(highScore) в файл highScore.txt.
        //  Использует File.WriteAllText.В случае ошибки (нет доступа и т.п.)
        //  выводит сообщение пользователю.
        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText("highScore.txt", highScore.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении рекорда: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //  Загружает рекорд из файла highScore.txt.
        //  Если файл существует и содержит корректное число — присваивает его highScore.
        //  Если файла нет — создаёт его с нулём.При ошибках чтения или
        //  некорректных данных — устанавливает highScore = 0.
        private void LoadHighScore()
        {
            try
            {
                if (File.Exists("highScore.txt"))
                {
                    string content = File.ReadAllText("highScore.txt").Trim();
                    if (int.TryParse(content, out int loadedHighScore))
                    {
                        highScore = loadedHighScore;
                    }
                    else
                    {
                        highScore = 0;
                    }
                }
                else
                {
                    highScore = 0;
                    SaveHighScore();
                }
            }
            catch (Exception ex)
            {
                highScore = 0;
                MessageBox.Show($"Ошибка при загрузке рекорда: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        //  Обновляет положение облаков и управляет их спавном.
        //  Сдвигает облака влево, удаляет вышедшие за экран.Спавнит новое облако через случайный интервал (1.8–3.5 с),
        //  соблюдая минимальное расстояние от предыдущего облака для избежания скучивания.
        private void UpdateClouds()
        {
            for (int i = clouds.Count - 1; i >= 0; i--)
            {
                clouds[i].Update();
                if (clouds[i].X + clouds[i].DrawWidth < -50)
                {
                    clouds.RemoveAt(i);
                }
            }

            var elapsedSinceLastSpawn = (DateTime.Now - lastCloudSpawnTime).TotalMilliseconds;

            if (nextCloudSpawnDelayMs == 0)
            {
                nextCloudSpawnDelayMs = rand.Next(MinCloudSpawnIntervalMs, MaxCloudSpawnIntervalMs);
            }

            if (elapsedSinceLastSpawn >= nextCloudSpawnDelayMs)
            {

                int startX = ClientSize.Width + rand.Next(100, 300);
                int startY = rand.Next(50, 140);

                if (clouds.Count > 0)
                {
                    var lastCloud = clouds.Last();
                    int minGap = 200;
                    int desiredX = (int)lastCloud.X + lastCloud.DrawWidth + minGap;
                    if (desiredX > startX)
                        startX = desiredX;
                }

                clouds.Add(new Clouds(startX, startY));

                lastCloudSpawnTime = DateTime.Now;
                nextCloudSpawnDelayMs = rand.Next(MinCloudSpawnIntervalMs, MaxCloudSpawnIntervalMs);
            }
        }


        //  Обеспечивает бесконечную прокрутку дороги.
        //  Сдвигает сегменты дороги влево, удаляет ушедшие за экран.
        //  Добавляет новый сегмент справа, если текущие не покрывают
        //  всю ширину окна — создаёт эффект непрерывной земли.
        private void UpdateRoads()
        {
            for (int i = roads.Count - 1; i >= 0; i--)
            {
                roads[i].Update();
                if (roads[i].X + roads[i].DrawWidth <= 0)
                {
                    roads.RemoveAt(i);
                }
            }
            if (roads.Count == 0 || roads.Last().X + roads.Last().DrawWidth < ClientSize.Width)
            {
                int startX;
                if (roads.Count == 0)
                {
                    startX = 0;
                }
                else
                {
                    startX = (int)(roads.Last().X + roads.Last().DrawWidth);
                }
                roads.Add(new Road(startX));
            }
        }


        //  Управляет движением и спавном кактусов.
        //  Сдвигает кактусы влево, удаляет вышедшие за левую границу.
        //  Спавнит новый кактус справа через случайный интервал(от 0.4 до 20 сек),
        //  используя DateTime.Now для расчёта прошедшего времени.
        private void UpdateCactuses()
        {
            int randomInterval = rand.Next(400, 20000);
            double elapsedMs = (DateTime.Now - lastSpawnTime).TotalMilliseconds;
            if(elapsedMs >= randomInterval)
            {
                cactuses.Add(new Cactus(ClientSize.Width));
                lastSpawnTime = DateTime.Now;
            }

            for (int i = cactuses.Count - 1; i >= 0; i--)
            {
                cactuses[i].Update();
                if (cactuses[i].X < -80)
                {
                    cactuses.RemoveAt(i);
                }
            }
        }


        //  Проверяет столкновение динозавра с кактусами.
        //  Создаёт ограничивающие прямоугольники(Rectangle) для динозавра и каждого кактуса.
        //  При пересечении устанавливает isGameOver = true, обновляет highScore, останавливает таймер и сохраняет рекорд в файл.
        private void CheckCollisions()
        {
            Rectangle dinoRect = new Rectangle(
                (int)dino.X, (int)dino.Y, dino.DrawWidth, dino.DrawHeight);

            foreach (var cactus in cactuses)
            {
                Rectangle cactusRect = new Rectangle(
                    (int)cactus.X, (int)cactus.Y, cactus.DrawWidth, cactus.DrawHeight);

                if (dinoRect.IntersectsWith(cactusRect))
                {
                    isGameOver = true;
                    if(score > highScore)
                    {
                        highScore = score;
                         
                    }
                    gameTimer.Stop();
                    SaveHighScore(); 
                    break;
                }
            }
        }


        //  Отрисовывает всё игровое поле.
        //  Рисует облака, динозавра, кактусы, дорогу и интерфейс (текущий счёт и рекорд).
        //  При окончании игры — выводит центрированные надписи «GAME OVER!» и подсказку перезапуска.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

      

            foreach (var cloud in clouds)
            {
                g.DrawImage(cloud.Sprite,
                    new Rectangle((int)cloud.X, (int)cloud.Y, cloud.DrawWidth, cloud.DrawHeight));
            }      
            g.DrawImage(dino.Sprite,
            new Rectangle((int)dino.X, (int)dino.Y, dino.DrawWidth, dino.DrawHeight));
            foreach (var cactus in cactuses)
            {
                g.DrawImage(cactus.Sprite,
                    new Rectangle((int)cactus.X, (int)cactus.Y, cactus.DrawWidth, cactus.DrawHeight));
            }
            foreach (var road in roads)
            {
                g.DrawImage(road.Sprite,
                    new Rectangle((int)road.X, (int)road.Y, road.DrawWidth, road.DrawHeight));
            }

            g.DrawString($"Score: {score}", new Font("TDAText", 16), Brushes.Black, 10, 10);
            g.DrawString($"High: {highScore}", new Font("TDAText", 16), Brushes.Black, 10, 40);

            if (isGameOver)
            {
                string gameOverText = "GAME OVER!";
                SizeF size1 = g.MeasureString(gameOverText, new Font("TDAText", 20, FontStyle.Bold));
                g.DrawString(gameOverText, new Font("TDAText", 20, FontStyle.Bold), Brushes.Red,
                    (ClientSize.Width - size1.Width) / 2, (ClientSize.Height - size1.Height - 300) / 2);

                string gameOverRestartText = "Нажмите Space, чтобы продолжить ";
                SizeF size2 = g.MeasureString(gameOverRestartText, new Font("TDAText", 20, FontStyle.Bold));
                g.DrawString(gameOverRestartText, new Font("TDAText", 20, FontStyle.Bold), Brushes.Red,
                    (ClientSize.Width - size2.Width) / 2, (ClientSize.Height - 200) / 2);
            }
        }


        //  Обрабатывает нажатия клавиш.
        //  Space — прыжок(если игра идёт).
        //  R / Space — перезапуск(если игра окончена).
        //  Esc — закрытие приложения(если игра окончена)
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Up)
            {
                if (!isGameOver)
                    dino.Jump();
            }

            if ((e.KeyCode == Keys.R || e.KeyCode == Keys.Space) && isGameOver)
            {
                RestartGame();
            }

            if (e.KeyCode == Keys.Escape && isGameOver)
            {
                this.Close();
            }
        }


        //  Сбрасывает игру в начальное состояние.
        //  Создаёт нового динозавра, очищает списки объектов, сбрасывает счёт и флаг окончания,
        //  возобновляет таймер и запрашивает перерисовку.
        private void RestartGame()
        {
            dino = new Dino();
            cactuses.Clear();
            roads.Clear();
            clouds.Clear();
            score = 0;
            isGameOver = false;
            gameTimer.Start();
            Invalidate();
        }
    }
}