namespace TabControl
{
    public partial class frmDemoTabControl : Form
    {
        private TabPage tpBeca;
        private TextBox txtMotivoBeca;
        public frmDemoTabControl()
        {
            InitializeComponent();
        }

        private void frmDemoTabControl_Load(object sender, EventArgs e)
        {
            cmbMateria.Items.Add("Programación Visual");
            cmbMateria.Items.Add("Programación Visual");
            cmbMateria.Items.Add("Ingenierìa de software");
            cmbMateria.Items.Add("Redes de computadoras");
        }

        private void tabControl1_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPageIndex > 0 &&
                (string.IsNullOrWhiteSpace(txtnombre.Text) || string.IsNullOrWhiteSpace(txtcorreo.Text)))
            {
                MessageBox.Show("Complete su nombre y correo anes de avanzar.");
                e.Cancel = true;
                return;
            }
            if (e.TabPageIndex > tabAsistente.TabPages.IndexOf(tpCurso) && cmbMateria.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione una materia.");
                e.Cancel = true;
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabAsistente.SelectedTab == tpResumen)
            {
                string nombre = txtnombre.Text.Trim();
                string correo = txtcorreo.Text.Trim();

                string materia;
                if (cmbMateria.SelectedItem != null)
                {
                    materia = cmbMateria.SelectedItem.ToString();
                }
                else
                {
                    materia = "No seleccionada";
                }

                string beca;
                if (chkBeca.Checked)
                {
                    beca = "Sí";
                }
                else
                {
                    beca = "No";
                }

                string resumen = "Resumen de datos:\r\n\r\n" +
                                 "Nombre completo: " + nombre + "\r\n" +
                                 "Correo electrónico: " + correo + "\r\n" +
                                 "Materia elegida: " + materia + "\r\n" +
                                 "Solicitó beca: " + beca;

                if (chkBeca.Checked && txtMotivoBeca != null && !string.IsNullOrWhiteSpace(txtMotivoBeca.Text))
                {
                    resumen = resumen + "\r\nMotivo de beca: " + txtMotivoBeca.Text.Trim();
                }

                lblResumen.Text = resumen;
            }

        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 1;
        }

        private void btnAnterior2_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 0;
        }

        private void btnSiguiente2_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = 2;
        }

        private void btnAnterior3_Click(object sender, EventArgs e)
        {
            tabAsistente.SelectedIndex = tabAsistente.SelectedIndex - 1;
        }

        private void chkBeca_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBeca.Checked)
            {
                tpBeca = new TabPage();
                tpBeca.Name = "tpBeca";
                tpBeca.Text = "Beca";
                tpBeca.UseVisualStyleBackColor = true;

                Label lblMotivoBeca = new Label();
                lblMotivoBeca.AutoSize = true;
                lblMotivoBeca.Location = new Point(24, 24);
                lblMotivoBeca.Text = "Motivo de solicitud";

                txtMotivoBeca = new TextBox();
                txtMotivoBeca.Name = "txtMotivoBeca";
                txtMotivoBeca.Multiline = true;
                txtMotivoBeca.Location = new Point(24, 50);
                txtMotivoBeca.Size = new Size(430, 150);

                tpBeca.Controls.Add(lblMotivoBeca);
                tpBeca.Controls.Add(txtMotivoBeca);

                tabAsistente.TabPages.Insert(2, tpBeca);
            }
            else
            {
                tabAsistente.TabPages.Remove(tpBeca);
            }
        }
    }
}
