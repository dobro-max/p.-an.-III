using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SilvaCinegetica
{
    public partial class FormSalarii : Form
    {
        private readonly AngajatController _angajatController;
        private BindingSource _bindingSource = new BindingSource();
        private Angajat _currentEmployee;
        private decimal _bonus = 0;
        private decimal _beneficii = 0;
        private decimal _taxeImpozite = 0.12m;

        public FormSalarii(DatabaseContext dbContext)
        {
            InitializeComponent();
            var departamentController = new DepartamentController(dbContext);
            _angajatController = new AngajatController(dbContext, departamentController);
            InitializeData();
            SetupEvents();
        }

        private void InitializeData()
        {
            _bindingSource.DataSource = _angajatController.GetAll();
            dataGridViewAngajati.DataSource = _bindingSource;
            ResetSalaryFields();
            lblDetalii.Text = "Selectați un angajat";
        }

        private void SetupEvents()
        {
            txtCautaAngajat.TextChanged += (s, e) => FilterEmployees();
            dataGridViewAngajati.SelectionChanged += (s, e) => LoadEmployeeData();
            txtBonus.TextChanged += (s, e) => UpdateBonus();
            txtBeneficii.TextChanged += (s, e) => UpdateBeneficii();
            txtTaxe.TextChanged += (s, e) => UpdateTaxe();
            btnSalveaza.Click += (s, e) => SaveAndClose();
            btnReset.Click += (s, e) => ResetSalaryFields();
            txtBonus.KeyPress += NumericTextBox_KeyPress;
            txtBeneficii.KeyPress += NumericTextBox_KeyPress;
            txtTaxe.KeyPress += TaxeTextBox_KeyPress;
            txtSalariu.KeyPress += txtSalariu_KeyPress;
            txtSalariu.TextChanged += (s, e) => UpdateSalariuDeBaza();
        }

        private void UpdateBonus()
        {
            if (decimal.TryParse(txtBonus.Text, out _bonus))
                RecalculateNetSalary();
        }

        private void UpdateBeneficii()
        {
            if (decimal.TryParse(txtBeneficii.Text, out _beneficii))
                RecalculateNetSalary();
        }

        private void UpdateTaxe()
        {
            string text = txtTaxe.Text.TrimEnd('%');
            if (decimal.TryParse(text, out decimal taxe))
            {
                _taxeImpozite = taxe / 100;
                RecalculateNetSalary();
            }
        }

        private void UpdateSalariuDeBaza()
        {
            if (_currentEmployee != null && decimal.TryParse(txtSalariu.Text, out decimal salariuNou))
            {
                _currentEmployee.Salariu = salariuNou;
                RecalculateNetSalary();
            }
        }

        private void FilterEmployees()
        {
            string searchTerm = txtCautaAngajat.Text.Trim().ToLower();
            _bindingSource.DataSource = _angajatController.GetAll()
                .Where(a => a.Nume.ToLower().Contains(searchTerm) ||
                           a.Prenume.ToLower().Contains(searchTerm))
                .ToList();
        }

        private void LoadEmployeeData()
        {
            if (dataGridViewAngajati.SelectedRows.Count > 0)
            {
                _currentEmployee = (Angajat)dataGridViewAngajati.SelectedRows[0].DataBoundItem;
                lblDetalii.Text = $"ID: {_currentEmployee.AngajatID} | Departament: {_currentEmployee.NumeDepartament ?? "N/A"}";
                txtSalariu.Text = _currentEmployee.Salariu.ToString("N2");
                txtBonus.Text = "0";
                txtBeneficii.Text = "0";
                txtTaxe.Text = "12%";

                RecalculateNetSalary();
            }
        }

        private void txtSalariu_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void RecalculateNetSalary()
        {
            if (_currentEmployee != null && decimal.TryParse(txtSalariu.Text, out decimal salariuBaza))
            {
                decimal bonus = decimal.TryParse(txtBonus.Text, out decimal b) ? b : 0;
                decimal beneficii = decimal.TryParse(txtBeneficii.Text, out decimal ben) ? ben : 0;
                decimal salariuBrutTotal = salariuBaza + bonus + beneficii;
                decimal taxe = salariuBrutTotal * _taxeImpozite;
                decimal salariuNet = salariuBrutTotal - taxe;
                lblSalariulNet.Text = $"Salariu net final: {salariuNet:N2} Lei (va fi stocat ca salariu de bază)";
            }
        }

        private void SaveAndClose()
        {
            if (_currentEmployee != null)
            {
                if (decimal.TryParse(txtBonus.Text, out decimal bonus) &&
                    decimal.TryParse(txtBeneficii.Text, out decimal beneficii))
                {
                    decimal salariuBrutTotal = _currentEmployee.Salariu + bonus + beneficii;
                    decimal taxe = salariuBrutTotal * _taxeImpozite;
                    decimal salariuNetFinal = salariuBrutTotal - taxe;
                    _currentEmployee.Salariu = salariuNetFinal;
                    _angajatController.ActualizeazaAngajat(_currentEmployee.AngajatID, _currentEmployee);

                    MessageBox.Show($"Salariul a fost actualizat!\n" +
                                    $"Salariu net final stocat: {salariuNetFinal:N2} Lei");

                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Introduceți valori valide pentru bonus și beneficii!");
                }
            }
        }

        private void ResetSalaryFields()
        {
            txtBonus.Text = "0";
            txtBeneficii.Text = "0";
            txtTaxe.Text = "12%";
            lblSalariulNet.Text = "Salariu net: 0.00 Lei";
            if (_currentEmployee != null) RecalculateNetSalary();
        }

        private void NumericTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
                e.Handled = true;
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
                e.Handled = true;
        }

        private void TaxeTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '%')
                e.Handled = true;
            if (e.KeyChar == '%' && (sender as TextBox).Text.IndexOf('%') > -1)
                e.Handled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
