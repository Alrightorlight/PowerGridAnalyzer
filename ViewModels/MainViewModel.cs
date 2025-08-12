using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using PowerGridAnalyzer.Models;
using PowerGridAnalyzer.Services;
using PowerGridAnalyzer.Data;
using OxyPlot;

namespace PowerGridAnalyzer.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IDataService _dataService;
        private readonly ChartService _chartService;
        private ObservableCollection<PowerDataModel> _powerData;
        private ObservableCollection<string> _stationNames;
        private string _selectedStation;
        private DateTime _startDate;
        private DateTime _endDate;
        private PlotModel _loadChartModel;
        private PlotModel _voltageChartModel;
        private PlotModel _barChartModel;
        private PlotModel _pieChartModel;

        public MainViewModel()
        {
            _dataService = new DatabaseService();
            _chartService = new ChartService();

            PowerData = new ObservableCollection<PowerDataModel>();
            StationNames = new ObservableCollection<string>();

            // 初始化命令
            QueryCommand = new RelayCommand(QueryData);
            RefreshCommand = new RelayCommand(RefreshData);
            ImportCommand = new RelayCommand(ImportExcel);

            // 初始化日期
            EndDate = DateTime.Now;
            StartDate = DateTime.Now.AddDays(-7);

            LoadInitialData();
        }

        public ObservableCollection<PowerDataModel> PowerData
        {
            get => _powerData;
            set { _powerData = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> StationNames
        {
            get => _stationNames;
            set { _stationNames = value; OnPropertyChanged(); }
        }

        public string SelectedStation
        {
            get => _selectedStation;
            set { _selectedStation = value; OnPropertyChanged(); }
        }

        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }

        public PlotModel LoadChartModel
        {
            get => _loadChartModel;
            set { _loadChartModel = value; OnPropertyChanged(); }
        }

        public PlotModel VoltageChartModel
        {
            get => _voltageChartModel;
            set { _voltageChartModel = value; OnPropertyChanged(); }
        }

        public PlotModel BarChartModel
        {
            get => _barChartModel;
            set { _barChartModel = value; OnPropertyChanged(); }
        }

        public PlotModel PieChartModel
        {
            get => _pieChartModel;
            set { _pieChartModel = value; OnPropertyChanged(); }
        }

        public ICommand QueryCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand ImportCommand { get; }

        private void LoadInitialData()
        {
            var data = _dataService.GetAllData().Take(100).ToList();
            PowerData.Clear();
            foreach (var item in data)
            {
                PowerData.Add(item);
            }

            // 加载站点名称
            var stations = _dataService.GetStationNames();
            StationNames.Clear();
            StationNames.Add("全部");
            foreach (var station in stations)
            {
                StationNames.Add(station);
            }
            SelectedStation = StationNames.FirstOrDefault();

            UpdateCharts();
        }

        private void QueryData()
        {
            var stationName = SelectedStation == "全部" ? null : SelectedStation;
            var startDate = StartDate.Date;
            var endDate = EndDate.Date.AddDays(1).AddSeconds(-1);

            var data = _dataService.QueryData(startDate, endDate, stationName);
            PowerData.Clear();
            foreach (var item in data)
            {
                PowerData.Add(item);
            }

            UpdateCharts();
        }

        private void RefreshData()
        {
            LoadInitialData();
        }

        private void ImportExcel()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Excel文件|*.xlsx;*.xls",
                Title = "选择Excel文件"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var importer = new ExcelImporter();
                    var data = importer.ImportFromExcel(openFileDialog.FileName);

                    foreach (var item in data)
                    {
                        _dataService.SaveData(item);
                    }

                    MessageBox.Show($"成功导入 {data.Count} 条数据！", "导入完成", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadInitialData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"导入失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UpdateCharts()
        {
            if (PowerData.Count == 0) return;

            var data = PowerData.ToList();
            LoadChartModel = _chartService.CreateLoadCurveChart(data);
            VoltageChartModel = _chartService.CreateVoltageChart(data);
            BarChartModel = _chartService.CreatePowerBarChart(data);
            PieChartModel = _chartService.CreateStatusPieChart(data);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        public bool CanExecute(object parameter)
        {
            return _canExecute?.Invoke() ?? true;
        }

        public void Execute(object parameter)
        {
            _execute();
        }
    }
}