namespace Practica_3.vista
{
    partial class frmRegistroAlumno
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
            txtNumControl = new TextBox();
            label1 = new Label();
            txtNombre = new TextBox();
            txtpApellido = new TextBox();
            txtsApellido = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnRegistrar = new Button();
            cboxGrupo = new ComboBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // txtNumControl
            // 
            txtNumControl.Location = new Point(36, 69);
            txtNumControl.Name = "txtNumControl";
            txtNumControl.Size = new Size(179, 27);
            txtNumControl.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 46);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 1;
            label1.Text = "Num. Control";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(34, 151);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(237, 27);
            txtNombre.TabIndex = 2;
            // 
            // txtpApellido
            // 
            txtpApellido.Location = new Point(36, 228);
            txtpApellido.Name = "txtpApellido";
            txtpApellido.Size = new Size(237, 27);
            txtpApellido.TabIndex = 3;
            // 
            // txtsApellido
            // 
            txtsApellido.Location = new Point(32, 310);
            txtsApellido.Name = "txtsApellido";
            txtsApellido.Size = new Size(235, 27);
            txtsApellido.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 128);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 5;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 205);
            label3.Name = "label3";
            label3.Size = new Size(113, 20);
            label3.TabIndex = 6;
            label3.Text = "Primer Apellido";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(32, 287);
            label4.Name = "label4";
            label4.Size = new Size(129, 20);
            label4.TabIndex = 7;
            label4.Text = "Segundo Apellido";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(255, 68);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(94, 29);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "REGISTRAR";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // cboxGrupo
            // 
            cboxGrupo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboxGrupo.FormattingEnabled = true;
            cboxGrupo.Items.AddRange(new object[] { "A", "B", "C" });
            cboxGrupo.Location = new Point(296, 150);
            cboxGrupo.Name = "cboxGrupo";
            cboxGrupo.Size = new Size(78, 28);
            cboxGrupo.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(298, 120);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 10;
            label5.Text = "Grupo";
            // 
            // frmRegistroAlumno
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(395, 368);
            Controls.Add(label5);
            Controls.Add(cboxGrupo);
            Controls.Add(btnRegistrar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtsApellido);
            Controls.Add(txtpApellido);
            Controls.Add(txtNombre);
            Controls.Add(label1);
            Controls.Add(txtNumControl);
            Name = "frmRegistroAlumno";
            Text = "Registrar Alumno";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNumControl;
        private Label label1;
        private TextBox txtNombre;
        private TextBox txtpApellido;
        private TextBox txtsApellido;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnRegistrar;
        private ComboBox cboxGrupo;
        private Label label5;
    }
}