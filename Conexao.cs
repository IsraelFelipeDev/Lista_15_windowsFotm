using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lista_15_windowsFotm
{
    internal class Conexao
    {
        private const string servidor = "localhost";
        private const string banco = "cadastrosetores";
        private const string usuario = "root";
        private const string senha = "13042501@If";
        

        static public string servidorBanco = $"Server = {servidor}; Database = {banco}; User id = {usuario}; Password = {senha}";
    }
}
