namespace cadastro_produtos
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNomeProduto = new TextBox();
            label2 = new Label();
            picImagemProduto = new PictureBox();
            label3 = new Label();
            cmbCategoriaProduto = new ComboBox();
            gpbSituacao = new GroupBox();
            rbDesativado = new RadioButton();
            rdAtivado = new RadioButton();
            label4 = new Label();
            txtPreco = new TextBox();
            label5 = new Label();
            txtQuantidade = new TextBox();
            btnSelecionarArquivo = new Button();
            FDialogImgProduto = new OpenFileDialog();
            btnSalvar = new Button();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            listaDeProdutosToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).BeginInit();
            gpbSituacao.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(109, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome do produto:";
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Location = new Point(12, 54);
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(464, 23);
            txtNomeProduto.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(507, 26);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 2;
            label2.Text = "Imagem:";
            // 
            // picImagemProduto
            // 
            picImagemProduto.BackColor = SystemColors.ControlLight;
            picImagemProduto.Location = new Point(498, 54);
            picImagemProduto.Name = "picImagemProduto";
            picImagemProduto.Size = new Size(151, 153);
            picImagemProduto.SizeMode = PictureBoxSizeMode.StretchImage;
            picImagemProduto.TabIndex = 3;
            picImagemProduto.TabStop = false;
            picImagemProduto.Click += picImagemProduto_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(12, 103);
            label3.Name = "label3";
            label3.Size = new Size(63, 15);
            label3.TabIndex = 4;
            label3.Text = "Categoria:";
            // 
            // cmbCategoriaProduto
            // 
            cmbCategoriaProduto.FormattingEnabled = true;
            cmbCategoriaProduto.Items.AddRange(new object[] { "", "Computadores e Notebook", "Periféricos", "Armazenamento", "Áudio e Vídeo", "Componentes de Hardware" });
            cmbCategoriaProduto.Location = new Point(12, 125);
            cmbCategoriaProduto.Name = "cmbCategoriaProduto";
            cmbCategoriaProduto.Size = new Size(197, 23);
            cmbCategoriaProduto.TabIndex = 5;
            cmbCategoriaProduto.SelectedIndexChanged += cmbCategoriaProduto_SelectedIndexChanged;
            // 
            // gpbSituacao
            // 
            gpbSituacao.Controls.Add(rbDesativado);
            gpbSituacao.Controls.Add(rdAtivado);
            gpbSituacao.Location = new Point(215, 103);
            gpbSituacao.Name = "gpbSituacao";
            gpbSituacao.Size = new Size(261, 45);
            gpbSituacao.TabIndex = 6;
            gpbSituacao.TabStop = false;
            gpbSituacao.Text = "Situação";
            gpbSituacao.Enter += gpbSituacao_Enter;
            // 
            // rbDesativado
            // 
            rbDesativado.AutoSize = true;
            rbDesativado.Location = new Point(121, 17);
            rbDesativado.Name = "rbDesativado";
            rbDesativado.Size = new Size(83, 19);
            rbDesativado.TabIndex = 1;
            rbDesativado.TabStop = true;
            rbDesativado.Text = "Desativado";
            rbDesativado.UseVisualStyleBackColor = true;
            // 
            // rdAtivado
            // 
            rdAtivado.AutoSize = true;
            rdAtivado.Location = new Point(23, 17);
            rdAtivado.Name = "rdAtivado";
            rdAtivado.Size = new Size(66, 19);
            rdAtivado.TabIndex = 0;
            rdAtivado.TabStop = true;
            rdAtivado.Text = "Ativado";
            rdAtivado.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 179);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 7;
            label4.Text = "Preço:";
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(189, 235);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(175, 23);
            txtPreco.TabIndex = 8;
            txtPreco.Text = "0";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(215, 179);
            label5.Name = "label5";
            label5.Size = new Size(74, 15);
            label5.TabIndex = 9;
            label5.Text = "Quantidade:";
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(215, 206);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(180, 23);
            txtQuantidade.TabIndex = 10;
            txtQuantidade.Text = "0";
            // 
            // btnSelecionarArquivo
            // 
            btnSelecionarArquivo.BackColor = SystemColors.ControlLight;
            btnSelecionarArquivo.Location = new Point(498, 213);
            btnSelecionarArquivo.Name = "btnSelecionarArquivo";
            btnSelecionarArquivo.Size = new Size(151, 23);
            btnSelecionarArquivo.TabIndex = 11;
            btnSelecionarArquivo.Text = "Selecionar";
            btnSelecionarArquivo.UseVisualStyleBackColor = false;
            btnSelecionarArquivo.Click += btnSelecionarArquivo_Click;
            // 
            // FDialogImgProduto
            // 
            FDialogImgProduto.FileName = "openFileDialog1";
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.HotTrack;
            btnSalvar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.ForeColor = SystemColors.ButtonHighlight;
            btnSalvar.Location = new Point(15, 285);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(106, 40);
            btnSalvar.TabIndex = 12;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(672, 24);
            menuStrip1.TabIndex = 13;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { listaDeProdutosToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(50, 20);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // listaDeProdutosToolStripMenuItem
            // 
            listaDeProdutosToolStripMenuItem.Name = "listaDeProdutosToolStripMenuItem";
            listaDeProdutosToolStripMenuItem.Size = new Size(180, 22);
            listaDeProdutosToolStripMenuItem.Text = "Lista de produtos";
            listaDeProdutosToolStripMenuItem.Click += listaDeProdutosToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(672, 340);
            Controls.Add(btnSalvar);
            Controls.Add(btnSelecionarArquivo);
            Controls.Add(txtQuantidade);
            Controls.Add(label5);
            Controls.Add(txtPreco);
            Controls.Add(label4);
            Controls.Add(gpbSituacao);
            Controls.Add(cmbCategoriaProduto);
            Controls.Add(label3);
            Controls.Add(picImagemProduto);
            Controls.Add(label2);
            Controls.Add(txtNomeProduto);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "                                                                                                  ";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).EndInit();
            gpbSituacao.ResumeLayout(false);
            gpbSituacao.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNomeProduto;
        private Label label2;
        private PictureBox picImagemProduto;
        private Label label3;
        private ComboBox cmbCategoriaProduto;
        private GroupBox gpbSituacao;
        private RadioButton rbDesativado;
        private RadioButton rdAtivado;
        private Label label4;
        private TextBox txtPreco;
        private Label label5;
        private TextBox txtQuantidade;
        private Button btnSelecionarArquivo;
        private OpenFileDialog FDialogImgProduto;
        private Button btnSalvar;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem listaDeProdutosToolStripMenuItem;
    }
}
