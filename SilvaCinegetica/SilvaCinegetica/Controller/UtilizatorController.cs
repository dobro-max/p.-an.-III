using Microsoft.Data.Sqlite;
using SilvaCinegetica.Helpers;
using SilvaCinegetica.Model;
using System;
using System.Collections.Generic;

namespace SilvaCinegetica.Controller
{
    public class UtilizatorController : IDisposable
    {
        public readonly DatabaseContext _dbContext;

        public UtilizatorController(DatabaseContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Utilizator> GetAll()
        {
            var lista = new List<Utilizator>();
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "SELECT * FROM Utilizator";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Utilizator
                {
                    UtilizatorID = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Parola = reader.GetString(2),
                    Rol = reader.GetString(3),
                    DataInregistrare = DateTime.Parse(reader.GetString(4))
                });
            }
            return lista;
        }

        public Utilizator GetById(int id)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "SELECT * FROM Utilizator WHERE UtilizatorID = @id";
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Utilizator
                {
                    UtilizatorID = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Parola = reader.GetString(2),
                    Rol = reader.GetString(3),
                    DataInregistrare = DateTime.Parse(reader.GetString(4))
                };
            }
            return null;
        }

        public Utilizator GetByUsername(string username)
        {
            using var conn = _dbContext.GetConnection();
            conn.Open(); // <- ACEASTA LINIE E ESENȚIALĂ

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT * FROM Utilizator WHERE Username = @username";
            cmd.Parameters.AddWithValue("@username", username);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Utilizator
                {
                    UtilizatorID = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    Parola = reader.GetString(2),
                    Rol = reader.GetString(3)
                };
            }

            return null;
        }


        public void AdaugaUtilizator(Utilizator utilizator)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Utilizator 
                (Username, ParolaCriptata, Rol, DataInregistrare)
                VALUES (@username, @parola, @rol, @data)";

            cmd.Parameters.AddWithValue("@username", utilizator.Username);
            cmd.Parameters.AddWithValue("@parola", SecurityHelper.CripteazaParola(utilizator.Parola));
            cmd.Parameters.AddWithValue("@rol", utilizator.Rol);
            cmd.Parameters.AddWithValue("@data", DateTime.Now.ToString("yyyy-MM-dd"));

            cmd.ExecuteNonQuery();
        }

        public void ActualizeazaUtilizator(int id, Utilizator utilizator)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = @"
                UPDATE Utilizator 
                SET Username = @username, ParolaCriptata = @parola, Rol = @rol
                WHERE UtilizatorID = @id";

            cmd.Parameters.AddWithValue("@username", utilizator.Username);
            cmd.Parameters.AddWithValue("@parola", SecurityHelper.CripteazaParola(utilizator.Parola));
            cmd.Parameters.AddWithValue("@rol", utilizator.Rol);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        public void StergeUtilizator(int id)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "DELETE FROM Utilizator WHERE UtilizatorID = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public bool VerificaAutentificare(string username, string parola)
        {
            using var cmd = _dbContext.GetConnection().CreateCommand();
            cmd.CommandText = "SELECT ParolaCriptata FROM Utilizator WHERE Username = @username";
            cmd.Parameters.AddWithValue("@username", username);

            var parolaHash = cmd.ExecuteScalar()?.ToString();
            return parolaHash == SecurityHelper.CripteazaParola(parola);
        }

        public void Dispose()
        {
            _dbContext?.Dispose();
        }
    }
}
