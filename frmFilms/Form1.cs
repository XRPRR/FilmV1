using System.Security.Cryptography.X509Certificates;
using Film;

namespace frmFilms
{


    public partial class FrmMenu : Form
    {
        List<Acteur> listActeur;
        public FrmMenu()
        {
            InitializeComponent();
            listActeur =  new List<Acteur>();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Acteur acteur1 = new Acteur();
            foreach (Acteur acteur in listActeur)
            {
                if (acteur.getNom() == txtNom.Text)
                {
                    acteur1 = acteur;
                }
            }

        }

        private void btnValider_Click(object sender, EventArgs e)
        {
 

            listActeur[i] = new Acteur (Convert.ToInt16(txtID.Text), txtNom.Text, txtPrenom.Text, Convert.ToInt16(txtAnneeNaissance.Text));
            i++;
            if (i ==listActeur.Length)
            {
                MessageBox.Show("Tableau d'acteurs rempli");
                btnValider.Enabled = false;
            }
            txtID.Clear();
            txtNom.Clear();
            txtPrenom.Clear();
            txtAnneeNaissance.Clear();
        }
    }
}
