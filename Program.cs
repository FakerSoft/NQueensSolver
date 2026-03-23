using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NQueensSolver
{
    public partial class MainForm : Form
    {
        private int N = 8;
        private List<int[]> solutions = new List<int[]>();
        private int currentSolutionIndex = 0;
        private Panel boardPanel;
        private NumericUpDown numN;
        private Button btnSolve;
        private Button btnPrev;
        private Button btnNext;
        private Button btnManualMode;
        private Button btnClear;
        private StatusStrip statusBar;
        private ToolStripStatusLabel statusLabel;
        private bool manualMode = false;
        private bool[,] boardState;
        private List<Tuple<Point, Point>> threatLines = new List<Tuple<Point, Point>>();
        private int cellSize = 40;

        public MainForm()
        {
            InitializeComponent();
            this.Text = "N-Queens Solver - Backtracking Only";
            this.Size = new Size(900, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Arial", 10, FontStyle.Regular);
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.Resize += MainForm_Resize;
        }

        private void InitializeComponent()
        {
            // لوحة التحكم
            Panel controlPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.FromArgb(50, 50, 70),
                Padding = new Padding(10)
            };

            // عناصر التحكم
            Label lblN = new Label
            {
                Text = "عدد الملكات (N):",
                Location = new Point(20, 20),
                AutoSize = true,
                ForeColor = Color.White
            };

            numN = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 16,
                Value = N,
                Location = new Point(150, 18),
                Width = 70,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.Navy
            };

            btnSolve = new Button
            {
                Text = "حل تلقائي",
                Location = new Point(250, 15),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSolve.FlatAppearance.BorderSize = 0;

            btnPrev = new Button
            {
                Text = "السابق",
                Location = new Point(370, 15),
                Size = new Size(80, 35),
                Enabled = false,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnPrev.FlatAppearance.BorderSize = 0;

            btnNext = new Button
            {
                Text = "التالي",
                Location = new Point(470, 15),
                Size = new Size(80, 35),
                Enabled = false,
                BackColor = Color.FromArgb(70, 130, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnNext.FlatAppearance.BorderSize = 0;

            btnManualMode = new Button
            {
                Text = "الوضع اليدوي",
                Location = new Point(570, 15),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(50, 150, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnManualMode.FlatAppearance.BorderSize = 0;

            btnClear = new Button
            {
                Text = "مسح",
                Location = new Point(710, 15),
                Size = new Size(80, 35),
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnClear.FlatAppearance.BorderSize = 0;

            Label lblTitle = new Label
            {
                Text = "جميع الحقوق محفوظة لدي فاكر",
                Location = new Point(20, 110),
                AutoSize = true,
                Font = new Font("Arial", 14, FontStyle.Bold),
                ForeColor = Color.White
            };

          
            statusBar = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusBar.Items.Add(statusLabel);
            statusBar.BackColor = Color.FromArgb(60, 60, 80);
            statusBar.ForeColor = Color.White;

         
            boardPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };
            boardPanel.Paint += BoardPanel_Paint;
            boardPanel.MouseClick += BoardPanel_MouseClick;

           
            controlPanel.Controls.Add(lblN);
            controlPanel.Controls.Add(numN);
            controlPanel.Controls.Add(btnSolve);
            controlPanel.Controls.Add(btnPrev);
            controlPanel.Controls.Add(btnNext);
            controlPanel.Controls.Add(btnManualMode);
            controlPanel.Controls.Add(btnClear);
            controlPanel.Controls.Add(lblTitle);

            this.Controls.Add(controlPanel);
            this.Controls.Add(boardPanel);
            this.Controls.Add(statusBar);

           
            numN.ValueChanged += (s, e) =>
            {
                N = (int)numN.Value;
                InitializeBoardState();
                boardPanel.Invalidate();
                UpdateStatus("تم تغيير حجم الرقعة. يمكنك البدء بوضع الملكات يدويًا.");
            };

            btnSolve.Click += (s, e) => Solve();
            btnPrev.Click += (s, e) => ShowPreviousSolution();
            btnNext.Click += (s, e) => ShowNextSolution();
            btnManualMode.Click += (s, e) =>
            {
                manualMode = true;
                solutions.Clear();
                currentSolutionIndex = 0;
                btnPrev.Enabled = false;
                btnNext.Enabled = false;
                boardPanel.Invalidate();
                UpdateStatus("الوضع اليدوي: انقر على الخلايا لوضع/إزالة الملكات.");
            };

            btnClear.Click += (s, e) =>
            {
                InitializeBoardState();
                threatLines.Clear();
                boardPanel.Invalidate();
                UpdateStatus("تم مسح الرقعة. يمكنك البدء من جديد.");
            };

         
            InitializeBoardState();
            UpdateStatus("جاهز. اختر N واضغط حل أو استخدم الوضع اليدوي.");
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
       
            cellSize = CalculateOptimalCellSize();
            boardPanel.Invalidate();
        }

        private int CalculateOptimalCellSize()
        {
         
            int maxWidth = boardPanel.ClientSize.Width / Math.Max(1, N);
            int maxHeight = boardPanel.ClientSize.Height / Math.Max(1, N);

  
            int minSize = 30;
            int maxSize = 70;

            int size = Math.Min(maxWidth, maxHeight);
            return Math.Min(maxSize, Math.Max(minSize, size));
        }

        private void InitializeBoardState()
        {
            boardState = new bool[N, N];
            threatLines.Clear();
        }

        private void BoardPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (!manualMode) return;

    
            int totalWidth = N * cellSize;
            int totalHeight = N * cellSize;
            int centerX = (boardPanel.ClientSize.Width - totalWidth) / 2;
            int centerY = (boardPanel.ClientSize.Height - totalHeight) / 2;

            int adjustedX = e.X - centerX - boardPanel.AutoScrollPosition.X;
            int adjustedY = e.Y - centerY - boardPanel.AutoScrollPosition.Y;

            int col = adjustedX / cellSize;
            int row = adjustedY / cellSize;

            if (col >= 0 && col < N && row >= 0 && row < N)
            {
    
                boardState[col, row] = !boardState[col, row];

       
                CheckThreats();

                boardPanel.Invalidate();
                UpdateStatus($"تم {(boardState[col, row] ? "وضع" : "إزالة")} ملكة في العمود {col + 1}, الصف {row + 1}");
            }
        }

        private void CheckThreats()
        {
            threatLines.Clear();
            List<Point> queens = new List<Point>();

 
            for (int c = 0; c < N; c++)
            {
                for (int r = 0; r < N; r++)
                {
                    if (boardState[c, r])
                        queens.Add(new Point(c, r));
                }
            }


            for (int i = 0; i < queens.Count; i++)
            {
                for (int j = i + 1; j < queens.Count; j++)
                {
                    Point q1 = queens[i];
                    Point q2 = queens[j];


                    if (q1.X == q2.X || q1.Y == q2.Y || Math.Abs(q1.X - q2.X) == Math.Abs(q1.Y - q2.Y))
                    {
                        threatLines.Add(new Tuple<Point, Point>(q1, q2));
                    }
                }
            }
        }

        private void BoardPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

            int totalWidth = N * cellSize;
            int totalHeight = N * cellSize;

    
            int centerX = (boardPanel.ClientSize.Width - totalWidth) / 2;
            int centerY = (boardPanel.ClientSize.Height - totalHeight) / 2;

       boardPanel.AutoScrollMinSize = new Size(totalWidth, totalHeight);

        
            int offsetX = boardPanel.AutoScrollPosition.X;
            int offsetY = boardPanel.AutoScrollPosition.Y;

                 int finalX = centerX + offsetX;
            int finalY = centerY + offsetY;

         
            if (totalWidth > boardPanel.ClientSize.Width) finalX = offsetX;
            if (totalHeight > boardPanel.ClientSize.Height) finalY = offsetY;

              g.Clear(Color.White);

         
            for (int col = 0; col < N; col++)
            {
                for (int row = 0; row < N; row++)
                {
                    Rectangle rect = new Rectangle(
                        finalX + col * cellSize,
                        finalY + row * cellSize,
                        cellSize,
                        cellSize
                    );

                    Color cellColor = (col + row) % 2 == 0 ?
                        Color.FromArgb(240, 217, 181) :
                        Color.FromArgb(181, 136, 99);

                    using (Brush brush = new SolidBrush(cellColor))
                    {
                        g.FillRectangle(brush, rect);
                    }

                   
                    g.DrawRectangle(Pens.Black, rect);

               
                    if (manualMode && boardState[col, row])
                    {
                        DrawQueen(g, rect, Color.Red);
                    }
                 
                    else if (!manualMode && solutions.Count > 0 && currentSolutionIndex < solutions.Count)
                    {
                        int[] sol = solutions[currentSolutionIndex];
                        if (sol[col] == row)
                        {
                            DrawQueen(g, rect, Color.Blue);
                        }
                    }
                }
            }

          
            if (manualMode && threatLines.Count > 0)
            {
                using (Pen threatPen = new Pen(Color.Red, 3))
                {
                    threatPen.EndCap = LineCap.ArrowAnchor;

                    foreach (var threat in threatLines)
                    {
                        Point q1 = threat.Item1;
                        Point q2 = threat.Item2;

                        int x1 = finalX + q1.X * cellSize + cellSize / 2;
                        int y1 = finalY + q1.Y * cellSize + cellSize / 2;
                        int x2 = finalX + q2.X * cellSize + cellSize / 2;
                        int y2 = finalY + q2.Y * cellSize + cellSize / 2;

                        g.DrawLine(threatPen, x1, y1, x2, y2);
                    }
                }
            }

   
            using (Font labelFont = new Font("Arial", 10, FontStyle.Bold))
            using (Brush labelBrush = new SolidBrush(Color.Black))
            {
          
                for (int col = 0; col < N; col++)
                {
                    string label = (col + 1).ToString();
                    SizeF size = g.MeasureString(label, labelFont);
                    float x = finalX + col * cellSize + (cellSize - size.Width) / 2;
                    float y = finalY - 20;
                    g.DrawString(label, labelFont, labelBrush, x, y);
                }

                // تسميات الصفوف
                for (int row = 0; row < N; row++)
                {
                    string label = (row + 1).ToString();
                    SizeF size = g.MeasureString(label, labelFont);
                    float x = finalX - 25;
                    float y = finalY + row * cellSize + (cellSize - size.Height) / 2;
                    g.DrawString(label, labelFont, labelBrush, x, y);
                }
            }
        }

        private void DrawQueen(Graphics g, Rectangle rect, Color queenColor)
        {
            int padding = 5;
            Rectangle queenRect = new Rectangle(
                rect.Left + padding,
                rect.Top + padding,
                rect.Width - 2 * padding,
                rect.Height - 2 * padding
            );


            Point[] crownPoints = {
                new Point(queenRect.Left + queenRect.Width / 2, queenRect.Top),
                new Point(queenRect.Right, queenRect.Top + queenRect.Height / 3),
                new Point(queenRect.Right - queenRect.Width / 4, queenRect.Bottom),
                new Point(queenRect.Left + queenRect.Width / 2, queenRect.Top + queenRect.Height / 2),
                new Point(queenRect.Left + queenRect.Width / 4, queenRect.Bottom),
                new Point(queenRect.Left, queenRect.Top + queenRect.Height / 3)
            };

            using (Brush brush = new SolidBrush(queenColor))
            {
                g.FillPolygon(brush, crownPoints);
            }
            g.DrawPolygon(Pens.Black, crownPoints);

            Rectangle baseRect = new Rectangle(
                queenRect.Left,
                queenRect.Bottom - queenRect.Height / 4,
                queenRect.Width,
                queenRect.Height / 4
            );
            g.FillRectangle(Brushes.Gold, baseRect);
            g.DrawRectangle(Pens.Black, baseRect);
        }

        private async void Solve()
        {
            solutions.Clear();
            currentSolutionIndex = 0;
            btnSolve.Enabled = false;
            btnPrev.Enabled = false;
            btnNext.Enabled = false;
            manualMode = false;
            threatLines.Clear();
            boardPanel.Invalidate();

            UpdateStatus("جاري البحث عن الحلول باستخدام Backtracking...");

            await Task.Run(() =>
            {
                SolveWithBacktracking(new int[N], 0);
            });

            btnSolve.Enabled = true;

            if (solutions.Count > 0)
            {
                currentSolutionIndex = 0;
                DisplaySolution(solutions[0]);
                btnPrev.Enabled = false;
                btnNext.Enabled = solutions.Count > 1;
                UpdateStatus($"تم العثور على {solutions.Count} حلول. عرض الحل 1 من {solutions.Count}.");
            }
            else
            {
                UpdateStatus("لا يوجد حل!");
            }
        }

     
        private void SolveWithBacktracking(int[] board, int col)
        {
            if (col >= N)
            {
                lock (solutions) solutions.Add((int[])board.Clone());
                return;
            }

            for (int row = 0; row < N; row++)
            {
                if (IsSafe(board, col, row))
                {
                    board[col] = row;
                    SolveWithBacktracking(board, col + 1);
                }
            }
        }

  
        private bool IsSafe(int[] board, int col, int row)
        {
            for (int i = 0; i < col; i++)
            {
                if (board[i] == row) return false;
                if (Math.Abs(board[i] - row) == Math.Abs(i - col)) return false;
            }
            return true;
        }


        private void DisplaySolution(int[] solution)
        {
            InitializeBoardState();
            for (int col = 0; col < N; col++)
            {
                int row = solution[col];
                boardState[col, row] = true;
            }
            boardPanel.Invalidate();
        }

   
        private void ShowPreviousSolution()
        {
            if (solutions.Count == 0) return;
            currentSolutionIndex = (currentSolutionIndex - 1 + solutions.Count) % solutions.Count;
            DisplaySolution(solutions[currentSolutionIndex]);
            UpdateStatus($"عرض الحل {currentSolutionIndex + 1} من {solutions.Count}.");

            btnPrev.Enabled = currentSolutionIndex > 0;
            btnNext.Enabled = true;
        }

        private void ShowNextSolution()
        {
            if (solutions.Count == 0) return;
            currentSolutionIndex = (currentSolutionIndex + 1) % solutions.Count;
            DisplaySolution(solutions[currentSolutionIndex]);
            UpdateStatus($"عرض الحل {currentSolutionIndex + 1} من {solutions.Count}.");

            btnPrev.Enabled = true;
            btnNext.Enabled = currentSolutionIndex < solutions.Count - 1;
        }

        private void UpdateStatus(string message)
        {
            statusLabel.Text = message;
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
