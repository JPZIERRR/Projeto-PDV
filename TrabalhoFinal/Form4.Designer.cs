namespace TrabalhoFinal
{
    partial class Form4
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
            cmbProdutos = new ComboBox();
            label1 = new Label();
            panel1 = new Panel();
            btnUpdate = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            inpQtd = new TextBox();
            inpVlr = new TextBox();
            inpNome = new TextBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // cmbProdutos
            // 
            cmbProdutos.FormattingEnabled = true;
            cmbProdutos.Location = new Point(174, 103);
            cmbProdutos.Name = "cmbProdutos";
            cmbProdutos.Size = new Size(212, 23);
            cmbProdutos.TabIndex = 0;
            cmbProdutos.SelectedIndexChanged += cmbProdutos_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(103, 26);
            label1.Name = "label1";
            label1.Size = new Size(352, 46);
            label1.TabIndex = 1;
            label1.Text = "Atualize um Produto:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.HotTrack;
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(inpQtd);
            panel1.Controls.Add(inpVlr);
            panel1.Controls.Add(inpNome);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(537, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(263, 450);
            panel1.TabIndex = 2;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.HotTrack;
            btnUpdate.BackgroundImageLayout = ImageLayout.None;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = Color.Black;
            btnUpdate.Font = new Font("MV Boli", 12F);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(13, 303);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(162, 29);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Atualizar Produto";
            btnUpdate.TextAlign = ContentAlignment.MiddleLeft;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(10, 238);
            label4.Name = "label4";
            label4.Size = new Size(84, 19);
            label4.TabIndex = 13;
            label4.Text = "Quantidade:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(9, 178);
            label3.Name = "label3";
            label3.Size = new Size(96, 19);
            label3.TabIndex = 12;
            label3.Text = "Valor Unitário:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(9, 118);
            label2.Name = "label2";
            label2.Size = new Size(49, 19);
            label2.TabIndex = 11;
            label2.Text = "Nome:";
            // 
            // inpQtd
            // 
            inpQtd.Location = new Point(13, 259);
            inpQtd.Name = "inpQtd";
            inpQtd.Size = new Size(241, 23);
            inpQtd.TabIndex = 10;
            // 
            // inpVlr
            // 
            inpVlr.Location = new Point(13, 199);
            inpVlr.Name = "inpVlr";
            inpVlr.Size = new Size(241, 23);
            inpVlr.TabIndex = 9;
            // 
            // inpNome
            // 
            inpNome.Location = new Point(13, 139);
            inpNome.Name = "inpNome";
            inpNome.Size = new Size(241, 23);
            inpNome.TabIndex = 8;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(cmbProdutos);
            Name = "Form4";
            Text = "Form4";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbProdutos;
        private Label label1;
        private Panel panel1;
        private Button btnUpdate;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox inpQtd;
        private TextBox inpVlr;
        private TextBox inpNome;
    }
}