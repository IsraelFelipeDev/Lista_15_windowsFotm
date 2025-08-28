using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Lista_15_windowsFotm.SetoresF;

namespace Lista_15_windowsFotm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void dgv_setores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgv_setores.DataSource = null; // limpa antes
            dgv_setores.DataSource = SetoresF.Setor.ListarTodosSetores();// Define a fonte de dados do DataGridView como a lista de setores
            dgv_setores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;// Ativa a configuração do preenchimento das colunas do grid 
            dgv_setores.Columns["ID"].FillWeight = 30;// Configura o peso da coluna ID para 30% do grid
            dgv_setores.Columns["Nome"].FillWeight = 70;// Configura o peso da coluna Nome para 70% do grid
        }
        
        /*private void ListarGrid()
        {
            dgv_setores.Rows.Clear();
            List<Setor> lista = Setor.ListarTodosSetores();
            dgv_setores.AutoGenerateColumns = false;

            dgv_setores.DataSource = lista;
            
        }*/

        private void btn_Cadastrar_Click(object sender, EventArgs e)
        {
            
                if (string.IsNullOrWhiteSpace(txt_Nome.Text))// Validação simples para campo vazio
            {
                    MessageBox.Show("O campo Nome é obrigatório!");
                    return;
                }

                try
                {
                    Setor setor = new Setor { Nome = txt_Nome.Text };// Cria um novo objeto Setor com o nome fornecido
                setor.InserirSetor();// Chama o método para inserir o setor no banco de dados

                MessageBox.Show("Setor cadastrado com sucesso!");
                dgv_setores.DataSource = SetoresF.Setor.ListarTodosSetores();

                // Atualiza o DataGridView


                // Limpa o campo para novo cadastro
                txt_Nome.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao cadastrar: " + ex.Message);
                }
            

        }

        private void btn_Pesquisar_Click(object sender, EventArgs e)
        {
            dgv_setores.DataSource = SetoresF.Setor.ListarSetorPorNome(txt_Pesquisa.Text);
            // Atualiza o DataGridView com os resultados da pesquisa
        }



        private void btn_Excluir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ID.Text))// Validação simples para campo vazio
            {
                MessageBox.Show("Selecione um setor para excluir.");
                return;
            }
            // Confirmação de exclusão
            if (MessageBox.Show("Tem certeza que deseja excluir?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                Setor setor = new Setor { ID = int.Parse(txt_ID.Text) };// Cria um objeto Setor com o ID fornecido
                setor.ExcluirSetor();// Chama o método para excluir o setor do banco de dados
                MessageBox.Show("Setor excluído!");
                txt_ID.Clear();
                txt_Nome.Clear();
                txt_Nome.Focus();
                dgv_setores.DataSource = SetoresF.Setor.ListarTodosSetores();// Atualiza o DataGridView

            }
        }




        private void btn_Alterar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_ID.Text) || string.IsNullOrWhiteSpace(txt_Nome.Text))
            {// Validação simples para campo vazio
                MessageBox.Show("Selecione um setor para editar.");
                return;
            }

            Setor setor = new Setor// Cria um objeto Setor com o ID e Nome fornecidos
            {
                ID = int.Parse(txt_ID.Text),// Converte o texto do ID para inteiro
                Nome = txt_Nome.Text// Obtém o nome do TextBox
            };
            setor.AtualizarSetor();// Chama o método para atualizar o setor no banco de dados
            MessageBox.Show("Setor atualizado!");
            dgv_setores.DataSource = SetoresF.Setor.ListarTodosSetores();
        }

        private void btn_Funcionario_Click(object sender, EventArgs e)
        {
            FuncionarioCadastrado fun = new FuncionarioCadastrado();
            fun.Show();
        }
    }
}
