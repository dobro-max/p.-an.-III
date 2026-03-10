using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SilvaCinegetica.Views
{
    public partial class FormPromovare : Form
    {
        private readonly PromovareController _promovareController;
        private readonly AngajatController _angajatController;
        private readonly Utilizator _currentUser;
        public FormPromovare(DatabaseContext dbContext, Utilizator currentUser)
        {
            InitializeComponent();
            _angajatController = new AngajatController(dbContext, new DepartamentController(dbContext));
            _promovareController = new PromovareController(dbContext, _angajatController);
            LoadAngajati();
            _currentUser = currentUser;
        }
        private void LoadAngajati()
        {
            try
            {
                var angajati = _angajatController.GetAll();
                if (angajati == null || angajati.Count == 0)
                {
                    MessageBox.Show("Nu există angajați în baza de date!");
                    return;
                }

                cmbAngajati.DataSource = angajati;
                cmbAngajati.DisplayMember = "FullName";
                cmbAngajati.ValueMember = "AngajatID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la încărcarea angajaților: {ex.Message}");
                this.Close();
            }
        }
        private void btnPromoveaza_Click(object sender, EventArgs e)
        {
            if (cmbAngajati.SelectedItem == null)
            {
                MessageBox.Show("Selectați un angajat!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFunctiaNoua.Text))
            {
                MessageBox.Show("Introduceți noua funcție!");
                return;
            }

            try
            {
                var angajat = (Angajat)cmbAngajati.SelectedItem;
                var promovare = new IstoricPromovare
                {
                    AngajatID = angajat.AngajatID,
                    FunctieNoua = txtFunctiaNoua.Text,
                    DataPromovarii = dtpDataPromovarii.Value
                };

                _promovareController.AdaugaPromovare(promovare);
                MessageBox.Show($"{angajat.Nume} {angajat.Prenume} a fost promovat(a) la {txtFunctiaNoua.Text}!");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}");
            }
        }



        private void btnAnuleaza_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
