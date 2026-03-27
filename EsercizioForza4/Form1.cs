using System;
using System.Drawing;
using System.Windows.Forms;

namespace EsercizioForza4
{
    public partial class Form1 : Form
    {
        int righe = 6;
        int colonne = 7;
        int[,] matrice = new int[6, 7];
        bool turno = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = colonne;
            dataGridView1.RowCount = righe;

            foreach (DataGridViewColumn col in dataGridView1.Columns)
            {
                col.SortMode = DataGridViewColumnSortMode.NotSortable;
                col.Width = 50;  
            }

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                row.Height = 50;  
            }

            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullColumnSelect;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.ColumnHeadersVisible = false;  
            dataGridView1.ReadOnly = true;
            dataGridView1.ScrollBars = ScrollBars.None; 
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1 .AllowUserToResizeRows = false;
        }
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int i = e.ColumnIndex; 

            for (int j = dataGridView1.Rows.Count - 1; j >= 0; j--)
            {
                if (dataGridView1.Rows[j].Cells[i].Style.BackColor == Color.Empty)
                {
                    if (!turno)
                    {
                        dataGridView1.Rows[j].Cells[i].Style.BackColor = Color.Red;
                        matrice[j, i] = 1;
                        turno = true;
                    }
                    else
                    {
                        dataGridView1.Rows[j].Cells[i].Style.BackColor = Color.Blue;
                        matrice[j, i] = 2;
                        turno = false;
                    }

                    dataGridView1.ClearSelection();

                    int vincitore = ControlloVittoria();
                    if (vincitore != 0)
                    {
                        MessageBox.Show($"Ha vinto il giocatore {(vincitore == 1 ? "ROSSO" : "BLU")}!");
                        ResetGioco();
                    }

                    break;
                }
            }
        }
        private int ControlloVittoria()
        {
            for (int r = 0; r < righe; r++)
            {
                for (int c = 0; c <= colonne - 4; c++)
                {
                    int val = matrice[r, c];
                    if (val != 0 && val == matrice[r, c + 1] && val == matrice[r, c + 2] && val == matrice[r, c + 3])
                        return val;
                }
            }

            for (int c = 0; c < colonne; c++)
            {
                for (int r = 0; r <= righe - 4; r++)
                {
                    int val = matrice[r, c];
                    if (val != 0 && val == matrice[r + 1, c] && val == matrice[r + 2, c] && val == matrice[r + 3, c])
                        return val;
                }
            }

            for (int r = 0; r <= righe - 4; r++)
            {
                for (int c = 0; c <= colonne - 4; c++)
                {
                    int val = matrice[r, c];
                    if (val != 0 && val == matrice[r + 1, c + 1] && val == matrice[r + 2, c + 2] && val == matrice[r + 3, c + 3])
                        return val;
                }
            }

            for (int r = 3; r < righe; r++)
            {
                for (int c = 0; c <= colonne - 4; c++)
                {
                    int val = matrice[r, c];
                    if (val != 0 && val == matrice[r - 1, c + 1] && val == matrice[r - 2, c + 2] && val == matrice[r - 3, c + 3])
                        return val;
                }
            }

            return 0;
        }
    private void ResetGioco()
        {
            matrice = new int[righe, colonne];
            turno = false;

            foreach (DataGridViewRow riga in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in riga.Cells)
                {
                    cell.Style.BackColor = Color.Empty;
                }
            }
            dataGridView1.ClearSelection();
        }
    }
}