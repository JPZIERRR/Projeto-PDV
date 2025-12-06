namespace TrabalhoFinal
{
    partial class Form3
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
            btnDelete = new Button();
            label2 = new Label();
            inpId = new TextBox();
            label1 = new Label();
            panelAdd.SuspendLayout();
            SuspendLayout();
            // 
            // panelAdd
            // 
            panelAdd.BackColor = SystemColors.HotTrack;
            panelAdd.Controls.Add(btnDelete);
            panelAdd.Controls.Add(label2);
            panelAdd.Controls.Add(inpId);
            panelAdd.Controls.Add(label1);
            panelAdd.Location = new Point(221, 107);
            panelAdd.Name = "panelAdd";
            panelAdd.Size = new Size(351, 226);
            panelAdd.TabIndex = 1;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.HotTrack;
            btnDelete.BackgroundImageLayout = ImageLayout.None;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.Black;
            btnDelete.Font = new Font("MV Boli", 12F);
            btnDelete.ForeColor = SystemColors.ButtonHighlight;
            btnDelete.Location = new Point(21, 173);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(162, 29);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "Deletar Produto";
            btnDelete.TextAlign = ContentAlignment.MiddleLeft;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(17, 109);
            label2.Name = "label2";
            label2.Size = new Size(26, 19);
            label2.TabIndex = 4;
            label2.Text = "ID:";
            // 
            // inpId
            // 
            inpId.Location = new Point(21, 130);
            inpId.Name = "inpId";
            inpId.Size = new Size(241, 23);
            inpId.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Palatino Linotype", 25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(13, 26);
            label1.Name = "label1";
            label1.Size = new Size(324, 46);
            label1.TabIndex = 0;
            label1.Text = "Delete um Produto:";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelAdd);
            Name = "Form3";
            Text = "Form3";
            panelAdd.ResumeLayout(false);
            panelAdd.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelAdd;
        private Label label2;
        private TextBox inpId;
        private Label label1;
        private Button btnDelete;
    }
}