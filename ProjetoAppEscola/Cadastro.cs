using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoAppEscola
{
    public partial class Cadastro : Form
    {
        public Cadastro()
        {
            InitializeComponent();
        }
        ConexaoAluno bd = new ConexaoAluno();
        string tabela = "tblAlunos";

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            string inserir;
            string unidade = rdbBarroca.Checked ? "B" : "F";
            int serie = rdbSerie1.Checked ? 1 : rdbSerie2.Checked ? 2 : 3;
            string turma = cmbTurma.Text;
            int idade;
            if (int.TryParse(txtIdade.Text, out idade) && !string.IsNullOrEmpty(txtNome.Text))
            {
                inserir = string.Format($"INSERT INTO {tabela} VALUES(NULL,'{txtNome.Text}' , '{idade}' ,'{unidade}' ,'{serie}' ,'{turma}')");
                bd.ExecultarComandos(inserir);
                ExibirDados();
                LimparCampos();
                MessageBox.Show("Dado inserido com sucesso" , "Confirmação" , MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Informaçao invalida!" , "Confirmação" , MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            }

        }
        public void ExibirDados()
        {
            string dados = $"SELECT * FROM {tabela}";
            DataTable dt = bd.ExecutarConsulta(dados);
            dtgAluno.DataSource = dt.AsDataView();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            ExibirDados();
        }
        public void LimparCampos()
        {
            lblID.Text = "";
            txtNome.Clear();
            txtIdade.Clear();
            rdbBarroca.Checked = false;
            rdbFloresta.Checked = false;
            rdbSerie1.Checked = false;
            rdbSerie2.Checked = false;
            rdbSerie3.Checked = false;
            cmbTurma.Text = "";
            txtNome.Focus();
        }

        private void dtgAluno_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            lblID.Text =   dtgAluno.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtNome.Text = dtgAluno.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtIdade.Text = dtgAluno.Rows[e.RowIndex].Cells[2].Value.ToString();
            string unidade = dtgAluno.Rows[e.RowIndex].Cells[3].Value.ToString();
            string serie = dtgAluno.Rows[e.RowIndex].Cells[4].Value.ToString();
            cmbTurma.Text = dtgAluno.Rows[e.RowIndex].Cells[5].Value.ToString();

            rdbBarroca.Checked = unidade == "B" ? true : false;
            rdbFloresta.Checked = unidade == "F" ? true : false;

            rdbSerie1.Checked = serie == "1" ? true : false;
            rdbSerie2.Checked = serie == "2" ? true : false;
            rdbSerie3.Checked = serie == "3" ? true : false;
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            string alterar;
            string unidade = rdbBarroca.Checked ? "B" : "F";
            int serie = rdbSerie1.Checked ? 1 : rdbSerie2.Checked ? 2 : 3;
            string turma = cmbTurma.Text;
            int idade;
            if (int.TryParse(txtIdade.Text, out idade) && !string.IsNullOrEmpty(txtNome.Text))
            {
                alterar = string.Format($"UPDATE {tabela} SET nome = '{txtNome}', idade = '{idade}', unidade = '{unidade}', serie = '{serie}', turma '{turma}' WHERE id '{lblID.Text}'");
                bd.ExecultarComandos(alterar);
                ExibirDados();
                LimparCampos();
                MessageBox.Show("Dado atualizado com sucesso", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Informaçao invalida!", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            string excluir;
            if (!string.IsNullOrEmpty(lblID.Text))
            {
                excluir = $"DELETE FROM '{tabela}' WHERE id= '{lblID.Text}'";
                bd.ExecultarComandos(excluir);
                ExibirDados();
                LimparCampos();
                MessageBox.Show("Dado atualizado com sucesso", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Informaçao invalida!", "Confirmação", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
    } 
}
