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
using GerenciamentoDeFuncionarios.Banco.Repositorios;
using GerenciamentoDeFuncionarios.Modelo;

namespace GerenciamentoDeFuncionarios
{
 

    public partial class CadastroFuncionario : Form
    {

        private readonly TelaPrincipal telaPrincipal;


        public CadastroFuncionario(TelaPrincipal telaPrincipal)
        {
            InitializeComponent();

            this.telaPrincipal = telaPrincipal;
        }


        private async void btnSalvar_Click(object sender, EventArgs e)
        {
            //criar um funcionario
            var funcionario = new Funcionario();
            funcionario.Nome = txtNome.Text;
            funcionario.Email = txtEmail.Text;
            funcionario.Sexo = rbMasculino.Checked ? 'M' : 'F';
            funcionario.TipoContrato = rbClt.Checked ? "CLT" : rbPj.Checked ? "PJ" : "Autônomo";
            funcionario.DataCadastro = DateTime.Now;


            var stringBuilder = new StringBuilder();
            var listaDeErros = new List<ValidationResult>();
            try
            {
              funcionario.Salario = decimal.Parse(txtSalario.Text);

            }
            catch ( Exception)  
            {
                listaDeErros.Add(new ValidationResult("Insira apenas valores numericos para o salario"));
                             
            }

          
           var context = new ValidationContext(funcionario);
           Validator.TryValidateObject(funcionario,context,listaDeErros, true);
            
            
            if (listaDeErros.Count> 0)

            {
                foreach (var erro in listaDeErros)
                {
                    stringBuilder.Append(erro.ErrorMessage+"\n");
                }

                lblErro.Text = stringBuilder.ToString();
            }
            else
            {
                

                //mesma coisa que o if abaixo
                //if (rbMasculino.Checked  == true)
                //{
                //    funcionario.Sexo = 'M';
                //}
                //else
                //{
                //    funcionario.Sexo = 'F';
                //}

              

                // salvar ele na lista
                FuncionarioRepository.Adicionar(funcionario);

                await telaPrincipal.AtualizarTabela();

                this.Close();
            }
        }
    }
}

