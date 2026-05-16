namespace SistemaDeNotas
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
            cboTipo = new ComboBox();
            btnEjecutar = new Button();
            txtNombre = new TextBox();
            lblNombre = new Label();
            txtNota = new TextBox();
            lblNota = new Label();
            label1 = new Label();
            lstHistorial = new ListBox();
            lblSeleccion = new Label();
            progressBar = new ProgressBar();
            SuspendLayout();
            // 
            // cboTipo
            // 
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Ingresar Nota", "Ver Reporte", "Estadisticas" });
            cboTipo.Location = new Point(66, 91);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(223, 23);
            cboTipo.TabIndex = 0;
            // 
            // btnEjecutar
            // 
            btnEjecutar.Location = new Point(114, 129);
            btnEjecutar.Name = "btnEjecutar";
            btnEjecutar.Size = new Size(126, 49);
            btnEjecutar.TabIndex = 1;
            btnEjecutar.Text = "Ejecutar";
            btnEjecutar.UseVisualStyleBackColor = true;
            btnEjecutar.Click += btnEjecutar_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(66, 252);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(223, 23);
            txtNombre.TabIndex = 2;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(115, 234);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(125, 15);
            lblNombre.TabIndex = 3;
            lblNombre.Text = "Nombre de Estudiante";
            // 
            // txtNota
            // 
            txtNota.Location = new Point(66, 340);
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(229, 23);
            txtNota.TabIndex = 4;
            // 
            // lblNota
            // 
            lblNota.AutoSize = true;
            lblNota.Location = new Point(159, 322);
            lblNota.Name = "lblNota";
            lblNota.Size = new Size(33, 15);
            lblNota.TabIndex = 5;
            lblNota.Text = "Nota";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(452, 146);
            label1.Name = "label1";
            label1.Size = new Size(96, 15);
            label1.TabIndex = 6;
            label1.Text = "Historial de Nota";
            // 
            // lstHistorial
            // 
            lstHistorial.FormattingEnabled = true;
            lstHistorial.Location = new Point(373, 177);
            lstHistorial.Name = "lstHistorial";
            lstHistorial.Size = new Size(175, 259);
            lstHistorial.TabIndex = 7;
            // 
            // lblSeleccion
            // 
            lblSeleccion.AutoSize = true;
            lblSeleccion.Location = new Point(145, 73);
            lblSeleccion.Name = "lblSeleccion";
            lblSeleccion.Size = new Size(57, 15);
            lblSeleccion.TabIndex = 8;
            lblSeleccion.Text = "Opciones";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(66, 456);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(482, 36);
            progressBar.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(671, 613);
            Controls.Add(progressBar);
            Controls.Add(lblSeleccion);
            Controls.Add(lstHistorial);
            Controls.Add(label1);
            Controls.Add(lblNota);
            Controls.Add(txtNota);
            Controls.Add(lblNombre);
            Controls.Add(txtNombre);
            Controls.Add(btnEjecutar);
            Controls.Add(cboTipo);
            Name = "Form1";
            Text = "Sistema De Notas";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboTipo;
        private Button btnEjecutar;
        private TextBox txtNombre;
        private Label lblNombre;
        private TextBox txtNota;
        private Label lblNota;
        private Label label1;
        private ListBox lstHistorial;
        private Label lblSeleccion;
        private ProgressBar progressBar;
    }
}
