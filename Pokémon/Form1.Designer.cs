namespace Pokémon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label2 = new Label();
            label3 = new Label();
            btnBuscar = new Button();
            label4 = new Label();
            txtaltura = new TextBox();
            txtpeso = new TextBox();
            txtNome = new TextBox();
            label1 = new Label();
            txtTipo = new TextBox();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(80, 193);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 1;
            label2.Text = "Altura: ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(91, 240);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 2;
            label3.Text = "Peso: ";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(303, 100);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(75, 23);
            btnBuscar.TabIndex = 3;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 143);
            label4.Name = "label4";
            label4.Size = new Size(117, 15);
            label4.TabIndex = 4;
            label4.Text = "Nome do Pokémon: ";
            // 
            // txtaltura
            // 
            txtaltura.Location = new Point(131, 190);
            txtaltura.Name = "txtaltura";
            txtaltura.Size = new Size(155, 23);
            txtaltura.TabIndex = 6;
            // 
            // txtpeso
            // 
            txtpeso.Location = new Point(131, 237);
            txtpeso.Name = "txtpeso";
            txtpeso.Size = new Size(155, 23);
            txtpeso.TabIndex = 7;
            // 
            // txtNome
            // 
            txtNome.Location = new Point(135, 143);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(151, 23);
            txtNome.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(80, 298);
            label1.Name = "label1";
            label1.Size = new Size(37, 15);
            label1.TabIndex = 9;
            label1.Text = "Tipo: ";
            // 
            // txtTipo
            // 
            txtTipo.Location = new Point(131, 290);
            txtTipo.Name = "txtTipo";
            txtTipo.Size = new Size(145, 23);
            txtTipo.TabIndex = 10;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(292, 229);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(179, 188);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 255);
            ClientSize = new Size(464, 373);
            Controls.Add(pictureBox1);
            Controls.Add(txtTipo);
            Controls.Add(label1);
            Controls.Add(txtNome);
            Controls.Add(txtpeso);
            Controls.Add(txtaltura);
            Controls.Add(label4);
            Controls.Add(btnBuscar);
            Controls.Add(label3);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Label label3;
        private Button btnBuscar;
        private Label label4;
        private TextBox txtaltura;
        private TextBox txtpeso;
        private TextBox txtNome;
        private Label label1;
        private TextBox txtTipo;
        private PictureBox pictureBox1;
    }
}
