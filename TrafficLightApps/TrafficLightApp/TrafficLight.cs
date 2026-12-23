using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace trafficLight
{
    public partial class TrafficLight : Form
    {
       
        int color = 0;
        public TrafficLight()
        {
            InitializeComponent();
        }

        private void Start_Click(object sender, EventArgs e)
        {
            timer.Start();
        }

        private void Stop_Click(object sender, EventArgs e)
        {
            timer.Stop();
            
        }

        private void timer_Tick(object sender, EventArgs e)
        {

            if (color == 0)
            {
                red.BackColor = Color.Red;
                color = 1;
            }
            else if (color == 1)
            {
                yellow.BackColor = Color.Yellow;
                color = 2;
            }
            else if (color == 2)
            {
                green.BackColor = Color.Green;
                red.BackColor = Color.White;
                yellow.BackColor = Color.White;
                color = 3;
            }
            else if (color == 3)
            {
                Stop_Click(sender, e);
                Start_Click(sender, e);
            }
        }

        private void reset_Click(object sender, EventArgs e)
        {
            red.BackColor = Color.White;
            yellow.BackColor = Color.White;
            green.BackColor = Color.White;
            color = 0;
            Start_Click(sender, e);
        }

       
    }
}
