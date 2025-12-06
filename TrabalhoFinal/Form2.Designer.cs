namespace TrabalhoFinal
{
    partial class Form2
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
            panelAdd = new Panel();
            btnAdd = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            inpQtd = new TextBox();
            inpVlr = new TextBox();
            inpNome = new TextBox();
            label1 = new Label();
            panelAdd.SuspendLayout();
            SuspendLayout();
            // 
            // panelAdd
            // 
            panelAdd.BackColor = SystemColors.HotTrack;
            panelAdd.Controls.Add(btnAdd);
            panelAdd.Controls.Add(label4);
            panelAdd.Controls.Add(label3);
            panelAdd.Controls.Add(label2);
            panelAdd.Controls.Add(inpQtd);
            panelAdd.Controls.Add(inpVlr);
            panelAdd.Controls.Add(inpNome);
            panelAdd.Controls.Add(label1);
            panelAdd.Location = new Point(219, 55);
            panelAdd.Name = "panelAdd";
            panelAdd.Size = new Size(354, 360);
            panelAdd.TabIndex = 0;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = SystemColors.HotTrack;
            btnAdd.BackgroundImageLayout = ImageLayout.None;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.Black;
            btnAdd.Font = new Font("MV Boli", 12F);
            btnAdd.ForeColor = SystemColors.ButtonHighlight;
            btnAdd.Location = new Point(25, 293);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(162, 29);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Adicionar Produto";
            btnAdd.TextAlign = ContentAlignment.MiddleLeft;
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(22, 228);
            label4.Name = "label4";
            label4.Size = new Size(84, 19);
            label4.TabIndex = 6;
            label4.Text = "Quantidade:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(21, 168);
            label3.Name = "label3";
            label3.Size = new Size(96, 19);
            label3.TabIndex = 5;
            label3.Text = "Valor Unitário:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(21, 108);
            label2.Name = "label2";
            label2.Size = new Size(49, 19);
            label2.TabIndex = 4;
            label2.Text = "Nome:";
            // 
            // inpQtd
            // 
            inpQtd.Location = new Point(25, 249);
            inpQtd.Name = "inpQtd";
            inpQtd.Size = new Size(241, 23);
            inpQtd.TabIndex = 3;
            // 
            // inpVlr
            // 
            inpVlr.Location = new Point(25, 189);
            inpVlr.Name = "inpVlr";
            inpVlr.Size = new Size(241, 23);
            inpVlr.TabIndex = 2;
            // 
            // inpNome
            // 
            inpNome.Location = new Point(25, 129);
            inpNome.Name = "inpNome";
            inpNome.Size = new Size(241, 23);
            inpNome.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(13, 29);
            label1.Name = "label1";
            label1.Size = new Size(332, 46);
            label1.TabIndex = 0;
            label1.Text = "Adicione o Produto:";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(panelAdd);
            Name = "Form2";
            Text = "Form2";
            panelAdd.ResumeLayout(false);
            panelAdd.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelAdd;
        private Label label1;
        private Label label3;
        private Label label2;
        private TextBox inpQtd;
        private TextBox inpVlr;
        private TextBox inpNome;
        private Label label4;
        private Button btnAdd;
    }
}