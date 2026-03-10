using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Windows.Forms;

namespace SilvaCinegetica.Views
{
    public partial class FormAdaugaUtilizator : Form
    {
        private readonly UtilizatorController _utilizatorController;

        public FormAdaugaUtilizator(DatabaseContext dbContext)
        {
            InitializeComponent();
            _utilizatorController = new UtilizatorController(dbContext);
            cmbRol.Items.AddRange(new[] { "Administrator", "Manager", "Angajat" });
            cmbRol.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtUsername.Text) ||
                    string.IsNullOrEmpty(txtParola.Text) ||
                    string.IsNullOrEmpty(txtConfirmParola.Text))
                {
                    MessageBox.Show("Completați toate câmpurile!");
                    return;
                }

                if (txtParola.Text != txtConfirmParola.Text)
                {
                    MessageBox.Show("Parolele nu coincid!");
                    return;
                }

                var utilizator = new Utilizator
                {
                    Username = txtUsername.Text,
                    Parola = txtParola.Text,
                    Rol = cmbRol.SelectedItem.ToString()
                };

                _utilizatorController.AdaugaUtilizator(utilizator);
                MessageBox.Show("Utilizator adăugat cu succes!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la adăugare utilizator: {ex.Message}");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
