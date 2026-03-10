using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SilvaCinegetica.Views
{
    public partial class FormMainMenu : Form
    {
        private readonly DatabaseContext _dbContext;
        private readonly Utilizator _currentUser;
        private AngajatController _angajatController;
        private DepartamentController _departamentController;
        private UtilizatorController _utilizatorController;
        private RaportController _raportController;

        public FormMainMenu(DatabaseContext dbContext, Utilizator currentUser)
        {
            InitializeComponent();
            _dbContext = dbContext;
            _currentUser = currentUser;
            InitializeControllers();
            DisplayWelcomeMessage();
            RefreshAngajatiList();
            ApplyRoleBasedPermissions();
        }

        private void InitializeControllers()
        {
            _departamentController = new DepartamentController(_dbContext);
            _angajatController = new AngajatController(_dbContext, _departamentController);
            _utilizatorController = new UtilizatorController(_dbContext);
            _raportController = new RaportController(_dbContext);
        }

        private void ApplyRoleBasedPermissions()
        {
            var user = _currentUser;

            btnGestioneaza.Visible = _currentUser.Rol == "Administrator";

            // Toate celelalte funcționalități sunt disponibile pentru Manager
            btnPromovare.Visible = _currentUser.Rol == "Administrator" || _currentUser.Rol == "Manager";
            btnRapoarte.Visible = _currentUser.Rol == "Administrator" || _currentUser.Rol == "Manager";
            btnSalarii.Visible = _currentUser.Rol == "Administrator" || _currentUser.Rol == "Manager";
            btnAdaugaAngajat.Visible = _currentUser.Rol == "Administrator" || _currentUser.Rol == "Manager";
            btnActualizeaza.Visible = _currentUser.Rol == "Administrator" || _currentUser.Rol == "Manager";
            btnSterge.Visible = _currentUser.Rol == "Administrator" || _currentUser.Rol == "Manager";
        }

        private void DisplayWelcomeMessage()
        {
            string welcomeText = $"Bun venit: {_currentUser.Rol} - {_currentUser.Username}";
            label1.Text = welcomeText;
        }

        private void btnAdaugaAngajat_Click(object sender, EventArgs e)
        {
            var form = new FormAdauga(_dbContext, _currentUser);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshAngajatiList();
            }
        }
        private void btnPromovare_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new FormPromovare(_dbContext, _currentUser); 
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshAngajatiList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening promotion form: {ex.Message}");
            }
        }

        private void btnEditAngajat_Click(object sender, EventArgs e)
        {
            if (dataGridViewAngajati.SelectedRows.Count > 0)
            {
                var selectedAngajat = (Angajat)dataGridViewAngajati.SelectedRows[0].DataBoundItem;
                var form = new FormEdit(_dbContext, selectedAngajat);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    RefreshAngajatiList();
                }
            }
            else
            {
                MessageBox.Show("Selectați un angajat pentru editare!");
            }
        }

        private void btnStergeAngajat_Click(object sender, EventArgs e)
        {
            if (dataGridViewAngajati.SelectedRows.Count > 0)
            {
                var selectedAngajat = (Angajat)dataGridViewAngajati.SelectedRows[0].DataBoundItem;
                _angajatController.StergeAngajat(selectedAngajat.AngajatID);
                RefreshAngajatiList();
                MessageBox.Show("Angajat șters cu succes!");
            }
            else
            {
                MessageBox.Show("Selectați un angajat pentru ștergere!");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtCauta.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                RefreshAngajatiList();
                return;
            }

            var filteredList = _angajatController.GetAll()
                .Where(a => a.Nume.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                            a.Prenume.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                            a.Functie.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                .ToList();

            dataGridViewAngajati.DataSource = filteredList;
        }

        private void btnSorteazaAngajati_Click(object sender, EventArgs e)
        {
            dataGridViewAngajati.DataSource = _angajatController.GetAngajatiSortatiDupaNume();
        }

        private void btnGestionareUtilizatori_Click(object sender, EventArgs e)
        {
            var form = new FormGestionareUtilizatori(_dbContext);
            form.ShowDialog();
        }

        private void btnRapoarte_Click(object sender, EventArgs e)
        {
            var form = new FormRapoarte(_dbContext, _currentUser);
            form.ShowDialog();
        }

        private void btnSalarii_Click(object sender, EventArgs e)
        {
            var form = new FormSalarii(_dbContext);
            if (form.ShowDialog() == DialogResult.OK)
            {
                RefreshAngajatiList();
            }
        }

        private void RefreshAngajatiList()
        {
            dataGridViewAngajati.DataSource = _angajatController.GetAll();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
