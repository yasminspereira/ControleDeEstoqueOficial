namespace ControleDeEstoqueOficial
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.TextBox txtPreco;
        private System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Button btnIncrementar;
        private System.Windows.Forms.Button btnDecrementar;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.Label lblPreco;
        private System.Windows.Forms.Label lblQuantidade;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.txtPreco = new System.Windows.Forms.TextBox();
            this.txtQuantidade = new System.Windows.Forms.TextBox();
            this.btnCadastrar = new System.Windows.Forms.Button();
            this.btnIncrementar = new System.Windows.Forms.Button();
            this.btnDecrementar = new System.Windows.Forms.Button();
            this.lblNome = new System.Windows.Forms.Label();
            this.lblPreco = new System.Windows.Forms.Label();
            this.lblQuantidade = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // DataGridView
            this.dataGridView1.Location = new System.Drawing.Point(12, 150);
            this.dataGridView1.Size = new System.Drawing.Size(560, 250);
            this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Columns.Add("Nome", "Nome");
            this.dataGridView1.Columns.Add("Preco", "Preço");
            this.dataGridView1.Columns.Add("Quantidade", "Quantidade");

            // Labels
            this.lblNome.Text = "Nome:";
            this.lblNome.Location = new System.Drawing.Point(12, 20);

            this.lblPreco.Text = "Preço:";
            this.lblPreco.Location = new System.Drawing.Point(200, 20);

            this.lblQuantidade.Text = "Quantidade:";
            this.lblQuantidade.Location = new System.Drawing.Point(370, 20);

            // TextBoxes
            this.txtNome.Location = new System.Drawing.Point(70, 20);
            this.txtNome.Size = new System.Drawing.Size(120, 20);

            this.txtPreco.Location = new System.Drawing.Point(250, 20);
            this.txtPreco.Size = new System.Drawing.Size(100, 20);

            this.txtQuantidade.Location = new System.Drawing.Point(460, 20);
            this.txtQuantidade.Size = new System.Drawing.Size(100, 20);

            // Buttons
            this.btnCadastrar.Text = "Cadastrar";
            this.btnCadastrar.Location = new System.Drawing.Point(12, 60);
            this.btnCadastrar.Click += new System.EventHandler(this.btnCadastrar_Click);

            this.btnIncrementar.Text = "Incrementar";
            this.btnIncrementar.Location = new System.Drawing.Point(120, 60);
            this.btnIncrementar.Click += new System.EventHandler(this.btnIncrementar_Click);

            this.btnDecrementar.Text = "Decrementar";
            this.btnDecrementar.Location = new System.Drawing.Point(240, 60);
            this.btnDecrementar.Click += new System.EventHandler(this.btnDecrementar_Click);

            // Form1
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.txtPreco);
            this.Controls.Add(this.txtQuantidade);
            this.Controls.Add(this.btnCadastrar);
            this.Controls.Add(this.btnIncrementar);
            this.Controls.Add(this.btnDecrementar);
            this.Controls.Add(this.lblNome);
            this.Controls.Add(this.lblPreco);
            this.Controls.Add(this.lblQuantidade);
            this.Text = "Controle de Estoque";

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}