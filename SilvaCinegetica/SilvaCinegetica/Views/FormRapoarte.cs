using SilvaCinegetica.Controller;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using SilvaCinegetica.Views;
using System;
using System.Text;
using System.Windows.Forms;

namespace SilvaCinegetica
{
    public partial class FormRapoarte : Form
    {
        private readonly RaportController _raportController;
        private readonly AngajatController _angajatController;
        private readonly DepartamentController _departamentController;
        private readonly PromovareController _promovareController;
        private readonly Utilizator _currentUser;

        public FormRapoarte(DatabaseContext dbContext, Utilizator currentUser = null)
        {

            InitializeComponent();
            _departamentController = new DepartamentController(dbContext);
            _angajatController = new AngajatController(dbContext, _departamentController);
            _raportController = new RaportController(dbContext);
            _promovareController = new PromovareController(dbContext, _angajatController);
            _currentUser = currentUser;
            InitializeUI();
            LoadAllReports();
        }

        private void InitializeUI()
        {
            dataGridViewRapoarte.AutoGenerateColumns = false;
            dataGridViewRapoarte.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dataGridViewRapoarte.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "RaportID",
                HeaderText = "ID Raport",
                Visible = false
            });

            dataGridViewRapoarte.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Titlu",
                HeaderText = "Titlu Raport",
                Width = 150
            });

            dataGridViewRapoarte.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "Descriere",
                HeaderText = "Descriere",
                Width = 250
            });

            dataGridViewRapoarte.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "NumeAngajat",
                HeaderText = "Angajat",
                Width = 150
            });

            dataGridViewRapoarte.Columns.Add(new DataGridViewTextBoxColumn()
            {
                DataPropertyName = "DataRaport",
                HeaderText = "Data Generării",
                Width = 120
            });
        }

        private void LoadAllReports()
        {
            dataGridViewRapoarte.DataSource = _raportController.GetAll();
        }

        private void BtnAngajatiNoi_Click(object sender, EventArgs e)
        {
            try
            {
                var angajatiNoi = _angajatController.GetAll()
                    .Where(a => (DateTime.Now - a.DataAngajarii).TotalDays <= 30)
                    .ToList();

                var raport = new RaportAngajat
                {
                    Titlu = "Raport Angajați Noi",
                    Descriere = $"Total angajați noi: {angajatiNoi.Count}",
                    DataRaport = DateTime.Now,
                    AngajatID = _angajatController.GetAll().FirstOrDefault()?.AngajatID ?? 0
                };

                _raportController.AdaugaRaport(raport);
                LoadAllReports();
                MessageBox.Show("Raport generat cu succes!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}");
            }
        }

        /*private void BtnAngajatiPromovati_Click(object sender, EventArgs e)
        {
            try
            {
                var raport = new RaportAngajat
                {
                    Titlu = "Raport Promovări",
                    Descriere = "Lista promovărilor recente",
                    DataRaport = DateTime.Now,
                    AngajatID = _angajatController.GetAll().FirstOrDefault()?.AngajatID ?? 0
                };

                _raportController.AdaugaRaport(raport);
                LoadAllReports();
                MessageBox.Show("Raport generat cu succes!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}");
            }
        }*/
        private void BtnAngajatiPromovati_Click(object sender, EventArgs e)
        {
            try
            {
                var promovari = _promovareController.GetAll();

                if (!promovari.Any())
                {
                    MessageBox.Show("Nu există promovări înregistrate!");
                    return;
                }

                // Obținem un AngajatID valid (primul din listă sau altul relevant)
                var angajatReferinta = _angajatController.GetAll().FirstOrDefault();
                if (angajatReferinta == null)
                {
                    MessageBox.Show("Nu există angajați în baza de date!");
                    return;
                }

                // Construim raportul
                var raportContent = new StringBuilder();
                raportContent.AppendLine("=== RAPORT PROMOVĂRI ===");
                raportContent.AppendLine($"Generat la: {DateTime.Now:dd.MM.yyyy HH:mm}");
                raportContent.AppendLine("----------------------------------");

                foreach (var p in promovari.OrderBy(p => p.NumeAngajat).ThenBy(p => p.DataPromovarii))
                {
                    raportContent.AppendLine($"{p.NumeAngajat} - {p.DataPromovarii:dd.MM.yyyy}: {p.FunctieNoua}");
                }

                raportContent.AppendLine("\n----------------------------------");
                raportContent.AppendLine($"Total promovări: {promovari.Count}");

                // Creăm raportul cu ID valid
                var raport = new RaportAngajat
                {
                    Titlu = "Istoric Promovări",
                    Descriere = raportContent.ToString(),
                    DataRaport = DateTime.Now,
                    AngajatID = angajatReferinta.AngajatID // Folosim ID-ul unui angajat existent
                };

                _raportController.AdaugaRaport(raport);
                LoadAllReports();
                MessageBox.Show("Raport generat cu succes!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare la generarea raportului: {ex.Message}");
            }
        }

        private void BtnAngajatiDepartament_Click(object sender, EventArgs e)
        {
            try
            {
                var departamente = _departamentController.GetAll();
                string descriere = "Angajați pe departamente:\n";

                foreach (var dep in departamente)
                {
                    var count = _angajatController.GetAngajatiByDepartament(dep.DepartamentID).Count;
                    descriere += $"{dep.Denumire}: {count} angajați\n";
                }

                var raport = new RaportAngajat
                {
                    Titlu = "Raport Departamente",
                    Descriere = descriere,
                    DataRaport = DateTime.Now,
                    AngajatID = _angajatController.GetAll().FirstOrDefault()?.AngajatID ?? 0
                };

                _raportController.AdaugaRaport(raport);
                LoadAllReports();
                MessageBox.Show("Raport generat cu succes!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Eroare: {ex.Message}");
            }
        }

        private void btnInchide_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
