using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using SilvaCinegetica.Views;
using System;
using System.Windows.Forms;

namespace SilvaCinegetica
{
    public partial class FormGestionareUtilizatori : Form
    {
        private readonly UtilizatorController _utilizatorController;

        public FormGestionareUtilizatori(DatabaseContext dbContext)
        {
            InitializeComponent();
            _utilizatorController = new UtilizatorController(dbContext);
            LoadUtilizatori();
        }

        private void LoadUtilizatori()
        {
            try
            {
                dataGridViewUtilizatori.DataSource = _utilizatorController.GetAll();
                dataGridViewUtilizatori.Columns["Parola"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea utilizatorilor: {ex.Message}");
            }
        }

        private void btnAdaugaUtilizator_Click(object sender, EventArgs e)
        {
            var form = new FormAdaugaUtilizator(_utilizatorController._dbContext);
            if (form.ShowDialog() == DialogResult.OK)
            {
                LoadUtilizatori();
            }
        }

        private void btnStergeUtilizator_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewUtilizatori.SelectedRows.Count > 0)
                {
                    var selectedUtilizator = (Utilizator)dataGridViewUtilizatori.SelectedRows[0].DataBoundItem;
                    _utilizatorController.StergeUtilizator(selectedUtilizator.UtilizatorID);
                    LoadUtilizatori();
                    MessageBox.Show("Utilizator șters cu succes!");
                }
                else
                {
                    MessageBox.Show("Selectați un utilizator pentru ștergere!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la ștergere utilizator: {ex.Message}");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
