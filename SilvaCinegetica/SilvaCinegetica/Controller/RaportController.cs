using Microsoft.Data.Sqlite;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Collections.Generic;

namespace SilvaCinegetica.Controller
{
    public class RaportController : IDisposable
    {
        private readonly DatabaseContext _dbContext;

        public RaportController(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<RaportAngajat> GetAll()
        {
            var lista = new List<RaportAngajat>();
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                SELECT r.*, a.Nume, a.Prenume 
                FROM RaportAngajat r
                JOIN Angajat a ON r.AngajatID = a.AngajatID
                ORDER BY r.DataRaport DESC";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new RaportAngajat
                {
                    RaportID = reader.GetInt32(0),
                    Titlu = reader.GetString(1),
                    Descriere = reader.GetString(2),
                    DataRaport = DateTime.Parse(reader.GetString(3)),
                    AngajatID = reader.GetInt32(4),
                    NumeAngajat = $"{reader.GetString(5)} {reader.GetString(6)}"
                });

            }
            return lista;
        }

        public void AdaugaRaport(RaportAngajat raport)
        {
            // Verificăm existența angajatului
            using var checkCmd = _dbContext.GetConnection().CreateCommand();
            checkCmd.CommandText = "SELECT COUNT(1) FROM Angajat WHERE AngajatID = @angajatId";
            checkCmd.Parameters.AddWithValue("@angajatId", raport.AngajatID);
            var exists = (long)checkCmd.ExecuteScalar() > 0;

            if (!exists)
            {
                throw new Exception($"Angajat cu ID {raport.AngajatID} nu există");
            }

            // Inserare raport
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
        INSERT INTO RaportAngajat 
        (AngajatID, Titlu, Descriere, DataRaport)
        VALUES (@angajatId, @titlu, @descriere, @data)";

            cmd.Parameters.AddWithValue("@angajatId", raport.AngajatID);
            cmd.Parameters.AddWithValue("@titlu", raport.Titlu);
            cmd.Parameters.AddWithValue("@descriere", raport.Descriere);
            cmd.Parameters.AddWithValue("@data", raport.DataRaport.ToString("yyyy-MM-dd"));

            cmd.ExecuteNonQuery();
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
