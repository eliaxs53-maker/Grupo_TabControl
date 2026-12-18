namespace TabControl
{
    partial class frmDemoTabControl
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
            txtnombre = new TextBox();
            txtcorreo = new TextBox();
            tabAsistente = new System.Windows.Forms.TabControl();
            tabPage1 = new TabPage();
            btnSiguiente = new Button();
            label2 = new Label();
            label1 = new Label();
            chkBeca = new CheckBox();
            tpCurso = new TabPage();
            btnSiguiente2 = new Button();
            lblMateria = new Label();
            btnAnterior2 = new Button();
            cmbMateria = new ComboBox();
            tpResumen = new TabPage();
            btnConfirmar = new Button();
            btnAnterior3 = new Button();
            lblResumen = new Label();
            tabAsistente.SuspendLayout();
            tabPage1.SuspendLayout();
            tpCurso.SuspendLayout();
            tpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // txtnombre
            // 
            txtnombre.Location = new Point(175, 39);
            txtnombre.Name = "txtnombre";
            txtnombre.Size = new Size(100, 23);
            txtnombre.TabIndex = 1;
            // 
            // txtcorreo
            // 
            txtcorreo.Location = new Point(175, 86);
            txtcorreo.Name = "txtcorreo";
            txtcorreo.Size = new Size(100, 23);
            txtcorreo.TabIndex = 2;
            // 
            // tabAsistente
            // 
            tabAsistente.Controls.Add(tabPage1);
            tabAsistente.Controls.Add(tpCurso);
            tabAsistente.Controls.Add(tpResumen);
            tabAsistente.Location = new Point(31, 22);
            tabAsistente.Name = "tabAsistente";
            tabAsistente.SelectedIndex = 0;
            tabAsistente.Size = new Size(493, 396);
            tabAsistente.TabIndex = 3;
            tabAsistente.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            tabAsistente.Selecting += tabControl1_Selecting;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(btnSiguiente);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(txtnombre);
            tabPage1.Controls.Add(txtcorreo);
            tabPage1.Controls.Add(chkBeca);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(485, 368);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "1. Datos";
            tabPage1.UseVisualStyleBackColor = true;
            tabPage1.Click += tabPage1_Click;
            // 
            // btnSiguiente
            // 
            btnSiguiente.Location = new Point(106, 242);
            btnSiguiente.Name = "btnSiguiente";
            btnSiguiente.Size = new Size(75, 23);
            btnSiguiente.TabIndex = 5;
            btnSiguiente.Text = "Siguiente";
            btnSiguiente.UseVisualStyleBackColor = true;
            btnSiguiente.Click += btnSiguiente_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 86);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 4;
            label2.Text = "Correo:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 39);
            label1.Name = "label1";
            label1.Size = new Size(120, 15);
            label1.TabIndex = 3;
            label1.Text = "Nombres Completos:";
            // 
            // chkBeca
            // 
            chkBeca.AutoSize = true;
            chkBeca.Location = new Point(58, 151);
            chkBeca.Name = "chkBeca";
            chkBeca.Size = new Size(156, 19);
            chkBeca.TabIndex = 1;
            chkBeca.Text = "Solicitar beca academica";
            chkBeca.UseVisualStyleBackColor = true;
            chkBeca.CheckedChanged += chkBeca_CheckedChanged;
            // 
            // tpCurso
            // 
            tpCurso.Controls.Add(btnSiguiente2);
            tpCurso.Controls.Add(lblMateria);
            tpCurso.Controls.Add(btnAnterior2);
            tpCurso.Controls.Add(cmbMateria);
            tpCurso.Location = new Point(4, 24);
            tpCurso.Name = "tpCurso";
            tpCurso.Padding = new Padding(3);
            tpCurso.Size = new Size(485, 368);
            tpCurso.TabIndex = 1;
            tpCurso.Text = "2. Selección de materia";
            tpCurso.UseVisualStyleBackColor = true;
            // 
            // btnSiguiente2
            // 
            btnSiguiente2.Location = new Point(228, 218);
            btnSiguiente2.Name = "btnSiguiente2";
            btnSiguiente2.Size = new Size(75, 23);
            btnSiguiente2.TabIndex = 4;
            btnSiguiente2.Text = "Siguiente";
            btnSiguiente2.UseVisualStyleBackColor = true;
            btnSiguiente2.Click += btnSiguiente2_Click;
            // 
            // lblMateria
            // 
            lblMateria.AutoSize = true;
            lblMateria.Location = new Point(48, 85);
            lblMateria.Name = "lblMateria";
            lblMateria.Size = new Size(132, 15);
            lblMateria.TabIndex = 3;
            lblMateria.Text = "Seleccione una materia:";
            // 
            // btnAnterior2
            // 
            btnAnterior2.Location = new Point(48, 218);
            btnAnterior2.Name = "btnAnterior2";
            btnAnterior2.Size = new Size(75, 23);
            btnAnterior2.TabIndex = 1;
            btnAnterior2.Text = "Anterior";
            btnAnterior2.UseVisualStyleBackColor = true;
            btnAnterior2.Click += btnAnterior2_Click;
            // 
            // cmbMateria
            // 
            cmbMateria.FormattingEnabled = true;
            cmbMateria.Location = new Point(48, 153);
            cmbMateria.Name = "cmbMateria";
            cmbMateria.Size = new Size(179, 23);
            cmbMateria.TabIndex = 0;
            // 
            // tpResumen
            // 
            tpResumen.Controls.Add(btnConfirmar);
            tpResumen.Controls.Add(btnAnterior3);
            tpResumen.Controls.Add(lblResumen);
            tpResumen.Location = new Point(4, 24);
            tpResumen.Name = "tpResumen";
            tpResumen.Padding = new Padding(3);
            tpResumen.Size = new Size(485, 368);
            tpResumen.TabIndex = 2;
            tpResumen.Text = "3. Resumen";
            tpResumen.UseVisualStyleBackColor = true;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(177, 197);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(75, 23);
            btnConfirmar.TabIndex = 2;
            btnConfirmar.Text = "Confirmar";
            btnConfirmar.UseVisualStyleBackColor = true;
            // 
            // btnAnterior3
            // 
            btnAnterior3.Location = new Point(42, 197);
            btnAnterior3.Name = "btnAnterior3";
            btnAnterior3.Size = new Size(75, 23);
            btnAnterior3.TabIndex = 1;
            btnAnterior3.Text = "Anterior";
            btnAnterior3.UseVisualStyleBackColor = true;
            btnAnterior3.Click += btnAnterior3_Click;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Location = new Point(42, 52);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(107, 15);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Resumen de datos:";
            // 
            // frmDemoTabControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(570, 450);
            Controls.Add(tabAsistente);
            Name = "frmDemoTabControl";
            Text = "Aplicación de registro";
            Load += frmDemoTabControl_Load;
            tabAsistente.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tpCurso.ResumeLayout(false);
            tpCurso.PerformLayout();
            tpResumen.ResumeLayout(false);
            tpResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private TextBox txtnombre;
        private TextBox txtcorreo;
        private System.Windows.Forms.TabControl tabAsistente;
        private TabPage tabPage1;
        private TabPage tpCurso;
        private Label label2;
        private Label label1;
        private CheckBox chkBeca;
        private Button button2;
        private Button btnAnterior2;
        private ComboBox cmbMateria;
        private Button btnSiguiente;
        private Label lblMateria;
        private TabPage tpResumen;
        private Button btnConfirmar;
        private Button btnAnterior3;
        private Label lblResumen;
        private Button btnSiguiente2;
    }
}
