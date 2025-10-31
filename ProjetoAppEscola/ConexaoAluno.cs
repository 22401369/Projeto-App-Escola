using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ProjetoAppEscola
{
    internal class ConexaoAluno
    {
        MySqlConnection conn;


        public void ConectarBD()
            
        {
            try
            {
                conn = new MySqlConnection("Persist Security info = false; server = localhost; database = bdescola; user=root; pwd=;");
                conn.Open();
            }
           catch (Exception)
            {
                throw;
            }
        }
        public bool ExecultarComandos(string sql)
            
        {
            try
            {
                ConectarBD();
                MySqlCommand cmd = new MySqlCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao execultar o comando" + ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return true;
        }
        public DataTable ExecutarConsulta( string sql)
        {
            try
            {
                ConectarBD();
                MySqlDataAdapter da = new MySqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;

            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao execultar a consulta" + ex.Message);
            }
            finally
            {
                conn.Close();      
            }
        }
    }
}
