using System;
using System.Windows.Forms;

namespace ControleDeEstoqueOficial
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent(); // chama o Designer
        }

        // Evento do botão cadastrar
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
                string.IsNullOrWhiteSpace(txtPreco.Text) ||
                string.IsNullOrWhiteSpace(txtQuantidade.Text))
            {
                MessageBox.Show("Preencha todos os campos antes de cadastrar.");
                return;
            }

            if (!decimal.TryParse(txtPreco.Text, out decimal preco) ||
                !int.TryParse(txtQuantidade.Text, out int quantidade))
            {
                MessageBox.Show("Preço ou quantidade inválidos.");
                return;
            }

            dataGridView1.Rows.Add(txtNome.Text, preco, quantidade);

            txtNome.Clear();
            txtPreco.Clear();
            txtQuantidade.Clear();
        }

        // Evento do botão incrementar
        private void btnIncrementar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                int quantidade = Convert.ToInt32(row.Cells[2].Value);
                row.Cells[2].Value = quantidade + 1;
            }
            else
            {
                MessageBox.Show("Selecione um produto para incrementar.");
            }
        }

        // Evento do botão decrementar
        private void btnDecrementar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                int quantidade = Convert.ToInt32(row.Cells[2].Value);

                if (quantidade > 0)
                    row.Cells[2].Value = quantidade - 1;
                else
                    MessageBox.Show("A quantidade já está em zero.");
            }
            else
            {
                MessageBox.Show("Selecione um produto para decrementar.");
            }
        }
    }
}