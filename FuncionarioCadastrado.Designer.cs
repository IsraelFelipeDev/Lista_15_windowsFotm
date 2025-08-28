namespace Lista_15_windowsFotm
{
    partial class FuncionarioCadastrado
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
            this.btn_Pesquisar = new System.Windows.Forms.Button();
            this.btn_cadastrar = new System.Windows.Forms.Button();
            this.btn_Alterar = new System.Windows.Forms.Button();
            this.btn_Excluir = new System.Windows.Forms.Button();
            this.lbl_ID = new System.Windows.Forms.Label();
            this.lbl_Setor = new System.Windows.Forms.Label();
            this.lbl_Nome = new System.Windows.Forms.Label();
            this.lbl_Data = new System.Windows.Forms.Label();
            this.lbl_Salario = new System.Windows.Forms.Label();
            this.mtb_Cpf = new System.Windows.Forms.MaskedTextBox();
            this.cb_Setor = new System.Windows.Forms.ComboBox();
            this.lbl_Cpf = new System.Windows.Forms.Label();
            this.lbl_Sexo = new System.Windows.Forms.Label();
            this.lbl_cargo = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lbl_Pesquisar = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.dgv_Funcionario = new System.Windows.Forms.DataGridView();
            this.txt_Pesquisar = new System.Windows.Forms.TextBox();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.txt_Nome = new System.Windows.Forms.TextBox();
            this.txt_Cargo = new System.Windows.Forms.TextBox();
            this.txt_Salario = new System.Windows.Forms.TextBox();
            this.dtp_data = new System.Windows.Forms.DateTimePicker();
            this.rb_Feminino = new System.Windows.Forms.RadioButton();
            this.rb_Masculino = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Funcionario)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_Pesquisar
            // 
            this.btn_Pesquisar.Location = new System.Drawing.Point(473, 609);
            this.btn_Pesquisar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Pesquisar.Name = "btn_Pesquisar";
            this.btn_Pesquisar.Size = new System.Drawing.Size(124, 36);
            this.btn_Pesquisar.TabIndex = 0;
            this.btn_Pesquisar.Text = "Pesquisar";
            this.btn_Pesquisar.UseVisualStyleBackColor = true;
            this.btn_Pesquisar.Click += new System.EventHandler(this.btn_Pesquisar_Click);
            // 
            // btn_cadastrar
            // 
            this.btn_cadastrar.Location = new System.Drawing.Point(756, 231);
            this.btn_cadastrar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_cadastrar.Name = "btn_cadastrar";
            this.btn_cadastrar.Size = new System.Drawing.Size(124, 36);
            this.btn_cadastrar.TabIndex = 1;
            this.btn_cadastrar.Text = "Cadastrar";
            this.btn_cadastrar.UseVisualStyleBackColor = true;
            this.btn_cadastrar.Click += new System.EventHandler(this.btn_cadastrar_Click);
            // 
            // btn_Alterar
            // 
            this.btn_Alterar.Location = new System.Drawing.Point(187, 539);
            this.btn_Alterar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Alterar.Name = "btn_Alterar";
            this.btn_Alterar.Size = new System.Drawing.Size(124, 36);
            this.btn_Alterar.TabIndex = 2;
            this.btn_Alterar.Text = "Alterar";
            this.btn_Alterar.UseVisualStyleBackColor = true;
            this.btn_Alterar.Click += new System.EventHandler(this.btn_Alterar_Click);
            // 
            // btn_Excluir
            // 
            this.btn_Excluir.Location = new System.Drawing.Point(23, 539);
            this.btn_Excluir.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Excluir.Name = "btn_Excluir";
            this.btn_Excluir.Size = new System.Drawing.Size(124, 36);
            this.btn_Excluir.TabIndex = 3;
            this.btn_Excluir.Text = "Excluir";
            this.btn_Excluir.UseVisualStyleBackColor = true;
            this.btn_Excluir.Click += new System.EventHandler(this.btn_Excluir_Click);
            // 
            // lbl_ID
            // 
            this.lbl_ID.AutoSize = true;
            this.lbl_ID.Location = new System.Drawing.Point(5, 103);
            this.lbl_ID.Name = "lbl_ID";
            this.lbl_ID.Size = new System.Drawing.Size(23, 16);
            this.lbl_ID.TabIndex = 4;
            this.lbl_ID.Text = "ID:";
            // 
            // lbl_Setor
            // 
            this.lbl_Setor.AutoSize = true;
            this.lbl_Setor.Location = new System.Drawing.Point(5, 178);
            this.lbl_Setor.Name = "lbl_Setor";
            this.lbl_Setor.Size = new System.Drawing.Size(42, 16);
            this.lbl_Setor.TabIndex = 5;
            this.lbl_Setor.Text = "Setor:";
            // 
            // lbl_Nome
            // 
            this.lbl_Nome.AutoSize = true;
            this.lbl_Nome.Location = new System.Drawing.Point(513, 97);
            this.lbl_Nome.Name = "lbl_Nome";
            this.lbl_Nome.Size = new System.Drawing.Size(47, 16);
            this.lbl_Nome.TabIndex = 6;
            this.lbl_Nome.Text = "Nome:";
            // 
            // lbl_Data
            // 
            this.lbl_Data.AutoSize = true;
            this.lbl_Data.Location = new System.Drawing.Point(513, 164);
            this.lbl_Data.Name = "lbl_Data";
            this.lbl_Data.Size = new System.Drawing.Size(114, 16);
            this.lbl_Data.TabIndex = 7;
            this.lbl_Data.Text = "Data Nascimento:";
            // 
            // lbl_Salario
            // 
            this.lbl_Salario.AutoSize = true;
            this.lbl_Salario.Location = new System.Drawing.Point(5, 143);
            this.lbl_Salario.Name = "lbl_Salario";
            this.lbl_Salario.Size = new System.Drawing.Size(53, 16);
            this.lbl_Salario.TabIndex = 8;
            this.lbl_Salario.Text = "Salario:";
            // 
            // mtb_Cpf
            // 
            this.mtb_Cpf.Location = new System.Drawing.Point(593, 124);
            this.mtb_Cpf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mtb_Cpf.Mask = "000.000.000-00";
            this.mtb_Cpf.Name = "mtb_Cpf";
            this.mtb_Cpf.Size = new System.Drawing.Size(176, 22);
            this.mtb_Cpf.TabIndex = 9;
            // 
            // cb_Setor
            // 
            this.cb_Setor.FormattingEnabled = true;
            this.cb_Setor.Items.AddRange(new object[] {
            "Administrativo",
            "Vendas",
            "RH"});
            this.cb_Setor.Location = new System.Drawing.Point(77, 176);
            this.cb_Setor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cb_Setor.Name = "cb_Setor";
            this.cb_Setor.Size = new System.Drawing.Size(229, 24);
            this.cb_Setor.TabIndex = 10;
            // 
            // lbl_Cpf
            // 
            this.lbl_Cpf.AutoSize = true;
            this.lbl_Cpf.Location = new System.Drawing.Point(513, 127);
            this.lbl_Cpf.Name = "lbl_Cpf";
            this.lbl_Cpf.Size = new System.Drawing.Size(36, 16);
            this.lbl_Cpf.TabIndex = 11;
            this.lbl_Cpf.Text = "CPF:";
            // 
            // lbl_Sexo
            // 
            this.lbl_Sexo.AutoSize = true;
            this.lbl_Sexo.Location = new System.Drawing.Point(15, 1);
            this.lbl_Sexo.Name = "lbl_Sexo";
            this.lbl_Sexo.Size = new System.Drawing.Size(41, 16);
            this.lbl_Sexo.TabIndex = 12;
            this.lbl_Sexo.Text = "Sexo:";
            // 
            // lbl_cargo
            // 
            this.lbl_cargo.AutoSize = true;
            this.lbl_cargo.Location = new System.Drawing.Point(5, 210);
            this.lbl_cargo.Name = "lbl_cargo";
            this.lbl_cargo.Size = new System.Drawing.Size(47, 16);
            this.lbl_cargo.TabIndex = 13;
            this.lbl_cargo.Text = "Cargo:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Bodoni MT Condensed", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(217, 7);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(326, 44);
            this.label9.TabIndex = 14;
            this.label9.Text = "CADASTRAR FUNCIONARIO";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(-9, 268);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(903, 16);
            this.label10.TabIndex = 15;
            this.label10.Text = "_________________________________________________________________________________" +
    "_______________________________________________";
            // 
            // lbl_Pesquisar
            // 
            this.lbl_Pesquisar.AutoSize = true;
            this.lbl_Pesquisar.Location = new System.Drawing.Point(5, 622);
            this.lbl_Pesquisar.Name = "lbl_Pesquisar";
            this.lbl_Pesquisar.Size = new System.Drawing.Size(144, 16);
            this.lbl_Pesquisar.TabIndex = 16;
            this.lbl_Pesquisar.Text = "Pesquisar Funcionario:";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Bodoni MT Condensed", 22F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(265, 295);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(369, 44);
            this.label12.TabIndex = 17;
            this.label12.Text = "FUNCIONARIOS CADASTRADOS";
            // 
            // dgv_Funcionario
            // 
            this.dgv_Funcionario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_Funcionario.Location = new System.Drawing.Point(15, 340);
            this.dgv_Funcionario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgv_Funcionario.Name = "dgv_Funcionario";
            this.dgv_Funcionario.RowHeadersWidth = 62;
            this.dgv_Funcionario.RowTemplate.Height = 28;
            this.dgv_Funcionario.Size = new System.Drawing.Size(879, 187);
            this.dgv_Funcionario.TabIndex = 18;
            // 
            // txt_Pesquisar
            // 
            this.txt_Pesquisar.Location = new System.Drawing.Point(164, 617);
            this.txt_Pesquisar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_Pesquisar.Name = "txt_Pesquisar";
            this.txt_Pesquisar.Size = new System.Drawing.Size(280, 22);
            this.txt_Pesquisar.TabIndex = 19;
            // 
            // txt_ID
            // 
            this.txt_ID.Enabled = false;
            this.txt_ID.Location = new System.Drawing.Point(77, 103);
            this.txt_ID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.ReadOnly = true;
            this.txt_ID.Size = new System.Drawing.Size(69, 22);
            this.txt_ID.TabIndex = 20;
            this.txt_ID.WordWrap = false;
            // 
            // txt_Nome
            // 
            this.txt_Nome.Location = new System.Drawing.Point(593, 92);
            this.txt_Nome.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_Nome.Name = "txt_Nome";
            this.txt_Nome.Size = new System.Drawing.Size(176, 22);
            this.txt_Nome.TabIndex = 23;
            // 
            // txt_Cargo
            // 
            this.txt_Cargo.Location = new System.Drawing.Point(77, 210);
            this.txt_Cargo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_Cargo.Name = "txt_Cargo";
            this.txt_Cargo.Size = new System.Drawing.Size(233, 22);
            this.txt_Cargo.TabIndex = 24;
            // 
            // txt_Salario
            // 
            this.txt_Salario.Location = new System.Drawing.Point(77, 138);
            this.txt_Salario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txt_Salario.Name = "txt_Salario";
            this.txt_Salario.Size = new System.Drawing.Size(233, 22);
            this.txt_Salario.TabIndex = 25;
            // 
            // dtp_data
            // 
            this.dtp_data.Location = new System.Drawing.Point(647, 159);
            this.dtp_data.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dtp_data.Name = "dtp_data";
            this.dtp_data.Size = new System.Drawing.Size(179, 22);
            this.dtp_data.TabIndex = 26;
            // 
            // rb_Feminino
            // 
            this.rb_Feminino.AutoSize = true;
            this.rb_Feminino.Location = new System.Drawing.Point(193, 11);
            this.rb_Feminino.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rb_Feminino.Name = "rb_Feminino";
            this.rb_Feminino.Size = new System.Drawing.Size(83, 20);
            this.rb_Feminino.TabIndex = 27;
            this.rb_Feminino.TabStop = true;
            this.rb_Feminino.Text = "Feminino";
            this.rb_Feminino.UseVisualStyleBackColor = true;
            // 
            // rb_Masculino
            // 
            this.rb_Masculino.AutoSize = true;
            this.rb_Masculino.Location = new System.Drawing.Point(76, 11);
            this.rb_Masculino.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rb_Masculino.Name = "rb_Masculino";
            this.rb_Masculino.Size = new System.Drawing.Size(89, 20);
            this.rb_Masculino.TabIndex = 28;
            this.rb_Masculino.TabStop = true;
            this.rb_Masculino.Text = "Masculino";
            this.rb_Masculino.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rb_Masculino);
            this.groupBox1.Controls.Add(this.lbl_Sexo);
            this.groupBox1.Controls.Add(this.rb_Feminino);
            this.groupBox1.Location = new System.Drawing.Point(500, 190);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.groupBox1.Size = new System.Drawing.Size(325, 36);
            this.groupBox1.TabIndex = 29;
            this.groupBox1.TabStop = false;
            // 
            // FuncionarioCadastrado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(911, 673);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dtp_data);
            this.Controls.Add(this.txt_Salario);
            this.Controls.Add(this.txt_Cargo);
            this.Controls.Add(this.txt_Nome);
            this.Controls.Add(this.txt_ID);
            this.Controls.Add(this.txt_Pesquisar);
            this.Controls.Add(this.dgv_Funcionario);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.lbl_Pesquisar);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.lbl_cargo);
            this.Controls.Add(this.lbl_Cpf);
            this.Controls.Add(this.cb_Setor);
            this.Controls.Add(this.mtb_Cpf);
            this.Controls.Add(this.lbl_Salario);
            this.Controls.Add(this.lbl_Data);
            this.Controls.Add(this.lbl_Nome);
            this.Controls.Add(this.lbl_Setor);
            this.Controls.Add(this.lbl_ID);
            this.Controls.Add(this.btn_Excluir);
            this.Controls.Add(this.btn_Alterar);
            this.Controls.Add(this.btn_cadastrar);
            this.Controls.Add(this.btn_Pesquisar);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FuncionarioCadastrado";
            this.Text = "FuncionarioCadastrado";
            this.Load += new System.EventHandler(this.FuncionarioCadastrado_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Funcionario)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_Pesquisar;
        private System.Windows.Forms.Button btn_cadastrar;
        private System.Windows.Forms.Button btn_Alterar;
        private System.Windows.Forms.Button btn_Excluir;
        private System.Windows.Forms.Label lbl_ID;
        private System.Windows.Forms.Label lbl_Setor;
        private System.Windows.Forms.Label lbl_Nome;
        private System.Windows.Forms.Label lbl_Data;
        private System.Windows.Forms.Label lbl_Salario;
        private System.Windows.Forms.MaskedTextBox mtb_Cpf;
        private System.Windows.Forms.ComboBox cb_Setor;
        private System.Windows.Forms.Label lbl_Cpf;
        private System.Windows.Forms.Label lbl_Sexo;
        private System.Windows.Forms.Label lbl_cargo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lbl_Pesquisar;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DataGridView dgv_Funcionario;
        private System.Windows.Forms.TextBox txt_Pesquisar;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.TextBox txt_Nome;
        private System.Windows.Forms.TextBox txt_Cargo;
        private System.Windows.Forms.TextBox txt_Salario;
        private System.Windows.Forms.DateTimePicker dtp_data;
        private System.Windows.Forms.RadioButton rb_Feminino;
        private System.Windows.Forms.RadioButton rb_Masculino;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}