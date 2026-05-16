using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SistemaDeNotas
{
    public partial class Form1 : Form
    {
        string[] nombre = new string[5];
        double[] nota = new double[5];
        string[] letra = new string[5];
        int contador = 0;
        double promedio;
        public Form1()

        {
            InitializeComponent();
            cboTipo.SelectedIndex = 0;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnEjecutar_Click(object sender, EventArgs e)
        {


            switch (cboTipo.SelectedIndex)
            {
                case 0:
                    if (!double.TryParse(txtNota.Text, out nota[contador]) ||
                    string.IsNullOrWhiteSpace(txtNombre.Text))
                    {
                        MessageBox.Show("DEBE COMPLETAR TODOS LOS CAMPOS",
                             "Error", MessageBoxButtons.OK,
                             MessageBoxIcon.Warning);
                        return;
                    }
                    nombre[contador] = txtNombre.Text;
                    string entrada = $"Nombre: {nombre[contador]} Nota: {nota[contador]}";
                    lstHistorial.Items.Insert(0, entrada);
                    contador++;
                    break;
                case 1:
                    lstHistorial.Items.Clear();
                    for (int i = 0; i < contador; i++)
                    {
                        string entrad = $"Nombre: {nombre[i]} Nota: {nota[i]}";
                        lstHistorial.Items.Insert(0, entrad);
                    }
                    for (int i = 0; i < contador; i++)
                    {
                        promedio = (nota[0] + nota[1] + nota[2] + nota[3] + nota[4]) / contador;


                    }
                    string entr = $"Promedio: {promedio}";
                    lstHistorial.Items.Insert(0, entr);



                    break;
                case 2:
                    progressBar1.Minimum = 0;
                    progressBar1.Maximum = 100;
                    progressBar1.Value = (int)nota[contador];

                    break;
                case 3:
                    break;





            }
    }
}
