namespace radio_chebox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void rbtfemenino_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbtmasculino_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnver_Click(object sender, EventArgs e)
        {
            if (rbtfemenino.Checked)
            {
                MessageBox.Show("Ha seleccionado " +
                    "Sexo FEMENINO", "Uso de" +
                    "Radio Botones", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            if (rbtmasculino.Checked)
            {
                MessageBox.Show("Ha seleccionado " +
                    "Sexo MASCULINO", "Uso de" +
                    "Radio Botones", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}
