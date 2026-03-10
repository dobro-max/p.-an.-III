using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Windows.Forms;

namespace SilvaCinegetica
{
    public partial class FormAdauga : Form
    {
        private readonly AngajatController _angajatController;
        private readonly DepartamentController _departamentController;
        private readonly Utilizator _currentUser;

        public FormAdauga(DatabaseContext dbContext, Utilizator currentUser)
        {
            InitializeComponent();
            _departamentController = new DepartamentController(dbContext);
            _angajatController = new AngajatController(dbContext, _departamentController);
            _currentUser = currentUser;
            LoadDepartamente();

            if (!AuthHelper.HasPermission(currentUser, "GeneratePromotions"))
            {
                MessageBox.Show("Nu aveți permisiunea de a accesa această funcționalitate!");
                this.Close();
                return;
            }
        }

        private void LoadDepartamente()
        {
            try
            {
                var departamente = _departamentController.GetAll();
                cmbDepartament.DataSource = departamente;
                cmbDepartament.DisplayMember = "Denumire";
                cmbDepartament.ValueMember = "DepartamentID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea departamentelor: {ex.Message}");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var angajat = new Angajat
                {
                    Nume = txtNume.Text,
                    Prenume = txtPrenume.Text,
                    Functie = txtFunctie.Text,
                    DepartamentID = (int)cmbDepartament.SelectedValue,
                    PregatireProfesionala = txtPregatire.Text,
                    Salariu = decimal.Parse(txtSalariu.Text),
                    Telefon = txtTelefon.Text,
                    EMAIL = txtEmail.Text,
                    DataAngajarii = dtpDataAngajarii.Value
                };

                _angajatController.AdaugaAngajat(angajat);
                MessageBox.Show("Angajat adăugat cu succes!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la adăugare angajat: {ex.Message}");
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
