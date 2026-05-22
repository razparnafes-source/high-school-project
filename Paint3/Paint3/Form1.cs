using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Paint3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool mousedown;
        Graphics g;
        int[,] newcolors;
        PointF p;
        PointF prevp;
        int red, green, blue;
        int newcolor;
        int numberofcolor;

        //private void fill()//recursion? //find out how to get color of specific pixel
        //{
        //    Bitmap bm = new Bitmap(panel1.Width, panel1.Height);
        //    panel1.DrawToBitmap(bm, new Rectangle(0, 0, panel1.Width, panel1.Height));
        //    bm.Save(@"c:\tesrtest.bmp");
        //    SolidBrush brush = new SolidBrush(Color.FromArgb(red, green, blue));
        //    Pen myPen = new Pen(brush);
        //    float x = prevp.X;
        //    float y = prevp.Y;
        //    while ()//same color as original//BITMAPPPPPPPPPPPPPPPPPPP
        //    {

        //    }
        //    g.DrawLine(myPen, prevp, p);
        //}

        private void button1_Click(object sender, EventArgs e)
        {//option: drawing according to music: thickness is soundwave form and color is volume or something
            //save as jpg or something
            //cut things
            //maze game, you create, cpu solves, if bitmap doesnt work maybe save values in an array?
            //mirrors on diagonals--
            //types of brushes
            //load shapes and stuff, images
            //fill shapes
            //list of colors
            numberofcolor = 0;
            newcolor = 0;
            newcolors = new int[4, 5];
            g = panel1.CreateGraphics();
            panel1.MouseEnter += Panel1_MouseEnter;
            panel1.MouseDown += Panel1_MouseDown;
            panel1.MouseUp += Panel1_MouseUp;
            this.MouseMove += Form1_MouseMove;
            panel1.MouseMove += Panel1_MouseMove;
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            int red = 0, green = 0, blue = 0;
            if (checkBox1.Checked == true)
            {
                red = trackBar1.Value;
            }
            if (checkBox2.Checked == true)
            {
                green = trackBar2.Value;
            }
            if (checkBox3.Checked == true)
            {
                blue = trackBar3.Value;
            }
            if (checkBox4.Checked == true)
            {
                red = 255;
                green = 255;
                blue = 255;
                panel2.BackColor = Color.White;
            }
            if (checkBox6.Checked == true)
            {
                string s = comboBox1.Text;
                red = newcolors[0, s[0] - 48];
                green = newcolors[1, s[0] - 48];
                blue = newcolors[2, s[0] - 48];
            }
            panel2.BackColor = Color.FromArgb(red, green, blue);
        }

        private void Panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (checkBox5.Checked==true)
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            }
            int red = 0, green = 0, blue = 0;
            if (checkBox1.Checked == true)
            {
                red = trackBar1.Value;
            }
            if (checkBox2.Checked == true)
            {
                green = trackBar2.Value;
            }
            if (checkBox3.Checked == true)
            {
                blue = trackBar3.Value;
            }
            if (checkBox4.Checked == true)
            {
                red = 255;
                green = 255;
                blue = 255;
                panel2.BackColor = Color.White;
            }
            if (checkBox6.Checked == true)
            {
                string s = comboBox1.Text;
                red = newcolors[0, s[0] - 48];
                green = newcolors[1, s[0] - 48];
                blue = newcolors[2, s[0] - 48];
            }
            panel2.BackColor = Color.FromArgb(red, green, blue);
            int thickness = trackBar4.Value;
            p = panel1.PointToClient(Cursor.Position);
            
            if (mousedown==true)
            {
                SolidBrush brush = new SolidBrush(Color.FromArgb( red, green, blue));
                Pen myPen = new Pen(brush, thickness);
                g.DrawLine(myPen, prevp, p);
                if (checkBox7.Checked==true)
                {
                    if (checkBox8.Checked==true)
                    {
                        g.DrawLine(myPen, prevp.X, panel1.Height / 2 - (prevp.Y - panel1.Height / 2), p.X, panel1.Height / 2 - (p.Y - panel1.Height / 2));
                    }
                    if (checkBox9.Checked==true)
                    {
                        g.DrawLine(myPen, panel1.Width / 2 - (prevp.X - panel1.Width / 2),prevp.Y, panel1.Width / 2 - (p.X - panel1.Width / 2),p.Y);
                        if (checkBox8.Checked==true)
                        {
                            g.DrawLine(myPen, panel1.Width / 2 - (prevp.X - panel1.Width / 2), panel1.Height / 2 - (prevp.Y - panel1.Height / 2), panel1.Width / 2 - (p.X - panel1.Width / 2), panel1.Height / 2 - (p.Y - panel1.Height / 2));
                        }                      
                    }
                }
            }
            prevp = p;
        }

        private void Panel1_MouseUp(object sender, MouseEventArgs e)
        {
            mousedown = false;
        }

        private void Panel1_MouseDown(object sender, MouseEventArgs e)
        {
            mousedown = true;
            prevp = panel1.PointToClient(Cursor.Position);
        }

        private void Panel1_MouseEnter(object sender, EventArgs e)
        {
            panel1.Focus();
        }
        
        private void button2_Click(object sender, EventArgs e)
        {          
            panel1.Refresh();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (newcolor==0)
            {
                DialogResult dialogResult = MessageBox.Show("Current Color?", "New Color Creator", MessageBoxButtons.YesNo);
                if (dialogResult == DialogResult.Yes)
                {
                    newcolor = 1;
                    MessageBox.Show("Name it in the text box below and press the button again");
                }
                else if (dialogResult == DialogResult.No)
                {
                    MessageBox.Show("coming soon");//come soon
                }
            }
            else
            {
                newcolor = 0;
                comboBox1.Items.Add(numberofcolor+". "+textBox1.Text);
                MessageBox.Show("Your color is saved");
                newcolors[0, numberofcolor] = trackBar1.Value;
                newcolors[1, numberofcolor] = trackBar2.Value;
                newcolors[2, numberofcolor] = trackBar3.Value;
                newcolors[3, numberofcolor] = numberofcolor;
                numberofcolor++;
            }
        }
    }
}
