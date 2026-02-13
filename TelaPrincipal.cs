using System.ComponentModel;
using GerenciamentoDeFuncionarios.Banco.Repositorios;
using GerenciamentoDeFuncionarios.Modelo;

namespace GerenciamentoDeFuncionarios
{
    public partial class TelaPrincipal : Form
    {
        public TelaPrincipal()
        {
            InitializeComponent();

            Load += TelaPrincipal_Load;
        }

        private async void TelaPrincipal_Load(object? sender, EventArgs e)
        {
            await AtualizarTabela();

        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            var CadastroFuncionario = new CadastroFuncionario(this);
            CadastroFuncionario.Show();
        }


        public async Task AtualizarTabela()
        {
            var funcionarios = await FuncionarioRepository.ObeterTodos();

            dgvFuncionarios.DataSource = new BindingList<Funcionario>(funcionarios.ToList());
        }

        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            string NomeFuncionario = dgvFuncionarios.SelectedRows[0].Cells[1].Value.ToString();

            var retorno = MessageBox.Show($"Tem certeza que deseja demitir o funcionario vital da empresa{NomeFuncionario}?", "Exclusão funcionario vital", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (retorno == DialogResult.Yes)
            {
                //vai excluir
                //MessageBox.Show("Excluindo funcionario vital");

                int idFuncionario = (int)dgvFuncionarios.SelectedRows[0].Cells[0].Value;

                await FuncionarioRepository.Deletar(idFuncionario);

                MessageBox.Show($"O funcionario{NomeFuncionario} atual foi deletado com  sucesso!",
                    "Exclusão funcionario",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation);

                await this.AtualizarTabela();
            }

        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            int idFuncionario = (int)dgvFuncionarios.SelectedRows[0].Cells[0].Value;

            var atualizacaoFuncionario = new AtualizacaoFuncionario(idFuncionario, this);
            atualizacaoFuncionario.Show();
        }
    }

}