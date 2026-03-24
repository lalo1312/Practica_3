namespace Practica_3.vista
{
    partial class frmReporte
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
            splitContainer1 = new SplitContainer();
            btnBuscar = new Button();
            label1 = new Label();
            txtNumControl = new TextBox();
            btnTodas = new Button();
            Asistencias = new Label();
            dtpFecha = new DateTimePicker();
            label5 = new Label();
            cboxGrupo = new ComboBox();
            dgvAlumnos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(btnBuscar);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(txtNumControl);
            splitContainer1.Panel1.Controls.Add(btnTodas);
            splitContainer1.Panel1.Controls.Add(Asistencias);
            splitContainer1.Panel1.Controls.Add(dtpFecha);
            splitContainer1.Panel1.Controls.Add(label5);
            splitContainer1.Panel1.Controls.Add(cboxGrupo);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dgvAlumnos);
            splitContainer1.Size = new Size(800, 450);
            splitContainer1.SplitterDistance = 82;
            splitContainer1.TabIndex = 0;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(628, 25);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(145, 27);
            btnBuscar.TabIndex = 20;
            btnBuscar.Text = "Buscar Alumno";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(381, 29);
            label1.Name = "label1";
            label1.Size = new Size(41, 22);
            label1.TabIndex = 19;
            label1.Text = "Num";
            // 
            // txtNumControl
            // 
            txtNumControl.Location = new Point(437, 25);
            txtNumControl.Name = "txtNumControl";
            txtNumControl.Size = new Size(176, 27);
            txtNumControl.TabIndex = 18;
            txtNumControl.TextChanged += txtNumControl_TextChanged;
            // 
            // btnTodas
            // 
            btnTodas.Location = new Point(184, 45);
            btnTodas.Name = "btnTodas";
            btnTodas.Size = new Size(128, 29);
            btnTodas.TabIndex = 17;
            btnTodas.Text = "Asistencias";
            btnTodas.UseVisualStyleBackColor = true;
            btnTodas.Click += btnTodas_Click;
            // 
            // Asistencias
            // 
            Asistencias.AutoSize = true;
            Asistencias.Font = new Font("Arial Narrow", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Asistencias.Location = new Point(99, 15);
            Asistencias.Name = "Asistencias";
            Asistencias.Size = new Size(50, 22);
            Asistencias.TabIndex = 15;
            Asistencias.Text = "Fecha";
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(155, 12);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(194, 27);
            dtpFecha.TabIndex = 16;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 9);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 14;
            label5.Text = "Grupo";
            // 
            // cboxGrupo
            // 
            cboxGrupo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboxGrupo.FormattingEnabled = true;
            cboxGrupo.Items.AddRange(new object[] { "A", "B", "C" });
            cboxGrupo.Location = new Point(10, 39);
            cboxGrupo.Name = "cboxGrupo";
            cboxGrupo.Size = new Size(78, 28);
            cboxGrupo.TabIndex = 13;
            cboxGrupo.SelectedIndexChanged += cboxGrupo_SelectedIndexChanged;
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
            dgvAlumnos.Size = new Size(800, 364);
            dgvAlumnos.TabIndex = 0;
            // 
            // frmReporte
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer1);
            Name = "frmReporte";
            Text = "Reporte";
            Activated += frmReporte_Activated;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Label label5;
        private ComboBox cboxGrupo;
        private DataGridView dgvAlumnos;
        private Label Asistencias;
        private DateTimePicker dtpFecha;
        private Button btnBuscar;
        private Label label1;
        private TextBox txtNumControl;
        private Button btnTodas;
    }
}