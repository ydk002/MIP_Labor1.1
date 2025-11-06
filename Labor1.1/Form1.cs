using System.Media;

namespace Labor1._1
{
    public partial class Form1 : Form
    {
        private System.Windows.Forms.Timer timer;
        private int elapsedSeconds = 0;

        private System.Windows.Forms.Timer countdownTimer;
        private int countdownSeconds = 60;

        private System.Windows.Forms.Timer colorTimer;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();

            pictureBox3.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox2.Image.RotateFlip(RotateFlipType.Rotate180FlipNone);
            pictureBox4.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000; // 1 second
            timer.Tick += Timer_Tick;

            countdownTimer = new System.Windows.Forms.Timer();
            countdownTimer.Interval = 1000; // 1 second
            countdownTimer.Tick += CountdownTimer_Tick;

            colorTimer = new System.Windows.Forms.Timer();
            colorTimer.Interval = 100; // 0.1 second for rapid color change
            colorTimer.Tick += ColorTimer_Tick;

            StartCountdown(); // Start countdown when the form loads
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;
            textBox2.Text = $"Elapsed: {elapsedSeconds} seconds";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            elapsedSeconds = 0;
            textBox2.Text = "Elapsed: 0 seconds";
            timer.Start();
            colorTimer.Start(); // Start rapid color change
        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer.Stop();
            colorTimer.Stop(); // Stop rapid color change
        }

        private void ColorTimer_Tick(object sender, EventArgs e)
        {
            // Generate a random color
            Color randomColor = Color.FromArgb(
                random.Next(256),
                random.Next(256),
                random.Next(256)
            );
            this.BackColor = randomColor;
        }

        private void StartCountdown()
        {
            countdownSeconds = 60;
            textBox3.Text = countdownSeconds.ToString();
            countdownTimer.Start();
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            countdownSeconds--;
            textBox3.Text = countdownSeconds.ToString();

            if (countdownSeconds <= 0)
            {
                countdownTimer.Stop();
                SystemSounds.Beep.Play();
            }
        }

        private void FEL_Click(object sender, EventArgs e)
        {
            Color backColor = Color.FromArgb(255, 0, 0);
            this.BackColor = backColor;
            pictureBox1.Visible = true;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            textBox1.Text = "we're going UP UP UP";
        }

        private void LEFT_Click(object sender, EventArgs e)
        {
            Color backColor = Color.FromArgb(0, 255, 0);
            this.BackColor = backColor;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = true;
            textBox1.Text = "taking a LEFT turn";
        }

        private void RIGHT_Click(object sender, EventArgs e)
        {
            Color backColor = Color.FromArgb(0, 0, 255);
            this.BackColor = backColor;
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = true;
            pictureBox4.Visible = false;
            textBox1.Text = "taking a RIGHT turn";
        }

        private void DOWN_Click(object sender, EventArgs e)
        {
            Color backColor = Color.FromArgb(255, 255, 0);
            this.BackColor = backColor;
            pictureBox1.Visible = false;
            pictureBox2.Visible = true;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            textBox1.Text = "you're going DOOOOOOOOOOOWN";
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            var form2 = new Form2();
            form2.Show(); // Use ShowDialog() if you want it modal
        }
    }
}
