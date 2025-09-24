using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.Collections.Generic;

namespace LK
{
    public partial class Form1 : Form
    {
        private Panel chartPanel;
        private TextBox txtA, txtB, txtE, txtFunction;
        private Label lblResult;
        private DataGridView dataGridView;
        private MenuStrip menuStrip;

        // хранилка
        private List<PointF> functionPoints;
        private PointF minimumPoint;
        private double chartA, chartB;

        public Form1()
        {
            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            //  формы
            this.Text = "Поиск минимума функции методом дихотомии";
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            
            menuStrip = new MenuStrip();
            ToolStripMenuItem calculateItem = new ToolStripMenuItem("Рассчитать");
            ToolStripMenuItem clearItem = new ToolStripMenuItem("Очистить");
            ToolStripMenuItem exitItem = new ToolStripMenuItem("Выход");

            calculateItem.Click += Calculate_Click;
            clearItem.Click += Clear_Click;
            exitItem.Click += (s, e) => Application.Exit();

            menuStrip.Items.Add(calculateItem);
            menuStrip.Items.Add(clearItem);
            menuStrip.Items.Add(exitItem);
            this.Controls.Add(menuStrip);

            // Панель 
            Panel inputPanel = new Panel();
            inputPanel.Dock = DockStyle.Top;
            inputPanel.Height = 120;
            inputPanel.BackColor = Color.LightGray;

            // Поля 
            Label lblA = new Label() { Text = "a:", Location = new Point(10, 20), Width = 20 };
            txtA = new TextBox() { Location = new Point(30, 20), Width = 80, Text = "-2" };

            Label lblB = new Label() { Text = "b:", Location = new Point(120, 20), Width = 20 };
            txtB = new TextBox() { Location = new Point(140, 20), Width = 80, Text = "2" };

            Label lblE = new Label() { Text = "e:", Location = new Point(230, 20), Width = 20 };
            txtE = new TextBox() { Location = new Point(250, 20), Width = 80, Text = "0.001" };

            Label lblFunction = new Label() { Text = "f(x):", Location = new Point(10, 60), Width = 40 };
            txtFunction = new TextBox() { Location = new Point(50, 60), Width = 280, Text = "x*x" };

            inputPanel.Controls.AddRange(new Control[] { lblA, txtA, lblB, txtB, lblE, txtE, lblFunction, txtFunction });

            
            lblResult = new Label();
            lblResult.Dock = DockStyle.Bottom;
            lblResult.Height = 30;
            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            lblResult.Font = new Font("Arial", 10, FontStyle.Bold);

            
            dataGridView = new DataGridView();
            dataGridView.Dock = DockStyle.Right;
            dataGridView.Width = 400;
            dataGridView.ReadOnly = true;

            
            chartPanel = new Panel();
            chartPanel.Dock = DockStyle.Fill;
            chartPanel.BackColor = Color.White;
            chartPanel.Paint += ChartPanel_Paint;
            chartPanel.Resize += (s, e) => chartPanel.Invalidate();

           
            this.Controls.AddRange(new Control[] { inputPanel, dataGridView, chartPanel, lblResult });
            this.Controls.SetChildIndex(menuStrip, 0);

           
            functionPoints = new List<PointF>();
        }

        private void ChartPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int width = chartPanel.Width;
            int height = chartPanel.Height;

            // ozi
            DrawCoordinateSystem(g, width, height);

            
            if (functionPoints.Count > 0)
            {
                DrawFunctionGraph(g, width, height);
            }

           
            if (minimumPoint.X != 0 || minimumPoint.Y != 0)
            {
                DrawMinimumPoint(g, width, height);
            }

           
            DrawInfo(g, width, height);
        }

