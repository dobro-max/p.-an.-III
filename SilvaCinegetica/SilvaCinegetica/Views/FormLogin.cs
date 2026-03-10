using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using SilvaCinegetica.Views;
using System;
using System.Windows.Forms;

namespace SilvaCinegetica
{
    public partial class FormLogin : Form
    {
        private readonly DatabaseContext _dbContext;

        public FormLogin()
        {
            InitializeComponent();
            _dbContext = new DatabaseContext();
            btnToggleView.Text = "👁️";
            txtParola.UseSystemPasswordChar = !passwordNotVisible;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                using var userController = new UtilizatorController(_dbContext);
                if (userController.VerificaAutentificare(txtUsername.Text, txtParola.Text))
                {
                    var user = userController.GetByUsername(txtUsername.Text);
                    var mainForm = new FormMainMenu(_dbContext, user);
                    this.Hide();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Numele de utilizator sau parola este incorectă.", "Autentificare eșuată", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la autentificare: {ex.Message}");
            }
        }

        private bool passwordNotVisible = false;
        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            passwordNotVisible = !passwordNotVisible;

            txtParola.UseSystemPasswordChar = !passwordNotVisible;
            btnToggleView.Text = passwordNotVisible ? "🔒" : "👁️";

            // Forțează refocus pe TextBox pentru a vedea imediat schimbarea
            txtParola.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void FormLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dbContext.Dispose();
        }
    }
}
