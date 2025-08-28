namespace Lista_15_windowsFotm
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgv_setores = new System.Windows.Forms.DataGridView();
            this.lbl_Pesquisar_setor = new System.Windows.Forms.Label();
            this.lbl_Nome = new System.Windows.Forms.Label();
            this.lbl_ID = new System.Windows.Forms.Label();
            this.btn_Excluir = new System.Windows.Forms.Button();
            this.btn_Pesquisar = new System.Windows.Forms.Button();
            this.btn_Cadastrar = new System.Windows.Forms.Button();
            this.btn_Alterar = new System.Windows.Forms.Button();
            this.txt_Pesquisa = new System.Windows.Forms.TextBox();
            this.txt_Nome = new System.Windows.Forms.TextBox();
            this.txt_ID = new System.Windows.Forms.TextBox();
            this.btn_Funcionario = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_setores)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv_setores
            // 
            this.dgv_setores.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_setores.Location = new System.Drawing.Point(27, 182);
            this.dgv_setores.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgv_setores.Name = "dgv_setores";
            this.dgv_setores.RowHeadersWidth = 51;
            this.dgv_setores.RowTemplate.Height = 24;
            this.dgv_setores.Size = new System.Drawing.Size(426, 120);
            this.dgv_setores.TabIndex = 0;
            this.dgv_setores.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgv_setores_CellContentClick);
            // 
            // lbl_Pesquisar_setor
            // 
            this.lbl_Pesquisar_setor.AutoSize = true;
            this.lbl_Pesquisar_setor.Font = new System.Drawing.Font("Bodoni MT Condensed", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Pesquisar_setor.Location = new System.Drawing.Point(9, 154);
            this.lbl_Pesquisar_setor.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Pesquisar_setor.Name = "lbl_Pesquisar_setor";
            this.lbl_Pesquisar_setor.Size = new System.Drawing.Size(131, 22);
            this.lbl_Pesquisar_setor.TabIndex = 1;
            this.lbl_Pesquisar_setor.Text = "Pesquisar Nome Setor:";
            // 
            // lbl_Nome
            // 
            this.lbl_Nome.AutoSize = true;
            this.lbl_Nome.Font = new System.Drawing.Font("Bodoni MT Condensed", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Nome.Location = new System.Drawing.Point(23, 103);
            this.lbl_Nome.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Nome.Name = "lbl_Nome";
            this.lbl_Nome.Size = new System.Drawing.Size(44, 22);
            this.lbl_Nome.TabIndex = 2;
            this.lbl_Nome.Text = "Nome:";
            // 
            // lbl_ID
            // 
            this.lbl_ID.AutoSize = true;
            this.lbl_ID.Font = new System.Drawing.Font("Bodoni MT Condensed", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_ID.Location = new System.Drawing.Point(23, 70);
            this.lbl_ID.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_ID.Name = "lbl_ID";
            this.lbl_ID.Size = new System.Drawing.Size(25, 22);
            this.lbl_ID.TabIndex = 3;
            this.lbl_ID.Text = "ID:";
            // 
            // btn_Excluir
            // 
            this.btn_Excluir.Font = new System.Drawing.Font("Bodoni MT Condensed", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Excluir.Location = new System.Drawing.Point(457, 272);
            this.btn_Excluir.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_Excluir.Name = "btn_Excluir";
            this.btn_Excluir.Size = new System.Drawing.Size(100, 30);
            this.btn_Excluir.TabIndex = 4;
            this.btn_Excluir.Text = "Excluir";
            this.btn_Excluir.UseVisualStyleBackColor = true;
            this.btn_Excluir.Click += new System.EventHandler(this.btn_Excluir_Click);
            // 
            // btn_Pesquisar
            // 
            this.btn_Pesquisar.Font = new System.Drawing.Font("Bodoni MT Condensed", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Pesquisar.Location = new System.Drawing.Point(457, 158);
            this.btn_Pesquisar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_Pesquisar.Name = "btn_Pesquisar";
            this.btn_Pesquisar.Size = new System.Drawing.Size(100, 30);
            this.btn_Pesquisar.TabIndex = 5;
            this.btn_Pesquisar.Text = "Pesquisar";
            this.btn_Pesquisar.UseVisualStyleBackColor = true;
            this.btn_Pesquisar.Click += new System.EventHandler(this.btn_Pesquisar_Click);
            // 
            // btn_Cadastrar
            // 
            this.btn_Cadastrar.Font = new System.Drawing.Font("Bodoni MT Condensed", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Cadastrar.Location = new System.Drawing.Point(457, 105);
            this.btn_Cadastrar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_Cadastrar.Name = "btn_Cadastrar";
            this.btn_Cadastrar.Size = new System.Drawing.Size(100, 30);
            this.btn_Cadastrar.TabIndex = 6;
            this.btn_Cadastrar.Text = "Cadastrar";
            this.btn_Cadastrar.UseVisualStyleBackColor = true;
            this.btn_Cadastrar.Click += new System.EventHandler(this.btn_Cadastrar_Click);
            // 
            // btn_Alterar
            // 
            this.btn_Alterar.Font = new System.Drawing.Font("Bodoni MT Condensed", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Alterar.Location = new System.Drawing.Point(457, 216);
            this.btn_Alterar.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_Alterar.Name = "btn_Alterar";
            this.btn_Alterar.Size = new System.Drawing.Size(100, 30);
            this.btn_Alterar.TabIndex = 7;
            this.btn_Alterar.Text = "Alterar";
            this.btn_Alterar.UseVisualStyleBackColor = true;
            this.btn_Alterar.Click += new System.EventHandler(this.btn_Alterar_Click);
            // 
            // txt_Pesquisa
            // 
            this.txt_Pesquisa.Location = new System.Drawing.Point(144, 158);
            this.txt_Pesquisa.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_Pesquisa.Name = "txt_Pesquisa";
            this.txt_Pesquisa.Size = new System.Drawing.Size(300, 20);
            this.txt_Pesquisa.TabIndex = 8;
            // 
            // txt_Nome
            // 
            this.txt_Nome.Location = new System.Drawing.Point(78, 105);
            this.txt_Nome.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_Nome.Name = "txt_Nome";
            this.txt_Nome.Size = new System.Drawing.Size(236, 20);
            this.txt_Nome.TabIndex = 9;
            // 
            // txt_ID
            // 
            this.txt_ID.Enabled = false;
            this.txt_ID.Location = new System.Drawing.Point(78, 72);
            this.txt_ID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txt_ID.Name = "txt_ID";
            this.txt_ID.ReadOnly = true;
            this.txt_ID.Size = new System.Drawing.Size(60, 20);
            this.txt_ID.TabIndex = 10;
            // 
            // btn_Funcionario
            // 
            this.btn_Funcionario.Font = new System.Drawing.Font("Bodoni MT Condensed", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Funcionario.Location = new System.Drawing.Point(457, 324);
            this.btn_Funcionario.Name = "btn_Funcionario";
            this.btn_Funcionario.Size = new System.Drawing.Size(100, 30);
            this.btn_Funcionario.TabIndex = 12;
            this.btn_Funcionario.Text = "Funcionario";
            this.btn_Funcionario.UseVisualStyleBackColor = true;
            this.btn_Funcionario.Click += new System.EventHandler(this.btn_Funcionario_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Bodoni MT Condensed", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(211, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(162, 32);
            this.label1.TabIndex = 13;
            this.label1.Text = "CADASTRO SETORES";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_Funcionario);
            this.Controls.Add(this.txt_ID);
            this.Controls.Add(this.txt_Nome);
            this.Controls.Add(this.txt_Pesquisa);
            this.Controls.Add(this.btn_Alterar);
            this.Controls.Add(this.btn_Cadastrar);
            this.Controls.Add(this.btn_Pesquisar);
            this.Controls.Add(this.btn_Excluir);
            this.Controls.Add(this.lbl_ID);
            this.Controls.Add(this.lbl_Nome);
            this.Controls.Add(this.lbl_Pesquisar_setor);
            this.Controls.Add(this.dgv_setores);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_setores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgv_setores;
        private System.Windows.Forms.Label lbl_Pesquisar_setor;
        private System.Windows.Forms.Label lbl_Nome;
        private System.Windows.Forms.Label lbl_ID;
        private System.Windows.Forms.Button btn_Excluir;
        private System.Windows.Forms.Button btn_Pesquisar;
        private System.Windows.Forms.Button btn_Cadastrar;
        private System.Windows.Forms.Button btn_Alterar;
        private System.Windows.Forms.TextBox txt_Pesquisa;
        private System.Windows.Forms.TextBox txt_Nome;
        private System.Windows.Forms.TextBox txt_ID;
        private System.Windows.Forms.Button btn_Funcionario;
        private System.Windows.Forms.Label label1;
    }
}

