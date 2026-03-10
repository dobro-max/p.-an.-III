using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Windows.Forms;

namespace SilvaCinegetica
{
    public partial class FormEdit : Form
    {
        private readonly AngajatController _angajatController;
        private readonly DepartamentController _departamentController;
        private readonly Angajat _angajat;

        public FormEdit(DatabaseContext dbContext, Angajat angajat)
        {
            InitializeComponent();
            _departamentController = new DepartamentController(dbContext);
            _angajatController = new AngajatController(dbContext, _departamentController);
            _angajat = angajat;
            LoadDepartamente();
            LoadAngajatData();
        }

        private void LoadDepartamente()
        {
            var departamente = _departamentController.GetAll();
            cmbDepartament.DataSource = departamente;
            cmbDepartament.DisplayMember = "Denumire";
            cmbDepartament.ValueMember = "DepartamentID";
        }

        private void LoadAngajatData()
        {
            txtNume.Text = _angajat.Nume;
            txtPrenume.Text = _angajat.Prenume;
            txtFunctie.Text = _angajat.Functie;
            cmbDepartament.SelectedValue = _angajat.DepartamentID;
            txtPregatire.Text = _angajat.PregatireProfesionala;
            txtSalariu.Text = _angajat.Salariu.ToString();
            txtTelefon.Text = _angajat.Telefon;
            txtEmail.Text = _angajat.EMAIL;
            dtpDataAngajarii.Value = _angajat.DataAngajarii;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                _angajat.Nume = txtNume.Text;
                _angajat.Prenume = txtPrenume.Text;
                _angajat.Functie = txtFunctie.Text;
                _angajat.DepartamentID = (int)cmbDepartament.SelectedValue;
                _angajat.PregatireProfesionala = txtPregatire.Text;
                _angajat.Salariu = decimal.Parse(txtSalariu.Text);
                _angajat.Telefon = txtTelefon.Text;
                _angajat.EMAIL = txtEmail.Text;
                _angajat.DataAngajarii = dtpDataAngajarii.Value;

                _angajatController.ActualizeazaAngajat(_angajat.AngajatID, _angajat);
                MessageBox.Show("Datele angajatului au fost actualizate!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la actualizare angajat: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
