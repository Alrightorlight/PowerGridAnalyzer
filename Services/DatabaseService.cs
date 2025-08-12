using System;
using System.Collections.Generic;
using PowerGridAnalyzer.Data;
using PowerGridAnalyzer.Models;
using PowerGridAnalyzer.Services;

namespace PowerGridAnalyzer.Services
{
    public class DatabaseService : IDataService
    {
        private readonly DatabaseHelper _databaseHelper;

        public DatabaseService()
        {
            _databaseHelper = new DatabaseHelper();
        }

        public void SaveData(PowerDataModel data)
        {
            _databaseHelper.InsertData(data);
        }

        public List<PowerDataModel> GetAllData()
        {
            return _databaseHelper.GetAllData();
        }

        public List<PowerDataModel> QueryData(DateTime? startDate = null, DateTime? endDate = null,
                                            string stationName = null, string status = null)
        {
            return _databaseHelper.QueryData(startDate, endDate, stationName, status);
        }

        public List<string> GetStationNames()
        {
            return _databaseHelper.GetStationNames();
        }
    }
}