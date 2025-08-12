using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using PowerGridAnalyzer.Models;

namespace PowerGridAnalyzer.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;
        private const string DB_NAME = "power_data.db";

        public DatabaseHelper()
        {
            _connectionString = $"Data Source={DB_NAME};Version=3;";
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            if (!File.Exists(DB_NAME))
            {
                SQLiteConnection.CreateFile(DB_NAME);
                CreateTables();
            }
        }

        private void CreateTables()
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string createTableQuery = @"
                    CREATE TABLE IF NOT EXISTS PowerData (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Timestamp DATETIME NOT NULL,
                        Voltage REAL NOT NULL,
                        Current REAL NOT NULL,
                        Power REAL NOT NULL,
                        Frequency REAL NOT NULL,
                        LoadFactor REAL NOT NULL,
                        StationName TEXT NOT NULL,
                        DeviceType TEXT NOT NULL,
                        Status TEXT NOT NULL,
                        Notes TEXT
                    )";

                using (var command = new SQLiteCommand(createTableQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        public void InsertData(PowerDataModel data)
        {
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string insertQuery = @"
                    INSERT INTO PowerData (Timestamp, Voltage, Current, Power, Frequency, LoadFactor, StationName, DeviceType, Status, Notes)
                    VALUES (@Timestamp, @Voltage, @Current, @Power, @Frequency, @LoadFactor, @StationName, @DeviceType, @Status, @Notes)";

                using (var command = new SQLiteCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@Timestamp", data.Timestamp);
                    command.Parameters.AddWithValue("@Voltage", data.Voltage);
                    command.Parameters.AddWithValue("@Current", data.Current);
                    command.Parameters.AddWithValue("@Power", data.Power);
                    command.Parameters.AddWithValue("@Frequency", data.Frequency);
                    command.Parameters.AddWithValue("@LoadFactor", data.LoadFactor);
                    command.Parameters.AddWithValue("@StationName", data.StationName);
                    command.Parameters.AddWithValue("@DeviceType", data.DeviceType);
                    command.Parameters.AddWithValue("@Status", data.Status);
                    command.Parameters.AddWithValue("@Notes", data.Notes ?? "");

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<PowerDataModel> GetAllData()
        {
            var dataList = new List<PowerDataModel>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string selectQuery = "SELECT * FROM PowerData ORDER BY Timestamp DESC";

                using (var command = new SQLiteCommand(selectQuery, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dataList.Add(new PowerDataModel
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Timestamp = Convert.ToDateTime(reader["Timestamp"]),
                            Voltage = Convert.ToDouble(reader["Voltage"]),
                            Current = Convert.ToDouble(reader["Current"]),
                            Power = Convert.ToDouble(reader["Power"]),
                            Frequency = Convert.ToDouble(reader["Frequency"]),
                            LoadFactor = Convert.ToDouble(reader["LoadFactor"]),
                            StationName = reader["StationName"].ToString(),
                            DeviceType = reader["DeviceType"].ToString(),
                            Status = reader["Status"].ToString(),
                            Notes = reader["Notes"].ToString()
                        });
                    }
                }
            }
            return dataList;
        }

        public List<PowerDataModel> QueryData(DateTime? startDate = null, DateTime? endDate = null,
                                            string stationName = null, string status = null)
        {
            var dataList = new List<PowerDataModel>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                var query = "SELECT * FROM PowerData WHERE 1=1";
                var conditions = new List<string>();

                if (startDate.HasValue)
                    conditions.Add("AND Timestamp >= @StartDate");
                if (endDate.HasValue)
                    conditions.Add("AND Timestamp <= @EndDate");
                if (!string.IsNullOrEmpty(stationName))
                    conditions.Add("AND StationName = @StationName");
                if (!string.IsNullOrEmpty(status))
                    conditions.Add("AND Status = @Status");

                query += " " + string.Join(" ", conditions) + " ORDER BY Timestamp DESC";

                using (var command = new SQLiteCommand(query, connection))
                {
                    if (startDate.HasValue)
                        command.Parameters.AddWithValue("@StartDate", startDate.Value);
                    if (endDate.HasValue)
                        command.Parameters.AddWithValue("@EndDate", endDate.Value);
                    if (!string.IsNullOrEmpty(stationName))
                        command.Parameters.AddWithValue("@StationName", stationName);
                    if (!string.IsNullOrEmpty(status))
                        command.Parameters.AddWithValue("@Status", status);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dataList.Add(new PowerDataModel
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Timestamp = Convert.ToDateTime(reader["Timestamp"]),
                                Voltage = Convert.ToDouble(reader["Voltage"]),
                                Current = Convert.ToDouble(reader["Current"]),
                                Power = Convert.ToDouble(reader["Power"]),
                                Frequency = Convert.ToDouble(reader["Frequency"]),
                                LoadFactor = Convert.ToDouble(reader["LoadFactor"]),
                                StationName = reader["StationName"].ToString(),
                                DeviceType = reader["DeviceType"].ToString(),
                                Status = reader["Status"].ToString(),
                                Notes = reader["Notes"].ToString()
                            });
                        }
                    }
                }
            }
            return dataList;
        }

        public List<string> GetStationNames()
        {
            var stations = new List<string>();
            using (var connection = new SQLiteConnection(_connectionString))
            {
                connection.Open();
                string query = "SELECT DISTINCT StationName FROM PowerData";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stations.Add(reader["StationName"].ToString());
                    }
                }
            }
            return stations;
        }
    }
}