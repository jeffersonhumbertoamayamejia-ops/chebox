namespace radio_chebox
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
            label1 = new Label();
            rbtmasculino = new RadioButton();
            rbtfemenino = new RadioButton();
            btnsalir = new Button();
            groupBox1 = new GroupBox();
            btnver = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(258, 27);
            label1.Name = "label1";
            label1.Size = new Size(260, 38);
            label1.TabIndex = 0;
            label1.Text = "Seleccione el sexo ";
            // 
            // rbtmasculino
            // 
            rbtmasculino.AutoSize = true;
            rbtmasculino.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtmasculino.Location = new Point(6, 53);
            rbtmasculino.Name = "rbtmasculino";
            rbtmasculino.Size = new Size(124, 29);
            rbtmasculino.TabIndex = 1;
            rbtmasculino.TabStop = true;
            rbtmasculino.Text = "Masculino";
            rbtmasculino.UseVisualStyleBackColor = true;
            rbtmasculino.CheckedChanged += rbtmasculino_CheckedChanged;
            // 
            // rbtfemenino
            // 
            rbtfemenino.AutoSize = true;
            rbtfemenino.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            rbtfemenino.Location = new Point(180, 53);
            rbtfemenino.Name = "rbtfemenino";
            rbtfemenino.Size = new Size(120, 29);
            rbtfemenino.TabIndex = 2;
            rbtfemenino.TabStop = true;
            rbtfemenino.Text = "Femenino";
            rbtfemenino.UseVisualStyleBackColor = true;
            rbtfemenino.CheckedChanged += rbtfemenino_CheckedChanged;
            // 
            // btnsalir
            // 
            btnsalir.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnsalir.Location = new Point(421, 259);
            btnsalir.Name = "btnsalir";
            btnsalir.Size = new Size(112, 45);
            btnsalir.TabIndex = 3;
            btnsalir.Text = "SALIR";
            btnsalir.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbtfemenino);
            groupBox1.Controls.Add(rbtmasculino);
            groupBox1.Location = new Point(233, 82);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(297, 150);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Elija una opcion";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // btnver
            // 
            btnver.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnver.Location = new Point(233, 259);
            btnver.Name = "btnver";
            btnver.Size = new Size(112, 45);
            btnver.TabIndex = 3;
            btnver.Text = "Ver";
            btnver.UseVisualStyleBackColor = true;
            btnver.Click += btnver_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnver);
            Controls.Add(groupBox1);
            Controls.Add(btnsalir);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RadioButton rbtmasculino;
        private RadioButton rbtfemenino;
        private Button btnsalir;
        private GroupBox groupBox1;
        private Button btnver;
    }
}
