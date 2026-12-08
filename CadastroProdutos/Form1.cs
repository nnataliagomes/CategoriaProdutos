using CadastroDeProdutos.Backend.Model;

namespace CadastroProdutos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            picImagemProduto.Click += btnSelecionarArquivo_Click;
        }


        private void btnSelecionarArquivo_Click(object? sender, EventArgs e)
        {
            // CONFIGURAÇÃO DA CAIXA DE DÍALOGO (OpenFileDialog)
            fDialogImgProduto.InitialDirectory = "C:\\"; // \\ = 1 barra \
            fDialogImgProduto.Title = "Selecione a imagem"; // escolher o nome da imagem
            fDialogImgProduto.FileName = ""; // 
            fDialogImgProduto.Filter = "Arquivos de Imagem (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png"; // Seleciona tipos espeficidos de arquivos

            fDialogImgProduto.ShowDialog();

            if (fDialogImgProduto.FileName != "")
            { // Obtem o caminho da imagem
                string caminhoArquivo = fDialogImgProduto.FileName;

                // Adiciona a imagem no picturebox
                picImagemProduto.Image = System.Drawing.Image.FromFile(caminhoArquivo);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategoria.DataSource = Categoria.ListarCategorias();
            cmbCategoria.DisplayMember = "Nome";
            cmbCategoria.ValueMember = "Id";
            cmbCategoria.SelectedIndex = -1;
            rbAtivado.Checked = true;
        }

        private void cmbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            //validação antes

            string  nomeProduto = txtNomeProduto.Text;
            int     categoriaId = Convert.ToInt32(cmbCategoria.SelectedValue);
            decimal preco = Convert.ToDecimal(txtPreco.Text);
            int quantidade = Convert.ToInt32(txtQuantidade.Text);

            //recuperando o radiobutton selecionado o método hard:

            bool situacao = rbAtivado.Checked;

            MessageBox.Show(fDialogImgProduto.FileName);
            
            //recuperando o bytes da imagem
            byte[] imagemBlob = File.ReadAllBytes(fDialogImgProduto.FileName);

            //recuperando url da imagem
            string? strImagem = fDialogImgProduto.FileName;
            MessageBox.Show(strImagem);



            Produto novoProduto = new Produto(
                nomeProduto, categoriaId, preco, quantidade, situacao, strImagem, imagemBlob, ""

                );

            if(Produto.CadastrarProduto(novoProduto) > 0)
            {
                MessageBox.Show("Produto cadastrado com sucesso.");
            }
        }
    }
}
