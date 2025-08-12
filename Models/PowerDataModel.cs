using System;
using System.ComponentModel;

namespace PowerGridAnalyzer.Models
{
    public class PowerDataModel : INotifyPropertyChanged
    {
        private int _id;
        private DateTime _timestamp;
        private double _voltage;
        private double _current;
        private double _power;
        private double _frequency;
        private double _loadFactor;
        private string _stationName;
        private string _deviceType;
        private string _status;
        private string _notes;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public DateTime Timestamp
        {
            get => _timestamp;
            set { _timestamp = value; OnPropertyChanged(); }
        }

        public double Voltage
        {
            get => _voltage;
            set { _voltage = value; OnPropertyChanged(); }
        }

        public double Current
        {
            get => _current;
            set { _current = value; OnPropertyChanged(); }
        }

        public double Power
        {
            get => _power;
            set { _power = value; OnPropertyChanged(); }
        }

        public double Frequency
        {
            get => _frequency;
            set { _frequency = value; OnPropertyChanged(); }
        }

        public double LoadFactor
        {
            get => _loadFactor;
            set { _loadFactor = value; OnPropertyChanged(); }
        }

        public string StationName
        {
            get => _stationName;
            set { _stationName = value; OnPropertyChanged(); }
        }

        public string DeviceType
        {
            get => _deviceType;
            set { _deviceType = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}