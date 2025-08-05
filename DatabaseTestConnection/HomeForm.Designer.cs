namespace DatabaseTestConnection
{
    partial class HomeForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label4 = new Label();
            branchTxt = new TextBox();
            label3 = new Label();
            serialTxt = new TextBox();
            label2 = new Label();
            priceTxt = new TextBox();
            label1 = new Label();
            descriptionTxt = new TextBox();
            NomeDoBancoDeDados = new Label();
            inserirBtn = new Button();
            panel2 = new Panel();
            pecasCadastradas = new DataGridView();
            descricao = new DataGridViewTextBoxColumn();
            preco = new DataGridViewTextBoxColumn();
            serial = new DataGridViewTextBoxColumn();
            marca = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pecasCadastradas).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label4);
            panel1.Controls.Add(branchTxt);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(serialTxt);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(priceTxt);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(descriptionTxt);
            panel1.Controls.Add(NomeDoBancoDeDados);
            panel1.Controls.Add(inserirBtn);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(238, 426);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 250);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 9;
            label4.Text = "Marca";
            // 
            // branchTxt
            // 
            branchTxt.Location = new Point(34, 268);
            branchTxt.Name = "branchTxt";
            branchTxt.Size = new Size(164, 23);
            branchTxt.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 182);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 7;
            label3.Text = "Serial";
            // 
            // serialTxt
            // 
            serialTxt.Location = new Point(34, 200);
            serialTxt.Name = "serialTxt";
            serialTxt.Size = new Size(164, 23);
            serialTxt.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 121);
            label2.Name = "label2";
            label2.Size = new Size(37, 15);
            label2.TabIndex = 5;
            label2.Text = "Preço";
            // 
            // priceTxt
            // 
            priceTxt.Location = new Point(34, 139);
            priceTxt.Name = "priceTxt";
            priceTxt.Size = new Size(164, 23);
            priceTxt.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 55);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 3;
            label1.Text = "Descrição";
            // 
            // descriptionTxt
            // 
            descriptionTxt.Location = new Point(34, 73);
            descriptionTxt.Name = "descriptionTxt";
            descriptionTxt.Size = new Size(164, 23);
            descriptionTxt.TabIndex = 2;
            // 
            // NomeDoBancoDeDados
            // 
            NomeDoBancoDeDados.AutoSize = true;
            NomeDoBancoDeDados.Location = new Point(3, 0);
            NomeDoBancoDeDados.Name = "NomeDoBancoDeDados";
            NomeDoBancoDeDados.Size = new Size(98, 15);
            NomeDoBancoDeDados.TabIndex = 1;
            NomeDoBancoDeDados.Text = "Cadastro de peça";
            // 
            // inserirBtn
            // 
            inserirBtn.Location = new Point(3, 369);
            inserirBtn.Name = "inserirBtn";
            inserirBtn.Size = new Size(232, 40);
            inserirBtn.TabIndex = 0;
            inserirBtn.Text = "INSERIR";
            inserirBtn.UseVisualStyleBackColor = true;
            inserirBtn.Click += inserirBtn_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(pecasCadastradas);
            panel2.Location = new Point(256, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(532, 426);
            panel2.TabIndex = 1;
            // 
            // pecasCadastradas
            // 
            pecasCadastradas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            pecasCadastradas.Columns.AddRange(new DataGridViewColumn[] { descricao, preco, serial, marca });
            pecasCadastradas.Dock = DockStyle.Fill;
            pecasCadastradas.Location = new Point(0, 0);
            pecasCadastradas.Name = "pecasCadastradas";
            pecasCadastradas.Size = new Size(532, 426);
            pecasCadastradas.TabIndex = 0;
            // 
            // descricao
            // 
            descricao.HeaderText = "Descrição";
            descricao.Name = "descricao";
            // 
            // preco
            // 
            preco.HeaderText = "Preço";
            preco.Name = "preco";
            preco.ReadOnly = true;
            // 
            // serial
            // 
            serial.HeaderText = "Serial";
            serial.Name = "serial";
            serial.ReadOnly = true;
            // 
            // marca
            // 
            marca.HeaderText = "Marca";
            marca.Name = "marca";
            marca.ReadOnly = true;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "HomeForm";
            Text = "Form1";
            Load += HomeForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pecasCadastradas).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button inserirBtn;
        private Panel panel2;
        private DataGridView pecasCadastradas;
        private Label NomeDoBancoDeDados;
        private Label label4;
        private TextBox branchTxt;
        private Label label3;
        private TextBox serialTxt;
        private Label label2;
        private TextBox priceTxt;
        private Label label1;
        private TextBox descriptionTxt;
        private DataGridViewTextBoxColumn descricao;
        private DataGridViewTextBoxColumn preco;
        private DataGridViewTextBoxColumn serial;
        private DataGridViewTextBoxColumn marca;
    }
}
