using Microsoft.Data.Sqlite;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Collections.Generic;

namespace SilvaCinegetica.Controller
{
    public class DepartamentController : IDisposable
    {
        private readonly DatabaseContext _dbContext;

        public DepartamentController(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Departament> GetAll()
        {
            var lista = new List<Departament>();
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "SELECT * FROM Departament";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Departament
                {
                    DepartamentID = reader.GetInt32(0),
                    Denumire = reader.GetString(1),
                    Descriere = reader.GetString(2),
                    DataInfiintare = DateTime.Parse(reader.GetString(3))
                });
            }
            return lista;
        }

        public Departament GetById(int id)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "SELECT * FROM Departament WHERE DepartamentID = @id";
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Departament
                {
                    DepartamentID = reader.GetInt32(0),
                    Denumire = reader.GetString(1),
                    Descriere = reader.GetString(2),
                    DataInfiintare = DateTime.Parse(reader.GetString(3))
                };
            }
            return null;
        }

        public void AdaugaDepartament(Departament departament)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Departament 
                (Denumire, Descriere, DataInfiintare)
                VALUES (@denumire, @descriere, @data)";

            cmd.Parameters.AddWithValue("@denumire", departament.Denumire);
            cmd.Parameters.AddWithValue("@descriere", departament.Descriere);
            cmd.Parameters.AddWithValue("@data", departament.DataInfiintare.ToString("yyyy-MM-dd"));

            cmd.ExecuteNonQuery();
        }

        public void ActualizeazaDepartament(int id, Departament departament)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                UPDATE Departament 
                SET Denumire = @denumire, Descriere = @descriere, DataInfiintare = @data
                WHERE DepartamentID = @id";

            cmd.Parameters.AddWithValue("@denumire", departament.Denumire);
            cmd.Parameters.AddWithValue("@descriere", departament.Descriere);
            cmd.Parameters.AddWithValue("@data", departament.DataInfiintare.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        public void StergeDepartament(int id)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "DELETE FROM Departament WHERE DepartamentID = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
