using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace apCaminhosEmMarte
{
    public partial class FrmCaminhos : Form
    {
        public FrmCaminhos()
        {
            InitializeComponent();
        }

        ITabelaDeHash<Cidade> tabelaDeHash;
        string nomeArquivo = ""; //Variável que guarda o nome do arquivo aberto pelo usuário
        private void Form1_Load(object sender, EventArgs e)
        {

        }


        //Método criado para adicionar os items da Tabela de Hash no ListBox
        private void AddItems()
        {
            lsbListagem.Items.Clear();
            List<Cidade> dataTabela = tabelaDeHash.Data();
            foreach (Cidade cidadeRegistrada in dataTabela)
            {
                lsbListagem.Items.Add(cidadeRegistrada);
            }
        }


        //Evento Acionado ao clicar no botão de Abrir Arquivo
        private void btnAbrirArquivo_Click(object sender, EventArgs e)
        {
            if (dlgAbrir.ShowDialog() == DialogResult.OK)
            {
                // verificamos qual a técnica de Hash escolhida
                // pelo usuário e criamos uma tabela de hash de
                // acordo com essa escolha
                if (rbBucketHash.Checked)
                    tabelaDeHash = new BucketHash<Cidade>(3);
                else
                  if (rbSondagemLinear.Checked)
                    tabelaDeHash = new HashLinear<Cidade>(13);
                else
                    if (rbSondagemQuadratica.Checked)
                    tabelaDeHash = new HashQuadratico<Cidade>(13);
                else
                    tabelaDeHash = new HashDuplo<Cidade>(13);

                // abrimos o arquivo escolhido
                nomeArquivo = dlgAbrir.FileName;
                var asCidades = new StreamReader(dlgAbrir.FileName);

                // ler registros do arquivo aberto
                while (!asCidades.EndOfStream)
                {
                    // instanciar um objeto cidade
                    Cidade cidade = new Cidade();

                    // lê-lo do arquivo para preencher seus atributos
                    cidade.LerRegistro(asCidades);

                    // armazenar esse objeto na tabela de Hash escolhida pelo usuário
                    tabelaDeHash.Inserir(cidade);

                }

                // Desenhar os nomes das cidades no mapa de Marte
                pbMapa.Invalidate(); //Aciona o Método Paint da PictureBox
                asCidades.Close();  // deixar arquivo fechado
            }
        }


        private void FrmCaminhos_FormClosing(object sender, FormClosingEventArgs e)
        {

            // aqui, a tabela de hash deve ser percorrida e os 
            // registros armazenados devem ser gravados no arquivo
            // agora, aberto para saída (StreamWriter).

            //Se a Tabela de Hash não estiver vazia...
            if (tabelaDeHash != null)
            {
                //Salvar os items no arquivo mencionado anteriormente
                List<Cidade> listaCidades = new List<Cidade>();
                listaCidades = tabelaDeHash.Data();
                StreamWriter arquivo = new StreamWriter(nomeArquivo);
                foreach (Cidade cidade in listaCidades)
                {
                    cidade.EscreverRegistro(arquivo);
                }
                arquivo.Close();
            }

        }

        //Evento acionado ao clicar no botão Inserir
        private void btnInserir_Click(object sender, EventArgs e)
        {
            //Se o campo nome não está vazio...
            if (VerificarCampos(out string nomeCidade, out decimal xCidade, out decimal yCidade))
            {
                //...inserir a nova cidade, atualizar o ListBox e a PictureBox
                Cidade novaCidade = new Cidade((nomeCidade.PadRight(15)).Substring(0, 15), (double)xCidade, (double)yCidade);
                tabelaDeHash.Inserir(novaCidade);
                AddItems();
                pbMapa.Invalidate();
            }

        }

        //Evento acionado ao clicar no botão Buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            List<Cidade> data = tabelaDeHash.Data();

            //Para cada cidade na Tabela de Hash...
            foreach (Cidade cidadeAtual in data)
            {
                //Se o nome não está vazio...
                if (VerificarCampos(out string nomeCidade, out decimal xCidade, out decimal yCidade))
                {
                    //Se a cidade atualmente sendo verifica tiver o mesmo nome que o campo nome...
                    if (nomeCidade.ToLower().Trim() == cidadeAtual.Chave.ToLower().Trim())
                    {
                        //...informar o x e o y da cidade
                        udX.Value = (decimal)cidadeAtual.X;
                        udY.Value = (decimal)cidadeAtual.Y;
                        txtNome.Text = cidadeAtual.Chave.Trim();
                        break;
                    }
                }
            }


        }

        //Evento acionado ao clicar no botão Remover
        private void btnRemover_Click(object sender, EventArgs e)
        {

            //Se a Tabela de Hash não estiver vazia...
            if (tabelaDeHash != null)
            {

                //Se o usuário selecionou mais de um item no ListBox...
                if (lsbListagem.SelectedItems.Count > 1)
                {
                    //...removê-los
                    foreach (Cidade cidadeSelecionada in lsbListagem.SelectedItems)
                    {
                        tabelaDeHash.Remover(cidadeSelecionada);
                    }
                }

                //Se o usuário selecionou somente um item no ListBox...
                else if (lsbListagem.SelectedItems.Count == 1)
                {
                    ///...removê-lo
                    Cidade cidadeSelecionada = (Cidade)lsbListagem.SelectedItem;
                    tabelaDeHash.Remover(cidadeSelecionada);
                }

                //Após isso, atualizar o ListBox e a PictureBox
                AddItems();
                pbMapa.Invalidate();
            }

        }

        //Evento acionado ao clicar no botão Listar
        private void btnListar_Click(object sender, EventArgs e)
        {
            AddItems();
        }

        //Método que verifica se os campos permitem a
        //inserção de uma nova cidade ou a busca de uma cidade.
        //Retorna os campos: nome, x e y digitados pelo usuário
        private bool VerificarCampos(out string nomeCidade,
                                        out decimal xCidade,
                                        out decimal yCidade)
        {
            nomeCidade = txtNome.Text;
            xCidade = udX.Value;
            yCidade = udY.Value;
            if (nomeCidade != null)
            {
                return true;
            }
            return false;
        }


        //Evento acionado devido à função Invalidate() do PictureBox
        private void pbMapa_Paint(object sender, PaintEventArgs e)
        {
            //Se a Tabela de Hash não estiver vazia...
            if (tabelaDeHash != null)
            {

                List<Cidade> cidadesASeremDesenhadas = new List<Cidade>();
                cidadesASeremDesenhadas = tabelaDeHash.Data();
                Font font = new Font("Comic Sans", 8);
                SolidBrush brush = new SolidBrush(Color.Black);
                const int raio = 3;
                int x = pbMapa.Width;
                int y = pbMapa.Height;

                //Para cada cidade na Tabela de Hash...desenhá-las na PictureBox
                foreach (Cidade cidade in cidadesASeremDesenhadas)
                {
                    //Posições de X e Y para as cidades serem postas na PictureBox
                    float posCidadeX = (float)(cidade.X * x);
                    float posCidadeY = (float)(cidade.Y * y);

                    //Nome da cidade sem espaço em volta
                    string nomeCidade = cidade.Chave.Trim();

                    //Desenha o ponto da localização da cidade e seu nome
                    e.Graphics.FillEllipse(brush, posCidadeX, posCidadeY, raio * 2, raio * 2);
                    e.Graphics.DrawString(nomeCidade, font, brush, posCidadeX - 9, posCidadeY + 5);
                }
            }
        }
    }
}
