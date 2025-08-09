using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace TimerApp
{
    public partial class Form1 : Form
    {
        private int totalMilliseconds;
        private Timer timer;
        public Form1()
        {
            InitializeComponent();
            timer = new Timer();

            timer.Interval = 1000; 
            timer.Tick += Timer_Tick;
        }

         
        // reset button
        private void button3_Click(object sender, EventArgs e)
        {
            timer.Stop();
            textBox1.Text = "0";
            textBox2.Text = "0";
            textBox3.Text = "0";
            label1.Text = "Timer reset.";
            totalMilliseconds = 0;
        }
        // stop button
        private void button1_Click(object sender, EventArgs e)
        {
            timer.Stop();
            label1.Text = "Timer paused.";
        }
        // start button
        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidateInput())
            {
                int hours = int.Parse(textBox1.Text);
                int minutes = int.Parse(textBox2.Text);
                int seconds = int.Parse(textBox3.Text);

                totalMilliseconds = (hours * 3600 + minutes * 60 + seconds) * 1000; 
                timer.Start();
                label1.Text = $"{hours} hours, {minutes} minutes, {seconds} seconds remaining";
            }
            else
            {
                label1.Text = "Please enter valid time values.";
            }
        }
        //Exit Button
        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (totalMilliseconds > 0)
            {
                totalMilliseconds -= 1000; 
                int hours = totalMilliseconds / 3600000;
                int minutes = (totalMilliseconds % 3600000) / 60000;
                int seconds = (totalMilliseconds % 60000) / 1000;

                label1.Text = $"{hours} hours, {minutes} minutes, {seconds} seconds remaining";
            }
            else
            {
                timer.Stop();
                label1.Text = "Time's up!";
            }
        }
        private bool ValidateInput()
        {
            return int.TryParse(textBox1.Text, out int hours) && hours >= 0 &&
                   int.TryParse(textBox2.Text, out int minutes) && minutes >= 0 && minutes < 60 &&
                   int.TryParse(textBox3.Text, out int seconds) && seconds >= 0 && seconds < 60;
        }
    }
}
