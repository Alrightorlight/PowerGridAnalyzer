using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using ExcelDataReader;
using PowerGridAnalyzer.Models;

namespace PowerGridAnalyzer.Data
{
    public class ExcelImporter
    {
        public List<PowerDataModel> ImportFromExcel(string filePath)
        {
            var dataList = new List<PowerDataModel>();

            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = ExcelReaderFactory.CreateReader(stream))
                {
                    var dataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = _ => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    });

                    var dataTable = dataSet.Tables[0];

                    foreach (DataRow row in dataTable.Rows)
                    {
                        try
                        {
                            var data = new PowerDataModel
                            {
                                Timestamp = DateTime.Parse(row["时间"].ToString()),
                                Voltage = Convert.ToDouble(row["电压(kV)"]),
                                Current = Convert.ToDouble(row["电流(A)"]),
                                Power = Convert.ToDouble(row["功率(MW)"]),
                                Frequency = Convert.ToDouble(row["频率(Hz)"]),
                                LoadFactor = Convert.ToDouble(row["负荷率(%)"]),
                                StationName = row["变电站"].ToString(),
                                DeviceType = row["设备类型"].ToString(),
                                Status = row["状态"].ToString(),
                                Notes = row["备注"]?.ToString() ?? ""
                            };

                            dataList.Add(data);
                        }
                        catch (Exception ex)
                        {
                            // 跳过解析错误的行
                            Console.WriteLine($"跳过一行数据: {ex.Message}");
                        }
                    }
                }
            }

            return dataList;
        }
    }
}