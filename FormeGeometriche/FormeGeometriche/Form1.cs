namespace FormeGeometriche
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcola_Click(object sender, EventArgs e)
        {
            // 1. Controllo che l'input non sia vuoto o non numerico
            if (!double.TryParse(txtMisura.Text, out double misura))
            {
                MessageBox.Show("Inserisci un numero valido.", "Errore di input");
                return;
            }

            try
            {
                // 2. Creazione della figura scelta usando i nomi esatti delle classi del tuo compagno
                FiguraGeometrica figura = null;

                switch (cmbFigura.SelectedItem?.ToString())
                {
                    case "Quadrato":
                        figura = new Quadrato(misura);
                        break;
                    case "Cerchio":
                        figura = new Cerchio(misura);
                        break;
                    case "Triangolo Equilatero":
                        figura = new TriangoloEquilatero(misura);
                        break;
                    default:
                        MessageBox.Show("Seleziona una figura.");
                        return;
                }

                // 3. Calcolo usando SOLO il contratto FiguraGeometrica (nessuna formula qui!)
                double area = figura.calcolaArea();
                double perimetro = figura.calcolaPerimetro();

                // 4. Stampa dei risultati arrotondati a 2 decimali
                lblArea.Text = $"Area: {area:F2}";
                lblPerimetro.Text = $"Perimetro: {perimetro:F2}";
            }
            catch (ArgumentException ex)
            {
                // Cattura l'errore se la misura è <= 0
                MessageBox.Show(ex.Message, "Valore non valido");
            }
        }
    }
}
