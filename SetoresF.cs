using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Lista_15_windowsFotm.SetoresF;

namespace Lista_15_windowsFotm
{
    internal class SetoresF
    {
        public class Setor
        {
            
            public int ID { get; set; }
            public string Nome { get; set; }

            public void InserirSetor()
            {
                try
                {
                    using (MySqlConnection conexaoSql = new MySqlConnection(Conexao.servidorBanco))
                    {
                        conexaoSql.Open();

                        string insert = "Insert into Setores(nome) values(@nome)";
                        using (MySqlCommand cmd = conexaoSql.CreateCommand())
                        {
                            cmd.CommandText = insert;
                            cmd.Parameters.AddWithValue("@nome", Nome);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Erro ao conectar com o banco - Metodo InserirSetor\n" + ex.Message);

                }
            }
            public void AtualizarSetor()
            {
                try
                {
                    using (MySqlConnection conexaoSql = new MySqlConnection(Conexao.servidorBanco))
                    {
                        conexaoSql.Open();

                        string update = $"UPDATE Setores SET nome = @nome WHERE id = @id"; 
                        using(MySqlCommand cmd = conexaoSql.CreateCommand())
                        {
                            cmd.CommandText = update;
                            cmd.Parameters.AddWithValue("@id", ID);
                            cmd.Parameters.AddWithValue("@nome", Nome);
                            cmd.ExecuteNonQuery();
                        }
                    }

                }
                catch (Exception ex)
                {

                    MessageBox.Show("Erro ao conectar com o banco - Metodo AtualizarSetor\n" + ex.Message);
                }
            }
            public void ExcluirSetor()
            {
                try
                {
                    using (MySqlConnection conexaoSql = new MySqlConnection(Conexao.servidorBanco))
                    {
                        conexaoSql.Open();

                        string delete = $"DELETE FROM Setores WHERE id = @id";
                        using(MySqlCommand cmd = conexaoSql.CreateCommand())
                        {
                            cmd.CommandText = delete;
                            cmd.Parameters.AddWithValue("@id", ID);
                            cmd.ExecuteNonQuery ();
                        }
                    }

                }
                catch (Exception ex)
                {

                    MessageBox.Show("Erro ao conectar com o banco - Metodo ExcluirSetor\n" + ex.Message);
                }
            }
            public static List<Setor> ListarTodosSetores()
            {
                // Cria a lista que será preenchida com os objetos Setor retornados do banco.
                List<Setor> lista = new List<Setor>();

                // 'using' garante que a conexão será fechada e descartada ao final do bloco (mesmo se ocorrer exceção).
                using (MySqlConnection conexaoSQL = new MySqlConnection(Conexao.servidorBanco))
                {
                    // Abre a conexão com o MySQL. A partir daqui, o servidor está pronto para receber comandos.
                    conexaoSQL.Open();

                    // Define o comando SQL que será executado. O * indica todas as colunas da tabela 'setores'.
                    // Dica: em produção prefira especificar as colunas: "SELECT id, nome FROM setores".
                    string comSql = "SELECT * FROM Setores";

                    // Cria um objeto de comando já associado à conexão aberta.
                    using (MySqlCommand comando = conexaoSQL.CreateCommand())
                    {
                        // Associa o texto do SQL ao comando. Até aqui nada foi executado no servidor.
                        comando.CommandText = comSql;

                        // Executa o comando em modo de leitura. Retorna um cursor (stream) para percorrer as linhas do resultado.
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            // 'Read()' avança o cursor para a próxima linha do resultado.
                            // Retorna false quando não há mais linhas (fim dos dados).
                            while (reader.Read())
                            {
                                // Para cada linha do resultado, cria um novo objeto Setor mapeando as colunas.
                                lista.Add(new Setor
                                {
                                    // Lê a coluna "id" como inteiro. Lança exceção se a coluna não existir ou se o valor for nulo.
                                    // Observação: assegure-se de que o nome da coluna no banco é exatamente "id".
                                    ID = Convert.ToInt32 (reader["id"]),

                                    // Lê a coluna "nome" como string. Também lança exceção se for nulo.
                                    // Se sua coluna puder aceitar NULL, trate com IsDBNull antes.
                                    Nome = reader["nome"].ToString()
                                });
                            } // fim while: todas as linhas foram percorridas
                        } // fim using reader: o cursor é fechado aqui
                    } // fim using comando: o comando é descartado aqui
                } // fim using conexão: a conexão é fechada/descartada aqui automaticamente

                // Retorna a lista preenchida. Se não havia registros, retorna uma lista vazia (nunca null).
                return lista;
            }
            public static List<Setor> ListarSetorPorNome(string nome)
            {
                // Lista para armazenar o resultado da pesquisa.
                List<Setor> lista = new List<Setor>();

                // Abre a conexão em um bloco 'using' para garantir o fechamento automático.
                using (MySqlConnection conexaoSQL = new MySqlConnection(Conexao.servidorBanco))
                {
                    // Abre a conexão com o banco.
                    conexaoSQL.Open();

                    // SQL com filtro por nome usando LIKE e um parâmetro.
                    // O uso de parâmetro (@nome) evita SQL Injection e problemas com aspas.
                    // O padrão "%texto%" faz uma busca "contém". Pode usar "texto%" (começa com) ou "%texto" (termina com).
                    string comSql = "SELECT * FROM Setores WHERE nome LIKE @nome";

                    // Cria o comando associado à conexão.
                    using (MySqlCommand comando = conexaoSQL.CreateCommand())
                    {
                        // Define o SQL do comando.
                        comando.CommandText = comSql;

                        // Adiciona o valor do parâmetro @nome ao comando.
                        // Aqui acrescentamos os curingas '%' para realizar busca parcial (contém).
                        // Obs.: AddWithValue infere o tipo a partir do valor; para strings é ok neste cenário.
                        comando.Parameters.AddWithValue("@nome", "%" + nome + "%");

                        // Executa a consulta e obtém um DataReader para ler os resultados linha a linha.
                        using (MySqlDataReader reader = comando.ExecuteReader())
                        {
                            // Percorre cada linha retornada pela consulta.
                            while (reader.Read())
                            {
                                // Cria e adiciona um objeto Setor correspondente à linha atual.
                                lista.Add(new Setor
                                {
                                    // Mapeia a coluna "id" para a propriedade Id do objeto.
                                    ID = reader.GetInt32("id"),

                                    // Mapeia a coluna "nome" para a propriedade Nome do objeto.
                                    Nome = reader.GetString("nome")
                                });
                            } // fim while
                        } // fim using reader
                    } // fim using comando
                } // fim using conexão

                // Retorna a lista de setores que casaram com o filtro. Vem vazia se nada for encontrado.
                return lista;
            }
           

        }
    }
}