        private void DrawCoordinateSystem(Graphics g, int width, int height)
        {
            Pen axisPen = new Pen(Color.Black, 2);
            Pen gridPen = new Pen(Color.LightGray, 1);
            Font labelFont = new Font("Arial", 8);
            Brush labelBrush = Brushes.Black;

            
            g.DrawLine(axisPen, 50, 20, 50, height - 30);
            
            g.DrawLine(axisPen, 50, height - 30, width - 20, height - 30);

            
            g.DrawLine(axisPen, 45, 25, 50, 20);
            g.DrawLine(axisPen, 55, 25, 50, 20);
            g.DrawLine(axisPen, width - 25, height - 25, width - 20, height - 30);
            g.DrawLine(axisPen, width - 25, height - 35, width - 20, height - 30);

            
            g.DrawString("f(x)", labelFont, labelBrush, 25, 15);
            g.DrawString("x", labelFont, labelBrush, width - 15, height - 25);
        }

        private void DrawFunctionGraph(Graphics g, int width, int height)
        {
            if (functionPoints.Count < 2) return;

            
            double minX = chartA;
            double maxX = chartB;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            foreach (var point in functionPoints)
            {
                if (point.Y < minY) minY = point.Y;
                if (point.Y > maxY) maxY = point.Y;
            }

          
            double yRange = maxY - minY;
            minY -= yRange * 0.1;
            maxY += yRange * 0.1;

            
            PointF Transform(double x, double y)
            {
                int padding = 50;
                int plotWidth = width - padding - 40;
                int plotHeight = height - padding - 40;

                float xPixel = padding + (float)((x - minX) / (maxX - minX) * plotWidth);
                float yPixel = height - padding - (float)((y - minY) / (maxY - minY) * plotHeight);
                return new PointF(xPixel, yPixel);
            }

            
            DrawGrid(g, width, height, minX, maxX, minY, maxY, Transform);

            
            Pen functionPen = new Pen(Color.Blue, 2);
            for (int i = 0; i < functionPoints.Count - 1; i++)
            {
                PointF p1 = Transform(functionPoints[i].X, functionPoints[i].Y);
                PointF p2 = Transform(functionPoints[i + 1].X, functionPoints[i + 1].Y);

                
                if (Math.Abs(p2.X - p1.X) < width / 2)
                {
                    g.DrawLine(functionPen, p1, p2);
                }
            }

          
            DrawAxisLabels(g, width, height, minX, maxX, minY, maxY, Transform);
        }

        private void DrawGrid(Graphics g, int width, int height, double minX, double maxX, double minY, double maxY, Func<double, double, PointF> transform)
        {
            Pen gridPen = new Pen(Color.LightGray, 1);
            Font labelFont = new Font("Arial", 7);
            Brush labelBrush = Brushes.Gray;

            
            for (double x = Math.Ceiling(minX); x <= Math.Floor(maxX); x++)
            {
                if (Math.Abs(x) < 0.001) x = 0; 

                PointF p = transform(x, minY);
                g.DrawLine(gridPen, p.X, transform(x, minY).Y, p.X, transform(x, maxY).Y);

                
                if (p.X > 50 && p.X < width - 30)
                {
                    g.DrawString(x.ToString("F1"), labelFont, labelBrush, p.X - 10, height - 25);
                    g.DrawLine(new Pen(Color.Black, 1), p.X, height - 30, p.X, height - 27);
                }
            }

            
            for (double y = Math.Ceiling(minY); y <= Math.Floor(maxY); y++)
            {
                if (Math.Abs(y) < 0.001) y = 0;

                PointF p = transform(minX, y);
                g.DrawLine(gridPen, 50, p.Y, width - 20, p.Y);

               
                if (p.Y > 20 && p.Y < height - 30)
                {
                    g.DrawString(y.ToString("F1"), labelFont, labelBrush, 25, p.Y - 6);
                    g.DrawLine(new Pen(Color.Black, 1), 48, p.Y, 50, p.Y);
                }
            }
        }

