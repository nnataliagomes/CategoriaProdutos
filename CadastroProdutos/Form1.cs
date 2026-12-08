namespace CadastroProdutos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            picImagemProduto.Click += btnSelecionarArquivo_Click;
        }

        private void label1_Click(object sender, EventArgs e)
        {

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
    }
}
