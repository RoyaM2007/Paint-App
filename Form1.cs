using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
namespace Paint_App
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Graphics g;
        Point startPoint;
        Point endPoint;
        Point p;
        bool drawing = false;
        string selectedShape = "Qələm";

        Pen pen = new Pen(Color.Black, 3);
        Pen eraserPen = new Pen(Color.White, 20);
        public Form1()
        {
            InitializeComponent();
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(bmp);

            g.Clear(Color.White);

            pictureBox1.Image = bmp;

            comboBox1.Items.AddRange(new string[]
            {
                "Black", "Red", "Green", "Blue"
            });

            comboBox1.SelectedIndex = 0;

            comboBox2.Items.AddRange(new string[]
            {
                "Qələm",
                "Düzbucaqlı",
                "Dairə",
                "Üçbucaq",
                "Xətt",
                "Pozan"
            });

            comboBox2.SelectedIndex = 0;

            trackBar1.Minimum = 1;
            trackBar1.Maximum = 20;
            trackBar1.Value = 3;

            label1.Text = "Bold: 3";

            comboBox1.SelectedIndexChanged += (s, e) =>
            {
                switch (comboBox1.SelectedIndex)
                {
                    case 0:
                        pen.Color = Color.Black;
                        break;

                    case 1:
                        pen.Color = Color.Red;
                        break;

                    case 2:
                        pen.Color = Color.Green;
                        break;

                    case 3:
                        pen.Color = Color.Blue;
                        break;
                }
            };

            comboBox2.SelectedIndexChanged += (s, e) =>
            {
                selectedShape = comboBox2.SelectedItem.ToString();
            };

            trackBar1.Scroll += (s, e) =>
            {
                pen.Width = trackBar1.Value;

                label1.Text = "Bold: " + trackBar1.Value;
            };

            pictureBox1.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    startPoint = e.Location;
                    endPoint = e.Location;
                    p = e.Location;

                    drawing = true;
                }
            };

            pictureBox1.MouseMove += (s, e) =>
            {
                if (drawing && e.Button == MouseButtons.Left)
                {
                    endPoint = e.Location;

                    if (selectedShape == "Qələm")
                    {
                        g.DrawLine(pen, p, e.Location);
                        p = e.Location;
                    }
                    else if (selectedShape == "Pozan")
                    {
                        g.DrawLine(eraserPen, p, e.Location);
                        p = e.Location;
                    }

                    pictureBox1.Invalidate();
                }
            };

            pictureBox1.MouseUp += (s, e) =>
            {
                if (drawing)
                {
                    endPoint = e.Location;

                    if (selectedShape != "Qələm" &&
                        selectedShape != "Pozan")
                    {
                        FiqurCek(g, startPoint, endPoint);
                    }

                    drawing = false;

                    pictureBox1.Invalidate();
                }
            };

            pictureBox1.Paint += PictureBox1_Paint;
        }
        private void FiqurCek(Graphics graphics, Point start, Point end)
        {
            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);

            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);

            Rectangle rect = new Rectangle(x, y, width, height);

            if (selectedShape == "Düzbucaqlı")
            {
                graphics.DrawRectangle(pen, rect);
            }
            else if (selectedShape == "Dairə")
            {
                graphics.DrawEllipse(pen, rect);
            }
            else if (selectedShape == "Xətt")
            {
                graphics.DrawLine(pen, start, end);
            }
            else if (selectedShape == "Üçbucaq")
            {
                Point[] points =
                {
                    new Point(start.X + width / 2, start.Y),
                    new Point(start.X, end.Y),
                    new Point(end.X, end.Y)
                };

                graphics.DrawPolygon(pen, points);
            }
        }

        private void PictureBox1_Paint(object sender, PaintEventArgs e)
        {
            if (drawing &&
                selectedShape != "Qələm" &&
                selectedShape != "Pozan")
            {
                FiqurCek(e.Graphics, startPoint, endPoint);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv = new SaveFileDialog();

            sv.Filter = "PNG Image|*.png|JPEG Image|*.jpg";

            if (sv.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;

                if (sv.FilterIndex == 2)
                {
                    format = ImageFormat.Jpeg;
                }

                bmp.Save(sv.FileName, format);

                MessageBox.Show(
                    "Image saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }
    }
}
