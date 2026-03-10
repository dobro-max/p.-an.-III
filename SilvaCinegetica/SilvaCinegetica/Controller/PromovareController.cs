using Microsoft.Data.Sqlite;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Collections.Generic;

namespace SilvaCinegetica.Controller
{
    public class PromovareController : IDisposable
    {
        private readonly DatabaseContext _dbContext;
        private readonly AngajatController _angajatController;

        public PromovareController(DatabaseContext dbContext, AngajatController angajatController)
        {
            _dbContext = dbContext;
            _angajatController = angajatController;
        }

        public List<IstoricPromovare> GetAll()
        {
            var lista = new List<IstoricPromovare>();
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                SELECT p.*, a.Nume, a.Prenume 
                FROM IstoricPromovare p
                JOIN Angajat a ON p.AngajatID = a.AngajatID";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new IstoricPromovare
                {
                    PromovareID = reader.GetInt32(0),
                    AngajatID = reader.GetInt32(1),
                    FunctieNoua = reader.GetString(2),
                    DataPromovarii = DateTime.Parse(reader.GetString(3)),
                    NumeAngajat = $"{reader.GetString(4)} {reader.GetString(5)}"
                });
            }
            return lista;
        }

        public List<IstoricPromovare> GetPromovariByAngajat(int angajatId)
        {
            var lista = new List<IstoricPromovare>();
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "SELECT * FROM IstoricPromovare WHERE AngajatID = @angajatId";
            cmd.Parameters.AddWithValue("@angajatId", angajatId);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new IstoricPromovare
                {
                    PromovareID = reader.GetInt32(0),
                    AngajatID = reader.GetInt32(1),
                    FunctieNoua = reader.GetString(2),
                    DataPromovarii = DateTime.Parse(reader.GetString(3))
                });
            }
            return lista;
        }

        public void AdaugaPromovare(IstoricPromovare promovare)
        {
            var angajat = _angajatController.GetById(promovare.AngajatID);
            if (angajat != null)
            {
                angajat.Functie = promovare.FunctieNoua;
                _angajatController.ActualizeazaAngajat(angajat.AngajatID, angajat);
            }

            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                INSERT INTO IstoricPromovare 
                (AngajatID, FunctieNoua, DataPromovarii)
                VALUES (@angajatId, @functie, @data)";

            cmd.Parameters.AddWithValue("@angajatId", promovare.AngajatID);
            cmd.Parameters.AddWithValue("@functie", promovare.FunctieNoua);
            cmd.Parameters.AddWithValue("@data", promovare.DataPromovarii.ToString("yyyy-MM-dd"));

            cmd.ExecuteNonQuery();
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
