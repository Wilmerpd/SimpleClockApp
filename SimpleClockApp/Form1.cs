using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleClockApp
{
    public class Form1 : Form
    {
        private Label lblTime;
        private System.Windows.Forms.Timer timer;

        public Form1()
        {
            BuildUI();
            StartClock();
        }

        private void BuildUI()
        {
            Text = "Simple Clock";
            Size = new Size(350, 160);
            StartPosition = FormStartPosition.CenterScreen;

            lblTime = new Label
            {
                Font = new Font("Segoe UI", 40, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 30)
            };

            Controls.Add(lblTime);
        }

        private void StartClock()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
            UpdateClock();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            UpdateClock();
        }

        private void UpdateClock()
        {
            lblTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }
    }
}
