namespace Practica_3
{
    partial class FrmMenu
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
            btnRegistroA = new Button();
            Asistencias = new Label();
            menuStrip1 = new MenuStrip();
            salirToolStripMenuItem = new ToolStripMenuItem();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            btnRegisAsistencia = new Button();
            dtpFecha = new DateTimePicker();
            splitContainer1 = new SplitContainer();
            label5 = new Label();
            cboxGrupo = new ComboBox();
            label1 = new Label();
            txtNumControl = new TextBox();
            dgvAlumnos = new DataGridView();
            btnEliminar = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            SuspendLayout();
            // 
            // btnRegistroA
            // 
            btnRegistroA.Location = new Point(699, 15);
            btnRegistroA.Name = "btnRegistroA";
            btnRegistroA.Size = new Size(134, 28);
            btnRegistroA.TabIndex = 0;
            btnRegistroA.Text = "Registrar Alumno";
            btnRegistroA.UseVisualStyleBackColor = true;
            btnRegistroA.Click += btnRegistroA_Click;
            // 
            // Asistencias
            // 
            Asistencias.AutoSize = true;
            Asistencias.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Asistencias.Location = new Point(12, 18);
            Asistencias.Name = "Asistencias";
            Asistencias.Size = new Size(50, 22);
            Asistencias.TabIndex = 1;
            Asistencias.Text = "Fecha";
            Asistencias.Click += Asistencias_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { salirToolStripMenuItem, archivoToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(942, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(52, 24);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(154, 24);
            archivoToolStripMenuItem.Text = "Registro Asistencias";
            archivoToolStripMenuItem.Click += archivoToolStripMenuItem_Click;
            // 
            // btnRegisAsistencia
            // 
            btnRegisAsistencia.Location = new Point(519, 14);
            btnRegisAsistencia.Name = "btnRegisAsistencia";
            btnRegisAsistencia.Size = new Size(156, 28);
            btnRegisAsistencia.TabIndex = 3;
            btnRegisAsistencia.Text = "Registrar Asistencia";
            btnRegisAsistencia.UseVisualStyleBackColor = true;
            btnRegisAsistencia.Click += btnRegisAsistencia_Click;
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(68, 15);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(194, 27);
            dtpFecha.TabIndex = 4;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 28);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnEliminar);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(cboxGrupo);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(txtNumControl);
            splitContainer1.Panel1.Controls.Add(btnRegistroA);
            splitContainer1.Panel1.Controls.Add(Asistencias);
            splitContainer1.Panel1.Controls.Add(btnRegisAsistencia);
            splitContainer1.Panel1.Controls.Add(dtpFecha);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvAlumnos);
            splitContainer1.Size = new Size(942, 422);
            splitContainer1.SplitterDistance = 88;
            splitContainer1.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(854, 2);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 12;
            label5.Text = "Grupo";
            // 
            // cboxGrupo
            // 
            cboxGrupo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboxGrupo.FormattingEnabled = true;
            cboxGrupo.Items.AddRange(new object[] { "A", "B", "C" });
            cboxGrupo.Location = new Point(852, 32);
            cboxGrupo.Name = "cboxGrupo";
            cboxGrupo.Size = new Size(78, 28);
            cboxGrupo.TabIndex = 11;
            cboxGrupo.SelectedIndexChanged += cboxGrupo_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(282, 17);
            label1.Name = "label1";
            label1.Size = new Size(90, 22);
            label1.TabIndex = 6;
            label1.Text = "Num.Control";
            // 
            // txtNumControl
            // 
            txtNumControl.Location = new Point(378, 15);
            txtNumControl.Name = "txtNumControl";
            txtNumControl.Size = new Size(125, 27);
            txtNumControl.TabIndex = 5;
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.AllowUserToAddRows = false;
            dgvAlumnos.AllowUserToDeleteRows = false;
            dgvAlumnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.Dock = DockStyle.Fill;
            dgvAlumnos.Location = new Point(0, 0);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.ReadOnly = true;
            dgvAlumnos.RowHeadersWidth = 51;
            dgvAlumnos.Size = new Size(942, 330);
            dgvAlumnos.TabIndex = 0;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(699, 51);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(134, 29);
            btnEliminar.TabIndex = 13;
            btnEliminar.Text = "Eliminar Alumno";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(942, 450);
            Controls.Add(splitContainer1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FrmMenu";
            Text = "Menu";
            Activated += FrmMenu_Activated;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegistroA;
        private Label Asistencias;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem salirToolStripMenuItem;
        private Button btnRegisAsistencia;
        private DateTimePicker dtpFecha;
        private SplitContainer splitContainer1;
        private DataGridView dgvAlumnos;
        private Label label1;
        private TextBox txtNumControl;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private Label label5;
        private ComboBox cboxGrupo;
        private Button btnEliminar;
    }
}
