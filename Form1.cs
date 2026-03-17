using System;
using System.Windows.Forms;

namespace osnoviyprogrammin10
{
    public partial class Form1 : Form
    {
        private int n, m;
        private int[,] matrix;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        
            GenerateMatrix();
        }
                private void btnGenerate_Click(object sender, EventArgs e)
        {
            GenerateMatrix();
        }
        private void GenerateMatrix()
        {
            try
            {
                n = random.Next(2, 6); 
                m = random.Next(3, 7); 
                matrix = new int[n, m];
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        matrix[i, j] = random.Next(-100, 101);
                    }
                }
                DisplayMatrix();
                lblSize.Text = $"Размер матрицы: {n} × {m}";
                txtResult.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации матрицы: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DisplayMatrix()
        {
            dataGridViewMatrix.Rows.Clear();
            dataGridViewMatrix.Columns.Clear();
            dataGridViewMatrix.RowCount = n;
            dataGridViewMatrix.ColumnCount = m;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Value = matrix[i, j].ToString();
                }
            }

            dataGridViewMatrix.AutoResizeColumns();
            dataGridViewMatrix.AutoResizeRows();
        }
        private void btnFindSaddlePoints_Click(object sender, EventArgs e)
        {
            try
            {
                if (matrix == null)
                {
                    MessageBox.Show("Сначала сгенерируйте матрицу!", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                FindSaddlePoints();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске седловых точек: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FindSaddlePoints()
        {
            txtResult.Clear();
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                int minInRow = matrix[i, 0];
                for (int j = 1; j < m; j++)
                {
                    if (matrix[i, j] < minInRow)
                    {
                        minInRow = matrix[i, j];
                    }
                }
                
                for (int j = 0; j < m; j++)
                {
                    if (matrix[i, j] == minInRow)
                    {
                        bool isMaxInColumn = true;
                        for (int k = 0; k < n; k++)
                        {
                            if (matrix[k, j] > matrix[i, j])
                            {
                                isMaxInColumn = false;
                                break;
                            }
                        }

                        if (isMaxInColumn)
                        {
                            found = true;
                            txtResult.AppendText($"Седловая точка: [{i + 1}, {j + 1}] = {matrix[i, j]}\r\n");
                            HighlightCell(i, j);
                        }
                    }
                }
            }

            if (!found)
            {
                txtResult.Text = "Седловых точек нет";
            }
            else
            {
                txtResult.AppendText("\r\nВсе седловые точки выделены зеленым цветом.");
            }
        }
        private void HighlightCell(int row, int col)
        {
            if (dataGridViewMatrix.Rows[row].Cells[col] is DataGridViewCell cell)
            {
                cell.Style.BackColor = System.Drawing.Color.LightGreen;
                cell.Style.ForeColor = System.Drawing.Color.Black;
                cell.Style.Font = new System.Drawing.Font(dataGridViewMatrix.Font, System.Drawing.FontStyle.Bold);
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    dataGridViewMatrix.Rows[i].Cells[j].Style.BackColor = System.Drawing.Color.White;
                    dataGridViewMatrix.Rows[i].Cells[j].Style.ForeColor = System.Drawing.Color.Black;
                    dataGridViewMatrix.Rows[i].Cells[j].Style.Font = new System.Drawing.Font(dataGridViewMatrix.Font, System.Drawing.FontStyle.Regular);
                }
            }
            txtResult.Clear();
        }
    }
}