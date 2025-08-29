using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Spamtonouyeaqricolohaces
{
    public partial class Form1 : Form
    {
        private int n;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtN.Text, out n) || n <= 0)
            {
                MessageBox.Show("Ingrese un tamaño válido (entero positivo).");
                return;
            }

            // Generar DataGridView para A
            dgvMatriz.Columns.Clear();
            dgvMatriz.Rows.Clear();
            for (int j = 0; j < n; j++)
                dgvMatriz.Columns.Add("col" + j, $"x{j + 1}");
            dgvMatriz.Rows.Add(n);

            // Generar DataGridView para b
            dgvVectorB.Columns.Clear();
            dgvVectorB.Rows.Clear();
            dgvVectorB.Columns.Add("b", "b");
            dgvVectorB.Rows.Add(n);
        }

        private void btnResolver_Click(object sender, EventArgs e)
        {
            double[,] A = new double[n, n];
            double[] B = new double[n];

            // Leer A
            try
            {
                for (int i = 0; i < n; i++)
                    for (int j = 0; j < n; j++)
                        A[i, j] = Convert.ToDouble(dgvMatriz.Rows[i].Cells[j].Value);

                for (int i = 0; i < n; i++)
                    B[i] = Convert.ToDouble(dgvVectorB.Rows[i].Cells[0].Value);
            }
            catch
            {
                MessageBox.Show("Verifique que todos los valores sean números válidos.");
                return;
            }

            // Calcular inversa
            double[,] Ainv = CalcularInversa(A, n);
            if (Ainv == null)
            {
                txtResultado.Text = "Error: la matriz es singular, no tiene inversa.";
                return;
            }

            // Multiplicar Ainv*B para obtener X
            double[] X = new double[n];
            for (int i = 0; i < n; i++)
            {
                double suma = 0;
                for (int j = 0; j < n; j++)
                    suma += Ainv[i, j] * B[j];
                X[i] = suma;
            }

            // Mostrar resultados
            string res = "Matriz inversa A⁻¹:\r\n";
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                    res += $"{Ainv[i, j]:F4}\t";
                res += "\r\n";
            }

            res += "\r\nSolución X = A⁻¹ * B:\r\n";
            for (int i = 0; i < n; i++)
                res += $"x{i + 1} = {X[i]:F6}\r\n";

            txtResultado.Text = res;
        }

        private double[,] CalcularInversa(double[,] A, int n)
        {
            // Copia de A con identidad
            double[,] m = new double[n, 2 * n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    m[i, j] = A[i, j];
            for (int i = 0; i < n; i++)
                m[i, n + i] = 1;

            // Gauss–Jordan
            for (int i = 0; i < n; i++)
            {
                // Pivote
                if (Math.Abs(m[i, i]) < 1e-10)
                {
                    bool permutado = false;
                    for (int k = i + 1; k < n; k++)
                    {
                        if (Math.Abs(m[k, i]) > 1e-10)
                        {
                            // Intercambiar filas
                            for (int j = 0; j < 2 * n; j++)
                            {
                                double temp = m[i, j];
                                m[i, j] = m[k, j];
                                m[k, j] = temp;
                            }
                            permutado = true;
                            break;
                        }
                    }
                    if (!permutado) return null; // Singular
                }

                // Normalizar fila pivote
                double pivote = m[i, i];
                for (int j = 0; j < 2 * n; j++)
                    m[i, j] /= pivote;

                // Eliminar otros elementos en columna i
                for (int k = 0; k < n; k++)
                {
                    if (k == i) continue;
                    double factor = m[k, i];
                    for (int j = 0; j < 2 * n; j++)
                        m[k, j] -= factor * m[i, j];
                }
            }

            // Extraer inversa
            double[,] Ainv = new double[n, n];
            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                    Ainv[i, j] = m[i, n + j];

            return Ainv;
        }
    }
}
