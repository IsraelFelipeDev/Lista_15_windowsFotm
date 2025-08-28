using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace Lista_15_windowsFotm
{
    internal class CadastrarFuncionario
    {
        
            public class Funcionario
            {
                public int Id { get; set; }
                public string Nome { get; set; }
                public string Cpf { get; set; }
                public DateTime DataNascimento { get; set; }
                public string Cargo { get; set; }
                public int IdSetor { get; set; }   // Chave estrangeira
                public string NomeSetor { get; set; } // Apenas para exibir no DataGridView
                public decimal Salario { get; set; }
                public string Sexo { get; set; }
                public void Cadastrar()
                {
                    try
                    {
                        using (MySqlConnection ConexaoSQL = new MySqlConnection(Conexao.servidorBanco))
                        {
                            ConexaoSQL.Open();
                            string Inserir = "INSERT INTO Funcionarios (nome, cpf, data_nascimento, cargo, id_setor, salario, sexo) VALUES (@Nome, @Cpf, @DataNascimento, @Cargo, @id_setor, @Salario, @Sexo)";
                            using (MySqlCommand cmd = ConexaoSQL.CreateCommand())
                            {
                                cmd.CommandText = Inserir;
                                cmd.Parameters.AddWithValue("@Nome", Nome);
                                cmd.Parameters.AddWithValue("@Cpf", Cpf);
                                cmd.Parameters.Add("@DataNascimento", MySqlDbType.Date).Value = DataNascimento.Date;
                                cmd.Parameters.AddWithValue("@Cargo", Cargo);
                                cmd.Parameters.AddWithValue("@id_setor", IdSetor);
                                cmd.Parameters.AddWithValue("@Salario", Salario);
                                cmd.Parameters.AddWithValue("@Sexo", Sexo);
                                cmd.ExecuteNonQuery();
                            }

                        }
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Erro no banco de dados - Metodo Cadastrar " + ex.Message);
                    }

                }

                public void Alterar()
                {
                    try
                    {
                        using (MySqlConnection ConexaoSQL = new MySqlConnection(Conexao.servidorBanco))
                        {
                            ConexaoSQL.Open();
                            string UPDATE = $"UPDATE Funcionarios SET Nome=@Nome,Cpf=@Cpf,data_nascimento=@DataNascimento,Cargo=@Cargo," +
                                $"id_setor=@id_setor,Salario=@Salario,Sexo=@Sexo WHERE id = @Id";
                            using (MySqlCommand cmd = ConexaoSQL.CreateCommand())
                            {
                                cmd.CommandText = UPDATE;
                                cmd.Parameters.AddWithValue("@Id", Id);
                                cmd.Parameters.AddWithValue("@Nome", Nome);
                                cmd.Parameters.AddWithValue("@Cpf", Cpf);
                                cmd.Parameters.AddWithValue("@DataNascimento", DataNascimento);
                                cmd.Parameters.AddWithValue("@Cargo", Cargo);
                                cmd.Parameters.AddWithValue("@id_setor", IdSetor);
                                cmd.Parameters.AddWithValue("@Salario", Salario);
                                cmd.Parameters.AddWithValue("@Sexo", Sexo);
                                cmd.ExecuteNonQuery();
                            }



                        }

                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Erro ao conectar com o banco de dados - Metodo Alterar" + ex.Message);
                    }

                }

                public void Excluir()
                {
                    using (MySqlConnection ConexaoSQL = new MySqlConnection(Conexao.servidorBanco))
                    {
                        ConexaoSQL.Open();

                        string Del = $"DELETE FROM Funcionarios WHERE id=@id";
                        using (MySqlCommand cmd = ConexaoSQL.CreateCommand())
                        {
                            cmd.CommandText = Del;
                            cmd.Parameters.AddWithValue("@Id", Id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            
            public static List<Funcionario> ListarTodos()
                {
                    List<Funcionario> lista = new List<Funcionario>();
                    using (MySqlConnection conexaoSQL = new MySqlConnection(Conexao.servidorBanco))
                    {
                        conexaoSQL.Open();
                        string sql = @"SELECT f.id, f.nome, f.cpf, f.data_nascimento, f.cargo,
                              f.id_setor, s.nome AS setor,
                              f.salario, f.sexo
                       FROM Funcionarios f
                       JOIN setores s ON f.id_setor = s.id";
                    using (MySqlCommand cmd = conexaoSQL.CreateCommand())
                        {
                            cmd.CommandText = sql;
                            using (MySqlDataReader dr = cmd.ExecuteReader())
                            {
                            while (dr.Read())
                            {
                                Funcionario f = new Funcionario
                                {
                                    Id = dr.GetInt32("id"),
                                    Nome = dr.GetString("nome"),
                                    Cpf = dr.GetString("cpf"),
                                    DataNascimento = dr.GetDateTime("data_nascimento"),
                                    Cargo = dr.GetString("cargo"),
                                    IdSetor = Convert.ToInt32(dr["id_setor"]),
                                    NomeSetor = dr.GetString("setor"),                                   
                                    Salario = dr.GetDecimal("salario"),
                                    Sexo = dr.GetString("sexo")
                                };
                                lista.Add(f);
                            }
                            }
                        }
                    }
                    return lista;
                }

                public static DataTable ListarPorNome(string nome)
                {
                    DataTable tabela = new DataTable();
                    try
                    {
                        using (MySqlConnection ConexaoSQL = new MySqlConnection(Conexao.servidorBanco))
                        {
                            ConexaoSQL.Open();
                            string Select = $"SELECT * FROM Funcionarios WHERE Nome LIKE @Nome";
                            using (MySqlCommand cmd = ConexaoSQL.CreateCommand())
                            {
                                cmd.CommandText = Select;
                                cmd.Parameters.AddWithValue("@Nome", "%" + nome + "%");

                                using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                                {
                                    adapter.Fill(tabela);
                                }

                            }
                        }

                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Erro ao conectar com o banco " + ex.Message);
                    }
                    return tabela;
                }
            }
        }
    }