        private void DrawAxisLabels(Graphics g, int width, int height, double minX, double maxX, double minY, double maxY, Func<double, double, PointF> transform)
        {
            Font labelFont = new Font("Arial", 8);
            Brush labelBrush = Brushes.Black;

            
            if (minX <= 0 && maxX >= 0)
            {
                PointF zeroX = transform(0, minY);
                g.DrawString("0", labelFont, labelBrush, zeroX.X - 5, height - 25);
            }

           
            if (minY <= 0 && maxY >= 0)
            {
                PointF zeroY = transform(minX, 0);
                g.DrawString("0", labelFont, labelBrush, 35, zeroY.Y - 6);
            }
        }

        private void DrawMinimumPoint(Graphics g, int width, int height)
        {
            
            double minX = chartA;
            double maxX = chartB;
            double minY = double.MaxValue;
            double maxY = double.MinValue;

            foreach (var point in functionPoints)
            {
                if (point.Y < minY) minY = point.Y;
                if (point.Y > maxY) maxY = point.Y;
            }

            double yRange = maxY - minY;
            minY -= yRange * 0.1;
            maxY += yRange * 0.1;

           
            int padding = 50;
            int plotWidth = width - padding - 40;
            int plotHeight = height - padding - 40;

            float xPixel = padding + (float)((minimumPoint.X - minX) / (maxX - minX) * plotWidth);
            float yPixel = height - padding - (float)((minimumPoint.Y - minY) / (maxY - minY) * plotHeight);

            
            Brush pointBrush = new SolidBrush(Color.FromArgb(200, Color.Red));
            g.FillEllipse(pointBrush, xPixel - 5, yPixel - 5, 10, 10);
            g.DrawEllipse(new Pen(Color.DarkRed, 2), xPixel - 5, yPixel - 5, 10, 10);

            
            string label = $"Минимум: ({minimumPoint.X:F3}, {minimumPoint.Y:F3})";
            Font labelFont = new Font("Arial", 9, FontStyle.Bold);
            SizeF textSize = g.MeasureString(label, labelFont);

            float labelX = xPixel + 15;
            float labelY = yPixel - 10;

            
            if (labelX + textSize.Width > width - 20)
                labelX = xPixel - textSize.Width - 15;

           
            if (labelY < 20)
                labelY = yPixel + 15;

            g.DrawString(label, labelFont, Brushes.DarkRed, labelX, labelY);
        }

        private void DrawInfo(Graphics g, int width, int height)
        {
            if (functionPoints.Count == 0)
            {
                string message = "Введите функцию и нажмите 'Рассчитать' для построения графика";
                Font messageFont = new Font("Arial", 12, FontStyle.Italic);
                SizeF textSize = g.MeasureString(message, messageFont);

                float x = (width - textSize.Width) / 2;
                float y = (height - textSize.Height) / 2;

                g.DrawString(message, messageFont, Brushes.Gray, x, y);
            }
            else
            {
                
                string info = $"f(x) = {txtFunction.Text}   Интервал: [{chartA:F2}, {chartB:F2}]";
                Font infoFont = new Font("Arial", 10);
                g.DrawString(info, infoFont, Brushes.Black, 60, 25);
            }
        }

