namespace TrabalhoFinal
{
    partial class Form1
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
            addBtn = new Button();
            label1 = new Label();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvProdutos = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.HotTrack;
            panel1.Controls.Add(addBtn);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(btnDelete);
            panel1.Dock = DockStyle.Right;
            panel1.Location = new Point(561, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(239, 450);
            panel1.TabIndex = 0;
            // 
            // addBtn
            // 
            addBtn.BackColor = SystemColors.HotTrack;
            addBtn.BackgroundImageLayout = ImageLayout.None;
            addBtn.Cursor = Cursors.Hand;
            addBtn.FlatAppearance.BorderColor = Color.Black;
            addBtn.Font = new Font("MV Boli", 15F);
            addBtn.ForeColor = SystemColors.ButtonHighlight;
            addBtn.Location = new Point(18, 132);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(196, 39);
            addBtn.TabIndex = 3;
            addBtn.Text = "Adicionar Produto";
            addBtn.TextAlign = ContentAlignment.MiddleLeft;
            addBtn.UseVisualStyleBackColor = false;
            addBtn.Click += addBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 20F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(5, 9);
            label1.Name = "label1";
            label1.Size = new Size(231, 37);
            label1.TabIndex = 2;
            label1.Text = "Sistemão do João";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.HotTrack;
            btnUpdate.BackgroundImageLayout = ImageLayout.None;
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatAppearance.BorderColor = Color.Black;
            btnUpdate.Font = new Font("MV Boli", 15F);
            btnUpdate.ForeColor = SystemColors.ButtonHighlight;
            btnUpdate.Location = new Point(18, 271);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(196, 39);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Atualizar Produto";
            btnUpdate.TextAlign = ContentAlignment.MiddleLeft;
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.HotTrack;
            btnDelete.BackgroundImageLayout = ImageLayout.None;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.Black;
            btnDelete.Font = new Font("MV Boli", 15F);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(18, 200);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(196, 39);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Deletar Produto";
            btnDelete.TextAlign = ContentAlignment.MiddleLeft;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvProdutos
            // 
            dgvProdutos.BackgroundColor = SystemColors.GradientActiveCaption;
            dgvProdutos.BorderStyle = BorderStyle.Fixed3D;
            dgvProdutos.CellBorderStyle = DataGridViewCellBorderStyle.Raised;
            dgvProdutos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProdutos.GridColor = SystemColors.GradientActiveCaption;
            dgvProdutos.Location = new Point(43, 70);
            dgvProdutos.Name = "dgvProdutos";
            dgvProdutos.Size = new Size(425, 347);
            dgvProdutos.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvProdutos);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProdutos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvProdutos;
        private Label label1;
        private Button addBtn;
    }
}
