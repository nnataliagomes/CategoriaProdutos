namespace CadastroProdutos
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtNomeProduto = new TextBox();
            txtQuantidade = new TextBox();
            txtPreco = new TextBox();
            groupBox1 = new GroupBox();
            rbDesativado = new RadioButton();
            rbAtivado = new RadioButton();
            picImagemProduto = new PictureBox();
            label5 = new Label();
            btnSelecionarArquivo = new Button();
            btnSalvar = new Button();
            cmbCategoria = new ComboBox();
            fDialogImgProduto = new OpenFileDialog();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 18);
            label1.Name = "label1";
            label1.Size = new Size(121, 15);
            label1.TabIndex = 0;
            label1.Text = "NOME DO PRODUTO:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 182);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 1;
            label2.Text = "QUANTIDADE:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(201, 182);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 2;
            label3.Text = "PREÇO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(16, 92);
            label4.Name = "label4";
            label4.Size = new Size(72, 15);
            label4.TabIndex = 3;
            label4.Text = "CATEGORIA:";
            // 
            // txtNomeProduto
            // 
            txtNomeProduto.Location = new Point(16, 36);
            txtNomeProduto.Name = "txtNomeProduto";
            txtNomeProduto.Size = new Size(427, 23);
            txtNomeProduto.TabIndex = 4;
            // 
            // txtQuantidade
            // 
            txtQuantidade.Location = new Point(16, 213);
            txtQuantidade.Name = "txtQuantidade";
            txtQuantidade.Size = new Size(152, 23);
            txtQuantidade.TabIndex = 6;
            // 
            // txtPreco
            // 
            txtPreco.Location = new Point(201, 213);
            txtPreco.Name = "txtPreco";
            txtPreco.Size = new Size(160, 23);
            txtPreco.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbDesativado);
            groupBox1.Controls.Add(rbAtivado);
            groupBox1.Location = new Point(303, 92);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(224, 56);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "SITUAÇÃO";
            // 
            // rbDesativado
            // 
            rbDesativado.AutoSize = true;
            rbDesativado.Location = new Point(135, 25);
            rbDesativado.Name = "rbDesativado";
            rbDesativado.Size = new Size(83, 19);
            rbDesativado.TabIndex = 12;
            rbDesativado.TabStop = true;
            rbDesativado.Text = "Desativado";
            rbDesativado.UseVisualStyleBackColor = true;
            // 
            // rbAtivado
            // 
            rbAtivado.AutoSize = true;
            rbAtivado.Location = new Point(15, 25);
            rbAtivado.Name = "rbAtivado";
            rbAtivado.Size = new Size(66, 19);
            rbAtivado.TabIndex = 11;
            rbAtivado.TabStop = true;
            rbAtivado.Text = "Ativado";
            rbAtivado.UseVisualStyleBackColor = true;
            // 
            // picImagemProduto
            // 
            picImagemProduto.BackColor = SystemColors.ScrollBar;
            picImagemProduto.Location = new Point(533, 36);
            picImagemProduto.Name = "picImagemProduto";
            picImagemProduto.Size = new Size(255, 197);
            picImagemProduto.TabIndex = 9;
            picImagemProduto.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(551, 18);
            label5.Name = "label5";
            label5.Size = new Size(54, 15);
            label5.TabIndex = 10;
            label5.Text = "IMAGEM";
            // 
            // btnSelecionarArquivo
            // 
            btnSelecionarArquivo.Location = new Point(533, 239);
            btnSelecionarArquivo.Name = "btnSelecionarArquivo";
            btnSelecionarArquivo.Size = new Size(255, 35);
            btnSelecionarArquivo.TabIndex = 11;
            btnSelecionarArquivo.Text = "SELECIONAR";
            btnSelecionarArquivo.UseVisualStyleBackColor = true;
            btnSelecionarArquivo.Click += btnSelecionarArquivo_Click;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.Highlight;
            btnSalvar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalvar.ForeColor = SystemColors.ButtonHighlight;
            btnSalvar.Location = new Point(16, 403);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(152, 35);
            btnSalvar.TabIndex = 12;
            btnSalvar.Text = "SALVAR";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(16, 117);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(268, 23);
            cmbCategoria.TabIndex = 13;
            cmbCategoria.SelectedIndexChanged += cmbCategoria_SelectedIndexChanged;
            // 
            // fDialogImgProduto
            // 
            fDialogImgProduto.FileName = "openFileDialog1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(cmbCategoria);
            Controls.Add(btnSalvar);
            Controls.Add(btnSelecionarArquivo);
            Controls.Add(label5);
            Controls.Add(picImagemProduto);
            Controls.Add(groupBox1);
            Controls.Add(txtPreco);
            Controls.Add(txtQuantidade);
            Controls.Add(txtNomeProduto);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picImagemProduto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtNomeProduto;
        private TextBox txtQuantidade;
        private TextBox txtPreco;
        private GroupBox groupBox1;
        private RadioButton rbDesativado;
        private RadioButton rbAtivado;
        private PictureBox picImagemProduto;
        private Label label5;
        private Button btnSelecionarArquivo;
        private Button btnSalvar;
        private ComboBox cmbCategoria;
        private OpenFileDialog fDialogImgProduto;
    }
}