        private void Calculate_Click(object sender, EventArgs e)
        {
            try
            {
               
                if (!ValidateInput())
                    return;

                double a = double.Parse(txtA.Text);
                double b = double.Parse(txtB.Text);
                double epsilon = double.Parse(txtE.Text);
                string function = txtFunction.Text;

               
                if (a >= b)
                {
                    MessageBox.Show("Ошибка: a должно быть меньше b", "Некорректные данные",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (epsilon <= 0)
                {
                    MessageBox.Show("Ошибка: точность e должна быть положительным числом", "Некорректные данные",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

               
                chartA = a;
                chartB = b;

                
                var result = DichotomyMethod(a, b, epsilon, function);

               
                GenerateFunctionPoints(a, b, function, 200);

               
                minimumPoint = new PointF((float)result.minimumPoint,
                                        (float)EvaluateFunction(function, result.minimumPoint));

               
                DisplayResults(result);

               
                chartPanel.Invalidate();

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка вычислений",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateFunctionPoints(double a, double b, string function, int pointsCount)
        {
            functionPoints.Clear();

            double step = (b - a) / pointsCount;

            for (int i = 0; i <= pointsCount; i++)
            {
                double x = a + i * step;
                try
                {
                    double y = EvaluateFunction(function, x);
                    functionPoints.Add(new PointF((float)x, (float)y));
                }
                catch
                {
                    
                }
            }
        }

        
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtA.Text) ||
                string.IsNullOrWhiteSpace(txtB.Text) ||
                string.IsNullOrWhiteSpace(txtE.Text) ||
                string.IsNullOrWhiteSpace(txtFunction.Text))
            {
                MessageBox.Show("Все поля должны быть заполнены", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!double.TryParse(txtA.Text, out _) ||
                !double.TryParse(txtB.Text, out _) ||
                !double.TryParse(txtE.Text, out _))
            {
                MessageBox.Show("Параметры a, b, e должны быть вещественными числами", "Ошибка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private (double minimumPoint, int iterations, DataTable iterationsTable) DichotomyMethod(double a, double b, double epsilon, string function)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Итерация", typeof(int));
            table.Columns.Add("a", typeof(double));
            table.Columns.Add("b", typeof(double));
            table.Columns.Add("x1", typeof(double));
            table.Columns.Add("x2", typeof(double));
            table.Columns.Add("f(x1)", typeof(double));
            table.Columns.Add("f(x2)", typeof(double));

            int iteration = 0;
            double x1, x2, f1, f2;

            while (Math.Abs(b - a) > epsilon)
            {
                iteration++;

                x1 = (a + b - epsilon / 3) / 2;
                x2 = (a + b + epsilon / 3) / 2;

                f1 = EvaluateFunction(function, x1);
                f2 = EvaluateFunction(function, x2);

                table.Rows.Add(iteration, Math.Round(a, 6), Math.Round(b, 6),
                    Math.Round(x1, 6), Math.Round(x2, 6), Math.Round(f1, 6), Math.Round(f2, 6));

                if (f1 < f2)
                    b = x2;
                else
                    a = x1;
            }

            double minimumPoint = (a + b) / 2;
            return (minimumPoint, iteration, table);
        }

        private double EvaluateFunction(string function, double x)
        {
            function = function.Replace(" ", "").ToLower();

            function = function.Replace("sin", "Math.Sin")
                             .Replace("cos", "Math.Cos")
                             .Replace("tan", "Math.Tan")
                             .Replace("exp", "Math.Exp")
                             .Replace("log", "Math.Log")
                             .Replace("sqrt", "Math.Sqrt")
                             .Replace("abs", "Math.Abs")
                             .Replace("pow", "Math.Pow");

            using (DataTable table = new DataTable())
            {
                string expression = function.Replace("x", x.ToString().Replace(",", "."));
                try
                {
                    var result = table.Compute(expression, "");
                    return Convert.ToDouble(result);
                }
                catch
                {
                    throw new ArgumentException("Некорректное выражение функции");
                }
            }
        }

        private void DisplayResults((double minimumPoint, int iterations, DataTable iterationsTable) result)
        {
            double funcValue = EvaluateFunction(txtFunction.Text, result.minimumPoint);
            lblResult.Text = $"Минимум функции: x = {result.minimumPoint:F6}, " +
                           $"f(x) = {funcValue:F6}, " +
                           $"Итераций: {result.iterations}";

            dataGridView.DataSource = result.iterationsTable;
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            txtA.Clear();
            txtB.Clear();
            txtE.Clear();
            txtFunction.Clear();
            lblResult.Text = "";
            dataGridView.DataSource = null;
            functionPoints.Clear();
            minimumPoint = PointF.Empty;
            chartPanel.Invalidate();
        }
    }
}