using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static Lista_15_windowsFotm.CadastrarFuncionario;

namespace Lista_15_windowsFotm
{
    public partial class FuncionarioCadastrado : Form
    {
        public FuncionarioCadastrado()
        {
            InitializeComponent();
        }

        private void FuncionarioCadastrado_Load(object sender, EventArgs e)
        {
            CarregarSetores();
            dgv_Funcionario.DataSource = null;
            dgv_Funcionario.DataSource = Funcionario.ListarTodos();
            dgv_Funcionario.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_Funcionario.Columns["IdSetor"].Visible = false;  // Esconde o id do setor
            dgv_Funcionario.Columns["NomeSetor"].HeaderText = "Setor"; // Renomeia a coluna

        }

        private void btn_cadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Nome.Text))
            // verifica se o campo nome está vazio.
            {
                MessageBox.Show("O campo Nome é obrigatório.");
                return;
            }
            if (string.IsNullOrWhiteSpace(mtb_Cpf.Text) || mtb_Cpf.Text.Length < 14)
            // verifica se o campo cpf está vazio ou se tem menos de 14 digitos
            {
                MessageBox.Show("O campo CPF é obrigatório e deve conter 14 dígitos.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_Cargo.Text))
            // verifica se o campo cargo está vazio.
            {
                MessageBox.Show("O campo Cargo é obrigatório.");
                return;
            }
            if (cb_Setor.SelectedItem == null)
            // verifica se o campo setor está vazio.
            {
                MessageBox.Show("O campo Setor é obrigatório.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txt_Salario.Text) || !decimal.TryParse(txt_Salario.Text, out decimal salario) || salario <= 0)
            // verifica se o campo salário está vazio, se é um número válido e se é maior que zero.
            {
                MessageBox.Show("O campo Salário é obrigatório e deve ser um número maior que zero.");
                return;
            }
            if (!rb_Masculino.Checked && !rb_Feminino.Checked)
            // verifica se nenhum dos botões de sexo está selecionado.
            {
                MessageBox.Show("O campo Sexo é obrigatório.");
                return;
            }
            if (dtp_data.Value >= DateTime.Now)
            // verifica se a data de nascimento é maior ou igual a data atual.
            {
                MessageBox.Show("A Data de Nascimento deve ser uma data válida no passado.");
                return;
            }
            Funcionario f = new Funcionario
            {

                Nome = txt_Nome.Text,
                Cpf = mtb_Cpf.Text,
                DataNascimento = dtp_data.Value,
                Cargo = txt_Cargo.Text,
                IdSetor = Convert.ToInt32(cb_Setor.SelectedValue),
                Salario = salario,
                Sexo = rb_Masculino.Checked || rb_Feminino.Checked ? (rb_Masculino.Checked ? "Masculino" : "Feminino") : ""
                // Define o sexo com base no RadioButton selecionado e garante que um valor válido seja atribuído.

            };

            f.Cadastrar();

            MessageBox.Show("Funcionário cadastrado com sucesso!");
            txt_Nome.Clear();// Limpa o campo Nome
            txt_Salario.Clear();// Limpa o campo Salário
            txt_Cargo.Clear();// Limpa o campo Cargo
            mtb_Cpf.Clear();// Limpa o campo Cpf
            rb_Masculino.Checked = false;// Reseta o RadioButton Masculino
            rb_Feminino.Checked = false;// Reseta o RadioButton Feminino
            dtp_data.Value = DateTime.Now;// Reseta a data para a data atual
            cb_Setor.SelectedIndex = -1; // Reseta a seleção do ComboBox
            txt_Nome.Focus(); // Coloca o foco de volta no campo Nome

            dgv_Funcionario.DataSource = Funcionario.ListarTodos();// Atualiza o DataGridView
        }
        private void CarregarSetores()
        {
            using (MySqlConnection con = new MySqlConnection(Conexao.servidorBanco))// Abre a conexão com o banco de dados
            {
                con.Open();
                string sql = "SELECT id, nome FROM setores";// Comando SQL para selecionar id e nome da tabela setores
                MySqlCommand cmd = new MySqlCommand(sql, con);
                MySqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);// Carrega os dados do DataReader para o DataTable

                cb_Setor.DataSource = dt;
                cb_Setor.DisplayMember = "nome";   // O que aparece para o usuário
                cb_Setor.ValueMember = "id";       // O que será usado no banco
            }
        }

        private void btn_Excluir_Click(object sender, EventArgs e)
        {
            if (dgv_Funcionario.CurrentRow == null)
            {
                MessageBox.Show("Selecione um funcionário para excluir.");
                return;
            }

            int id = Convert.ToInt32(dgv_Funcionario.CurrentRow.Cells["Id"].Value);// Pega o ID do funcionário selecionado

            DialogResult resp = MessageBox.Show("Deseja realmente excluir este funcionário?",
                                                "Confirmação",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question);

            if (resp == DialogResult.Yes)
            {
                Funcionario f = new Funcionario { Id = id };
                f.Excluir();

                MessageBox.Show("Funcionário excluído com sucesso!");
                dgv_Funcionario.DataSource = Funcionario.ListarTodos();
            }
        }

        private void btn_Alterar_Click(object sender, EventArgs e)
        {
            if (dgv_Funcionario.CurrentRow == null)
            {
                MessageBox.Show("Selecione um funcionário para alterar.");
                return;
            }

            int id = Convert.ToInt32(dgv_Funcionario.CurrentRow.Cells["Id"].Value);

            Funcionario f = new Funcionario
            {
                Id = id,
                Nome = txt_Nome.Text,
                Cpf = mtb_Cpf.Text,
                DataNascimento = dtp_data.Value,
                Cargo = txt_Cargo.Text,
                IdSetor = Convert.ToInt32(cb_Setor.SelectedValue),
                Salario = decimal.Parse(txt_Salario.Text),
                Sexo = rb_Masculino.Checked ? "Masculino" : "Feminino"
            };

            f.Alterar();

            MessageBox.Show("Funcionário alterado com sucesso!");
            dgv_Funcionario.DataSource = Funcionario.ListarTodos();
        }

        private void btn_Pesquisar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_Pesquisar.Text))
            {
                dgv_Funcionario.DataSource = Funcionario.ListarTodos();
            }
            else
            {
                dgv_Funcionario.DataSource = Funcionario.ListarPorNome(txt_Pesquisar.Text);
            }
        }
    }
}
