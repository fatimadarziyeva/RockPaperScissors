using System.Globalization;

namespace RockPaperScissors
{
    public partial class Form1 : Form
    {
        string[] choose = { "Rock", "Paper", "Scissors" };
        string[] fayl = { "C:\\Users\\Student.STD\\Desktop\\fist.png", "C:\\Users\\Student.STD\\Desktop\\palm.png", "C:\\Users\\Student.STD\\Desktop\\scissors.png" };
        Random r = new Random();
        public Form1()
        {
            InitializeComponent();
            button1.Click += (s, e) => Oyna(0);
            button2.Click += (s, e) => Oyna(1);
            button3.Click += (s, e) => Oyna(2);
        }

        private void label10_Click(object sender, EventArgs e)
        {
          
        }
        int sen = 0, komp = 0;
        void Oyna(int s)
        {
            label10.Visible = true;
            label11.Visible = true;

            int k = r.Next(0, 3);
            if (s == k)
            {
                label3.Text = "Hec-hece";
            }
            else if((s-k+3)%3==1){
                label3.Text = "siz qazandiniz";
                sen++;
            }
            else
            {
                label3.Text = "Komuter qazandi";
                komp++;
            }
            if (sen == 5)
            {
                MessageBox.Show("Siz qazandiniz.");
                sen = 0;
                komp = 0;
            }
            else if (komp == 5)
            {
                MessageBox.Show("KOmp qazandiniz.");
                sen = 0;
                komp = 0;
            }
            label6.Text = choose[s];
            label7.Text = choose[k];

            label8.Text=sen.ToString();
            label9.Text = komp.ToString();

            pictureBox1.ImageLocation = fayl[s];
            pictureBox2.ImageLocation = fayl[k];
        }
        private void Form1_Load(object sender, EventArgs e)
        {
           
        }
    }
}
