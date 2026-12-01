namespace SistemaMecanica_MNR
{
    partial class CadCliente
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
            txtCódigo = new TextBox();
            txtNome = new TextBox();
            label2 = new Label();
            label3 = new Label();
            dtpNasc = new DateTimePicker();
            label4 = new Label();
            rbMasc = new RadioButton();
            rbFem = new RadioButton();
            label5 = new Label();
            txtTelefone = new TextBox();
            txtEmail = new TextBox();
            label6 = new Label();
            txtCEP = new TextBox();
            label8 = new Label();
            rbOutro = new RadioButton();
            label9 = new Label();
            txtRua = new TextBox();
            label10 = new Label();
            txtNúmero = new TextBox();
            label11 = new Label();
            txtBairro = new TextBox();
            label12 = new Label();
            txtCidade = new TextBox();
            label13 = new Label();
            label14 = new Label();
            txtPaís = new TextBox();
            cbEstadoCliente = new ComboBox();
            pictureBox1 = new PictureBox();
            btnLimpar = new Button();
            btnCadastrar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(99, 112);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Código";
            // 
            // txtCódigo
            // 
            txtCódigo.Location = new Point(160, 109);
            txtCódigo.Name = "txtCódigo";
            txtCódigo.Size = new Size(88, 23);
            txtCódigo.TabIndex = 1;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(160, 142);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(222, 23);
            txtNome.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(99, 145);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 2;
            label2.Text = "Nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(99, 177);
            label3.Name = "label3";
            label3.Size = new Size(114, 15);
            label3.TabIndex = 4;
            label3.Text = "Data de Nascimento";
            // 
            // dtpNasc
            // 
            dtpNasc.Location = new Point(222, 171);
            dtpNasc.Name = "dtpNasc";
            dtpNasc.Size = new Size(160, 23);
            dtpNasc.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(99, 213);
            label4.Name = "label4";
            label4.Size = new Size(45, 15);
            label4.TabIndex = 6;
            label4.Text = "Gênero";
            // 
            // rbMasc
            // 
            rbMasc.AutoSize = true;
            rbMasc.Location = new Point(168, 213);
            rbMasc.Name = "rbMasc";
            rbMasc.Size = new Size(80, 19);
            rbMasc.TabIndex = 7;
            rbMasc.TabStop = true;
            rbMasc.Text = "Masculino";
            rbMasc.UseVisualStyleBackColor = true;
            // 
            // rbFem
            // 
            rbFem.AutoSize = true;
            rbFem.Location = new Point(168, 244);
            rbFem.Name = "rbFem";
            rbFem.Size = new Size(75, 19);
            rbFem.TabIndex = 8;
            rbFem.TabStop = true;
            rbFem.Text = "Feminino";
            rbFem.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(99, 315);
            label5.Name = "label5";
            label5.Size = new Size(52, 15);
            label5.TabIndex = 9;
            label5.Text = "Telefone";
            // 
            // txtTelefone
            // 
            txtTelefone.Location = new Point(160, 312);
            txtTelefone.Name = "txtTelefone";
            txtTelefone.Size = new Size(148, 23);
            txtTelefone.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(160, 351);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(182, 23);
            txtEmail.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(99, 354);
            label6.Name = "label6";
            label6.Size = new Size(41, 15);
            label6.TabIndex = 11;
            label6.Text = "E-mail";
            // 
            // txtCEP
            // 
            txtCEP.Location = new Point(525, 176);
            txtCEP.Name = "txtCEP";
            txtCEP.Size = new Size(96, 23);
            txtCEP.TabIndex = 14;
            txtCEP.TextChanged += textBox5_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(444, 179);
            label8.Name = "label8";
            label8.Size = new Size(28, 15);
            label8.TabIndex = 15;
            label8.Text = "CEP";
            // 
            // rbOutro
            // 
            rbOutro.AutoSize = true;
            rbOutro.Location = new Point(168, 278);
            rbOutro.Name = "rbOutro";
            rbOutro.Size = new Size(56, 19);
            rbOutro.TabIndex = 16;
            rbOutro.TabStop = true;
            rbOutro.Text = "Outro";
            rbOutro.UseVisualStyleBackColor = true;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(444, 208);
            label9.Name = "label9";
            label9.Size = new Size(27, 15);
            label9.TabIndex = 18;
            label9.Text = "Rua";
            // 
            // txtRua
            // 
            txtRua.Location = new Point(525, 205);
            txtRua.Name = "txtRua";
            txtRua.Size = new Size(185, 23);
            txtRua.TabIndex = 17;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(444, 237);
            label10.Name = "label10";
            label10.Size = new Size(51, 15);
            label10.TabIndex = 20;
            label10.Text = "Número";
            // 
            // txtNúmero
            // 
            txtNúmero.Location = new Point(525, 234);
            txtNúmero.Name = "txtNúmero";
            txtNúmero.Size = new Size(96, 23);
            txtNúmero.TabIndex = 19;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(444, 267);
            label11.Name = "label11";
            label11.Size = new Size(38, 15);
            label11.TabIndex = 22;
            label11.Text = "Bairro";
            // 
            // txtBairro
            // 
            txtBairro.Location = new Point(525, 264);
            txtBairro.Name = "txtBairro";
            txtBairro.Size = new Size(185, 23);
            txtBairro.TabIndex = 21;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(444, 296);
            label12.Name = "label12";
            label12.Size = new Size(44, 15);
            label12.TabIndex = 24;
            label12.Text = "Cidade";
            // 
            // txtCidade
            // 
            txtCidade.Location = new Point(525, 293);
            txtCidade.Name = "txtCidade";
            txtCidade.Size = new Size(185, 23);
            txtCidade.TabIndex = 23;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(444, 325);
            label13.Name = "label13";
            label13.Size = new Size(42, 15);
            label13.TabIndex = 26;
            label13.Text = "Estado";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(444, 354);
            label14.Name = "label14";
            label14.Size = new Size(28, 15);
            label14.TabIndex = 28;
            label14.Text = "País";
            // 
            // txtPaís
            // 
            txtPaís.Location = new Point(525, 351);
            txtPaís.Name = "txtPaís";
            txtPaís.Size = new Size(107, 23);
            txtPaís.TabIndex = 27;
            // 
            // cbEstadoCliente
            // 
            cbEstadoCliente.FormattingEnabled = true;
            cbEstadoCliente.Items.AddRange(new object[] { "AC", "AL", "AP", "AM", "BA", "CE", "DF", "ES", "GO", "MA", "MT", "MS", "MG", "PA", "PB", "PR", "PE", "PI", "RJ", "RN", "RS", "RO", "RR", "SC", "SP", "SE", "TO" });
            cbEstadoCliente.Location = new Point(525, 322);
            cbEstadoCliente.Name = "cbEstadoCliente";
            cbEstadoCliente.Size = new Size(61, 23);
            cbEstadoCliente.TabIndex = 29;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources.Captura_de_tela_2026_10_27_201455;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Location = new Point(641, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(169, 111);
            pictureBox1.TabIndex = 30;
            pictureBox1.TabStop = false;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(160, 438);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(125, 47);
            btnLimpar.TabIndex = 31;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(321, 438);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(125, 47);
            btnCadastrar.TabIndex = 32;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(474, 438);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(122, 47);
            btnCancelar.TabIndex = 33;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // CadCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.AppWorkspace;
            ClientSize = new Size(822, 521);
            Controls.Add(btnCancelar);
            Controls.Add(btnCadastrar);
            Controls.Add(btnLimpar);
            Controls.Add(pictureBox1);
            Controls.Add(cbEstadoCliente);
            Controls.Add(label14);
            Controls.Add(txtPaís);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(txtCidade);
            Controls.Add(label11);
            Controls.Add(txtBairro);
            Controls.Add(label10);
            Controls.Add(txtNúmero);
            Controls.Add(label9);
            Controls.Add(txtRua);
            Controls.Add(rbOutro);
            Controls.Add(label8);
            Controls.Add(txtCEP);
            Controls.Add(txtEmail);
            Controls.Add(label6);
            Controls.Add(txtTelefone);
            Controls.Add(label5);
            Controls.Add(rbFem);
            Controls.Add(rbMasc);
            Controls.Add(label4);
            Controls.Add(dtpNasc);
            Controls.Add(label3);
            Controls.Add(txtNome);
            Controls.Add(label2);
            Controls.Add(txtCódigo);
            Controls.Add(label1);
            Name = "CadCliente";
            Text = "CadCliente";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtCódigo;
        private TextBox txtNome;
        private Label label2;
        private Label label3;
        private DateTimePicker dtpNasc;
        private Label label4;
        private RadioButton rbMasc;
        private RadioButton rbFem;
        private Label label5;
        private TextBox txtTelefone;
        private TextBox txtEmail;
        private Label label6;
        private TextBox txtCEP;
        private Label label8;
        private RadioButton rbOutro;
        private Label label9;
        private TextBox txtRua;
        private Label label10;
        private TextBox txtNúmero;
        private Label label11;
        private TextBox txtBairro;
        private Label label12;
        private TextBox txtCidade;
        private Label label13;
        private Label label14;
        private TextBox txtPaís;
        private ComboBox cbEstadoCliente;
        private PictureBox pictureBox1;
        private Button btnLimpar;
        private Button btnCadastrar;
        private Button btnCancelar;
    }
}