namespace GerenciamentoDeFuncionarios
{
    partial class CadastroFuncionario
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            txtNome = new TextBox();
            label2 = new Label();
            txtEmail = new TextBox();
            label3 = new Label();
            txtSalario = new TextBox();
            groupBox1 = new GroupBox();
            rbFeminino = new RadioButton();
            rbMasculino = new RadioButton();
            groupBox2 = new GroupBox();
            rbAutonomo = new RadioButton();
            rbPj = new RadioButton();
            rbClt = new RadioButton();
            btnSalvar = new Button();
            lblErro = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Location = new Point(17, 11);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 0;
            label1.Text = "Nome";
            // 
            // txtNome
            // 
            txtNome.BackColor = Color.FromArgb(255, 224, 192);
            txtNome.ForeColor = SystemColors.InfoText;
            txtNome.Location = new Point(17, 40);
            txtNome.Name = "txtNome";
            txtNome.PlaceholderText = "Incira seu Nome";
            txtNome.Size = new Size(206, 23);
            txtNome.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ActiveCaption;
            label2.Location = new Point(24, 81);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 2;
            label2.Text = "Email";
            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(255, 224, 192);
            txtEmail.Location = new Point(17, 110);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Incira seu Email";
            txtEmail.Size = new Size(206, 23);
            txtEmail.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Location = new Point(24, 157);
            label3.Name = "label3";
            label3.Size = new Size(42, 15);
            label3.TabIndex = 4;
            label3.Text = "Salario";
            // 
            // txtSalario
            // 
            txtSalario.BackColor = Color.FromArgb(255, 224, 192);
            txtSalario.Location = new Point(19, 175);
            txtSalario.Name = "txtSalario";
            txtSalario.PlaceholderText = "Valor Salario";
            txtSalario.Size = new Size(204, 23);
            txtSalario.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaption;
            groupBox1.Controls.Add(rbFeminino);
            groupBox1.Controls.Add(rbMasculino);
            groupBox1.Location = new Point(416, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(372, 67);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sexo";
            // 
            // rbFeminino
            // 
            rbFeminino.AutoSize = true;
            rbFeminino.Location = new Point(201, 34);
            rbFeminino.Name = "rbFeminino";
            rbFeminino.Size = new Size(75, 19);
            rbFeminino.TabIndex = 1;
            rbFeminino.Text = "Feminino";
            rbFeminino.UseVisualStyleBackColor = true;
            // 
            // rbMasculino
            // 
            rbMasculino.AutoSize = true;
            rbMasculino.Checked = true;
            rbMasculino.Location = new Point(6, 34);
            rbMasculino.Name = "rbMasculino";
            rbMasculino.Size = new Size(80, 19);
            rbMasculino.TabIndex = 0;
            rbMasculino.TabStop = true;
            rbMasculino.Text = "Masculino";
            rbMasculino.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.BackColor = SystemColors.ActiveCaption;
            groupBox2.Controls.Add(rbAutonomo);
            groupBox2.Controls.Add(rbPj);
            groupBox2.Controls.Add(rbClt);
            groupBox2.Location = new Point(422, 136);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(366, 47);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tipo De Contrato";
            // 
            // rbAutonomo
            // 
            rbAutonomo.AutoSize = true;
            rbAutonomo.Location = new Point(251, 22);
            rbAutonomo.Name = "rbAutonomo";
            rbAutonomo.Size = new Size(83, 19);
            rbAutonomo.TabIndex = 2;
            rbAutonomo.Text = "Autonomo";
            rbAutonomo.UseVisualStyleBackColor = true;
            // 
            // rbPj
            // 
            rbPj.AutoSize = true;
            rbPj.Location = new Point(137, 22);
            rbPj.Name = "rbPj";
            rbPj.Size = new Size(35, 19);
            rbPj.TabIndex = 1;
            rbPj.Text = "PJ";
            rbPj.UseVisualStyleBackColor = true;
            // 
            // rbClt
            // 
            rbClt.AutoSize = true;
            rbClt.Checked = true;
            rbClt.Location = new Point(6, 22);
            rbClt.Name = "rbClt";
            rbClt.Size = new Size(45, 19);
            rbClt.TabIndex = 0;
            rbClt.TabStop = true;
            rbClt.Text = "CLT";
            rbClt.UseVisualStyleBackColor = true;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = SystemColors.ActiveCaption;
            btnSalvar.Location = new Point(12, 397);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(96, 41);
            btnSalvar.TabIndex = 10;
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = false;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // lblErro
            // 
            lblErro.AutoSize = true;
            lblErro.ForeColor = Color.Red;
            lblErro.Location = new Point(23, 225);
            lblErro.Name = "lblErro";
            lblErro.Size = new Size(0, 15);
            lblErro.TabIndex = 11;
            // 
            // CadastroFuncionario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(800, 467);
            Controls.Add(lblErro);
            Controls.Add(btnSalvar);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(txtSalario);
            Controls.Add(label3);
            Controls.Add(txtEmail);
            Controls.Add(label2);
            Controls.Add(txtNome);
            Controls.Add(label1);
            Name = "CadastroFuncionario";
            Text = "CadastroFuncionario";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtNome;
        private Label label2;
        private TextBox txtEmail;
        private Label label3;
        private TextBox txtSalario;
        private GroupBox groupBox1;
        private RadioButton rbFeminino;
        private RadioButton rbMasculino;
        private GroupBox groupBox2;
        private RadioButton rbAutonomo;
        private RadioButton rbPj;
        private RadioButton rbClt;
        private Button btnSalvar;
        private Label lblErro;
    }
}