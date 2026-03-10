using Microsoft.Data.Sqlite;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SilvaCinegetica.Controller
{
    public class AngajatController : IDisposable
    {
        private readonly DatabaseContext _dbContext;
        private readonly DepartamentController _departamentController;

        public AngajatController(DatabaseContext dbContext, DepartamentController departamentController)
        {
            _dbContext = dbContext;
            _departamentController = departamentController;
        }

        public List<Angajat> GetAll()
        {
            var lista = new List<Angajat>();
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                SELECT a.*, d.Denumire AS NumeDepartament 
                FROM Angajat a
                LEFT JOIN Departament d ON a.DepartamentID = d.DepartamentID";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Angajat
                {
                    AngajatID = reader.GetInt32(0),
                    Nume = reader.GetString(1),
                    Prenume = reader.GetString(2),
                    Functie = reader.GetString(3),
                    DepartamentID = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                    PregatireProfesionala = reader.GetString(5),
                    Salariu = reader.GetDecimal(6),
                    Telefon = reader.GetString(7),
                    EMAIL = reader.GetString(8),
                    DataAngajarii = DateTime.Parse(reader.GetString(9)),
                    NumeDepartament = reader["NumeDepartament"].ToString()
                });
            }
            return lista;
        }

        public Angajat GetById(int id)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                SELECT a.*, d.Denumire AS NumeDepartament 
                FROM Angajat a
                LEFT JOIN Departament d ON a.DepartamentID = d.DepartamentID
                WHERE a.AngajatID = @id";
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Angajat
                {
                    AngajatID = reader.GetInt32(0),
                    Nume = reader.GetString(1),
                    Prenume = reader.GetString(2),
                    Functie = reader.GetString(3),
                    DepartamentID = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                    PregatireProfesionala = reader.GetString(5),
                    Salariu = reader.GetDecimal(6),
                    Telefon = reader.GetString(7),
                    EMAIL = reader.GetString(8),
                    DataAngajarii = DateTime.Parse(reader.GetString(9)),
                    NumeDepartament = reader["NumeDepartament"].ToString()
                };
            }
            return null;
        }

        public void AdaugaAngajat(Angajat angajat)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Angajat 
                (Nume, Prenume, Functie, DepartamentID, PregatireProfesionala, Salariu, Telefon, Email, DataAngajarii)
                VALUES (@nume, @prenume, @functie, @depId, @pregatire, @salariu, @telefon, @email, @data)";

            cmd.Parameters.AddWithValue("@nume", angajat.Nume);
            cmd.Parameters.AddWithValue("@prenume", angajat.Prenume);
            cmd.Parameters.AddWithValue("@functie", angajat.Functie);
            cmd.Parameters.AddWithValue("@depId", angajat.DepartamentID);
            cmd.Parameters.AddWithValue("@pregatire", angajat.PregatireProfesionala);
            cmd.Parameters.AddWithValue("@salariu", angajat.Salariu);
            cmd.Parameters.AddWithValue("@telefon", angajat.Telefon);
            cmd.Parameters.AddWithValue("@email", angajat.EMAIL);
            cmd.Parameters.AddWithValue("@data", angajat.DataAngajarii.ToString("yyyy-MM-dd"));

            cmd.ExecuteNonQuery();
        }

        public void ActualizeazaAngajat(int id, Angajat angajat)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                UPDATE Angajat 
                SET Nume = @nume, Prenume = @prenume, Functie = @functie, 
                    DepartamentID = @depId, PregatireProfesionala = @pregatire, 
                    Salariu = @salariu, Telefon = @telefon, Email = @email, 
                    DataAngajarii = @data 
                WHERE AngajatID = @id";

            cmd.Parameters.AddWithValue("@nume", angajat.Nume);
            cmd.Parameters.AddWithValue("@prenume", angajat.Prenume);
            cmd.Parameters.AddWithValue("@functie", angajat.Functie);
            cmd.Parameters.AddWithValue("@depId", angajat.DepartamentID);
            cmd.Parameters.AddWithValue("@pregatire", angajat.PregatireProfesionala);
            cmd.Parameters.AddWithValue("@salariu", angajat.Salariu);
            cmd.Parameters.AddWithValue("@telefon", angajat.Telefon);
            cmd.Parameters.AddWithValue("@email", angajat.EMAIL);
            cmd.Parameters.AddWithValue("@data", angajat.DataAngajarii.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        public void StergeAngajat(int id)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "DELETE FROM Angajat WHERE AngajatID = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Angajat> GetAngajatiSortatiDupaNume()
        {
            return GetAll().OrderBy(a => a.Nume).ToList();
        }

        public List<Angajat> GetAngajatiByDepartament(int departamentId)
        {
            var lista = new List<Angajat>();
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                SELECT a.*, d.Denumire AS NumeDepartament 
                FROM Angajat a
                LEFT JOIN Departament d ON a.DepartamentID = d.DepartamentID
                WHERE a.DepartamentID = @depId";
            cmd.Parameters.AddWithValue("@depId", departamentId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Angajat
                {
                    AngajatID = reader.GetInt32(0),
                    Nume = reader.GetString(1),
                    Prenume = reader.GetString(2),
                    Functie = reader.GetString(3),
                    DepartamentID = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                    PregatireProfesionala = reader.GetString(5),
                    Salariu = reader.GetDecimal(6),
                    Telefon = reader.GetString(7),
                    EMAIL = reader.GetString(8),
                    DataAngajarii = DateTime.Parse(reader.GetString(9)),
                    NumeDepartament = reader["NumeDepartament"].ToString()
                });
            }
            return lista;
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
