using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SilvaCinegetica.Model;
using System;
using System.Collections.Generic;

namespace SilvaCinegetica.Helpers
{
    public class DatabaseContext : IDisposable
    {
        private readonly SqliteConnection _connection;
        public DbSet<RaportAngajat> RapoarteAngajati { get; set; }


        public DatabaseContext(string dbName = "Silvo.db")
        {
            _connection = new SqliteConnection($"Data Source={dbName}");
            _connection.Open();;
            CreateTables();
        }

        private void CreateTables()
        {
            using var cmd = _connection.CreateCommand();

            cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS Utilizator (
            UtilizatorID INTEGER PRIMARY KEY AUTOINCREMENT,
            Username TEXT NOT NULL UNIQUE,
            ParolaCriptata TEXT NOT NULL,
            Rol TEXT NOT NULL,
            DataInregistrare datetime NOT NULL
        )";
            cmd.ExecuteNonQuery();

            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Departament (
    DepartamentID INTEGER PRIMARY KEY AUTOINCREMENT,
    Denumire TEXT NOT NULL UNIQUE,
    Descriere TEXT,
    DataInfiintare datetime NOT NULL,
    SefDepartament TEXT
)
";
            cmd.ExecuteNonQuery();

            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Angajat (
                AngajatID INTEGER PRIMARY KEY AUTOINCREMENT,
                Nume TEXT NOT NULL,
                Prenume TEXT NOT NULL,
                Functie TEXT NOT NULL,
                DepartamentID INTEGER,
                PregatireProfesionala TEXT,
                Salariu REAL NOT NULL,
                Telefon TEXT,
                Email TEXT,
                DataAngajarii datetime NOT NULL,
                FOREIGN KEY (DepartamentID) REFERENCES Departament(DepartamentID)
            )";
            cmd.ExecuteNonQuery();

            
            cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS RaportAngajat (
    RaportAngajatID INTEGER PRIMARY KEY AUTOINCREMENT,
    Titlu TEXT NOT NULL,
    Descriere TEXT,
    DataRaport datetime NOT NULL,
    AngajatID INTEGER NOT NULL,
    FOREIGN KEY (AngajatID) REFERENCES Angajat(AngajatID) ON DELETE CASCADE
)
";
            cmd.ExecuteNonQuery();

            
            cmd.CommandText = @"
        CREATE TABLE IF NOT EXISTS IstoricPromovare (
            IstoricPromovareID INTEGER PRIMARY KEY AUTOINCREMENT,
            AngajatID INTEGER NOT NULL,
            FunctieNoua TEXT NOT NULL,
            DataPromovarii datetime NOT NULL,
            FOREIGN KEY (AngajatID) REFERENCES Angajat(AngajatID) ON DELETE CASCADE
        )";
            cmd.ExecuteNonQuery();

            // Admin implicit
            cmd.CommandText = @"
        INSERT OR IGNORE INTO Utilizator 
        (Username, ParolaCriptata, Rol, DataInregistrare)
        VALUES ('admin', '8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918', 'Administrator', datetime('now'))
    ";
            cmd.ExecuteNonQuery();
            cmd.CommandText = @"
            INSERT OR IGNORE INTO Departament (Denumire, Descriere, DataInfiintare, SefDepartament)
            VALUES 
                ('Protecția Mediului', 'Protecția ecosistemelor forestiere', '2000-02-01', 'George Marinescu'),
                ('Vânătoare și Cinegetică', 'Gestionarea resurselor cinegetice', '2000-03-01', 'Elena Dumitrescu'),
                ('Păduri Cultivate', 'Întreținerea pădurilor cultivate', '2000-04-01', 'Andrei Stan')";
            cmd.ExecuteNonQuery();
        }


        public SqliteConnection GetConnection()
        {
            if (_connection.State != System.Data.ConnectionState.Open)
            {
                _connection.Open();
            }
            return _connection;
        }


        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }
}
