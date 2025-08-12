using System;
using System.Collections.Generic;
using PowerGridAnalyzer.Models;

namespace PowerGridAnalyzer.Services
{
    public interface IDataService
    {
        void SaveData(PowerDataModel data);
        List<PowerDataModel> GetAllData();
        List<PowerDataModel> QueryData(DateTime? startDate = null, DateTime? endDate = null,
                                     string stationName = null, string status = null);
        List<string> GetStationNames();
    }
}