using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;
using GerenciamentoDeFuncionarios.Banco.Repositorios;
using GerenciamentoDeFuncionarios.Modelo;

namespace GerenciamentoDeFuncionarios
{
    public partial class AtualizacaoFuncionario : Form
    {

        private readonly int idFuncionario;
        private readonly TelaPrincipal telaPrincipal;
        private Funcionario funcionarioEdicao;
        

        public AtualizacaoFuncionario(int idFuncionario, TelaPrincipal telaPrincipal)
        {
            InitializeComponent();

            this.idFuncionario = idFuncionario;
            this.telaPrincipal = telaPrincipal;

            Load += AtualizacaoFuncionario_Load;

        }

        private async void AtualizacaoFuncionario_Load(object? sender, EventArgs e)
        {
            this.funcionarioEdicao = await FuncionarioRepository.ObterPorId(this.idFuncionario);

            txtNome.Text = funcionarioEdicao.Nome;
            txtEmail.Text = funcionarioEdicao.Email;
            txtSalario.Text = funcionarioEdicao.Salario.ToString();

            switch (funcionarioEdicao.Sexo)

            {
                case 'M':
                    rbMasculino.Checked = true;
                    break;
                case 'F':
                    rbMasculino.Checked = false;
                    break;
                default:
                    break;

            }

            switch (funcionarioEdicao.TipoContrato)
            {
                case "CLT":
                    rbClt.Checked = true;
                    break;
                case "PJ":
                    rbClt.Checked = true;
                    break;
                case "Autonomo":
                    rbClt.Checked = true;
                    break;

            }


        }

        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            funcionarioEdicao.Email = txtEmail.Text;
            funcionarioEdicao.Sexo = rbMasculino.Checked ? 'M' : 'F';
            funcionarioEdicao.TipoContrato = rbClt.Checked ? "CLT" : rbPj.Checked ? "PJ" : "Autonomo";
            funcionarioEdicao.DataAtualizacao = DateTime.Now;


            var stringBuilder = new StringBuilder();
            var listaDeErros = new List<ValidationResult>();
            try
            {
                funcionarioEdicao.Salario = decimal.Parse(txtSalario.Text);

            }
            catch (Exception)
            {
                listaDeErros.Add(new ValidationResult("Insira apenas valores numericos para o salario"));

            }


            var context = new ValidationContext(funcionarioEdicao);
            Validator.TryValidateObject(funcionarioEdicao, context, listaDeErros, true);


            if (listaDeErros.Count > 0)

            {
                foreach (var erro in listaDeErros)
                {
                    stringBuilder.Append(erro.ErrorMessage + "\n");
                }

                lblErro.Text = stringBuilder.ToString();
            }
            else
            {
                FuncionarioRepository.Atualizar(funcionarioEdicao);

                await telaPrincipal.AtualizarTabela();

                this.Close();
            }
        }
    }
}
