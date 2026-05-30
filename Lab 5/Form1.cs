using System.Drawing;
using System.Drawing.Drawing2D;

namespace Lab_5
{
    public partial class Form1 : Form
    {
        double angle = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            angle += 2; 
            pictureBox1.Invalidate(); 
        }
        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.DrawRectangle(Pens.Red, 50, 50, 100, 60);

            Point[] romb =
              {
                new Point(250 , 50),
                new Point(300 , 100),
                new Point(250 , 150),
                new Point(200, 100 )

            };
            e.Graphics.DrawPolygon(Pens.Green, romb);

            Point[] triangle =
            {
                new Point (400 , 150 ),
                new Point (450 , 50 ),
                new Point (500 , 150 )

            };

            e.Graphics.FillPolygon(Brushes.Blue, triangle);

            e.Graphics.DrawEllipseSegment(Pens.DarkOrange, 200, 200, 120, 80, 45, 135);
            e.Graphics.FillEllipseSegment(Brushes.Violet, 350, 200, 120, 80, 180, 135);

            e.Graphics.DrawPie(Pens.Red, 50, 200, 120, 80, 0, 90);

            Point[] triangle1 = {
                new Point (800, 50),
                new Point (850, 100),
                new Point (750, 100),

            };

            e.Graphics.FillPolygon(Brushes.Green, triangle1);

            Point[] triangle2 = {
                new Point (800, 80),
                new Point (870, 150),
                new Point (730, 150),

            };

            e.Graphics.FillPolygon(Brushes.Green, triangle2);

            Point[] triangle3 = {
                new Point (800, 130),
                new Point (890, 200),
                new Point (710, 200),

            };
            

            e.Graphics.FillPolygon(Brushes.Green, triangle3);

            e.Graphics.FillRectangle(Brushes.Brown, 790, 200, 20, 40);

            //toys 

            int toySize = 16;

            e.Graphics.FillEllipse(Brushes.Red, 740, 175, toySize, toySize);
            e.Graphics.FillEllipse(Brushes.Gold, 840, 170, toySize, toySize);
            e.Graphics.FillEllipse(Brushes.DeepSkyBlue, 792, 185, toySize, toySize);
            e.Graphics.FillEllipse(Brushes.Magenta, 760, 130, toySize, toySize);
            e.Graphics.FillEllipse(Brushes.Orange, 820, 125, toySize, toySize);
            e.Graphics.FillEllipse(Brushes.Yellow, 785, 85, toySize, toySize);


            double x1 = 570, y1 = 300,
                   x2 = 740, y2 = 400,
                   x3 = 500, y3 = 400;

            double Xc = (x1 + x2 + x3) / 3;
            double Yc = (y1 + y2 + y3) / 3;

            double radians = angle * Math.PI / 180;
            double cosA = Math.Cos(radians);
            double sinA = Math.Sin(radians);

            int newX1 = (int)(Xc + (x1 - Xc) * cosA - (y1 - Yc) * sinA);
            int newY1 = (int)(Yc + (x1 - Xc) * sinA + (y1 - Yc) * cosA);

            int newX2 = (int)(Xc + (x2 - Xc) * cosA - (y2 - Yc) * sinA);
            int newY2 = (int)(Yc + (x2 - Xc) * sinA + (y2 - Yc) * cosA);

            int newX3 = (int)(Xc + (x3 - Xc) * cosA - (y3 - Yc) * sinA);
            int newY3 = (int)(Yc + (x3 - Xc) * sinA + (y3 - Yc) * cosA);

            Point[] rotatingTriangle = 
            {
                new Point(newX1, newY1),
                new Point(newX2, newY2),
                new Point(newX3, newY3)
            };

            e.Graphics.FillPolygon(Brushes.Pink, rotatingTriangle);


            //  ЛЮДИНА, ЯКА ПІДСТРИБУЄ І МАХАЄ РУКАМИ В ТАКТ СТРИБКА
            int baseX = 800;
            int baseY = 350;

            // Рахуємо єдину фазу стрибка від 0 до 1
            double jumpPhase = Math.Abs(Math.Sin(angle * 4 * Math.PI / 180.0));

            // Від висоти фази залежить висота підйому тазу до 50 пікселів
            int jumpHigh = (int)(jumpPhase * 50);
            int currentY = baseY - jumpHigh;

            // Малюємо тіло 
            e.Graphics.DrawEllipse(Pens.Black, baseX - 15, currentY - 30, 30, 30);
            e.Graphics.DrawLine(Pens.Black, baseX, currentY, baseX, currentY + 50);
            e.Graphics.DrawLine(Pens.Black, baseX, currentY + 50, baseX - 20, currentY + 90);
            e.Graphics.DrawLine(Pens.Black, baseX, currentY + 50, baseX + 20, currentY + 90);

            // РУКИ, синхронізовані з фазою
            int armLength = 35;
            int shoulderY = currentY + 15;

            // Замість окремого синуса беремо ту ж саму jumpPhase
            // Множимо на 0.6 радіан , щоб обмежити амплітуду підняття рук
            double swing = jumpPhase * 0.6;

            // Коли jumpPhase = 0, swing = 0 (руки в базовій позиції біля тулуба)
            // Коли jumpPhase = 1, swing = 0.6 (руки підняті в сторони)
            int leftHandX = baseX + (int)(armLength * Math.Cos(2.35 + swing));
            int leftHandY = shoulderY + (int)(armLength * Math.Sin(2.35 + swing));

            int rightHandX = baseX + (int)(armLength * Math.Cos(0.78 - swing));
            int rightHandY = shoulderY + (int)(armLength * Math.Sin(0.78 - swing));

            e.Graphics.DrawLine(Pens.Black, baseX, shoulderY, leftHandX, leftHandY);
            e.Graphics.DrawLine(Pens.Black, baseX, shoulderY, rightHandX, rightHandY);


        }
    }
    public static class GraphicsExtensions
    {
        public static void DrawEllipseSegment(this Graphics g, Pen pen, int x, int y, int width, int height, int startAngle, int sweepAngle)
        {
            using (GraphicsPath path = new GraphicsPath())//метод розширення для Graphics, який дозволяє малювати сегмент еліпса за допомогою GraphicsPath
            {
                path.AddArc(x, y, width, height, startAngle, sweepAngle);
                //додає прямокутник, у який вписується еліпс.
                //петод вираховує координати початкової точки дуги (через startAngle) та кінцевої точки (додаючи sweepAngle).
                //на цьому етапі в пам'яті лежить просто розірвана крива лінія.

                path.CloseFigure();
                //знаходить координати кінця нашої дуги та координати її початку.
                //потім він автоматично розраховує вектор між ними і проводить
                //найкоротшу пряму лінію (хорду), яка замикає контур.  

                g.DrawPath(pen, path);
                //після того, як замкнутий контур сегмента ідеально розрахований математично,
                //ця команда передає його відеокарті, яка фізично малює лінії на екрані за
                //допомогою обраної ручки (pen) або зафарбовує пензлем (brush).

            }

        }

        public static void FillEllipseSegment(this Graphics g, Brush brush, int x, int y, int width, int height, int startAngle, int sweepAngle)
        {
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(x, y, width, height, startAngle, sweepAngle);
                path.CloseFigure();
                g.FillPath(brush, path);
            }
        }
    }
    }
