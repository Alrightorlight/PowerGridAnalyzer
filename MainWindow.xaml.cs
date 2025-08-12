using System;
using System.Windows;
using Microsoft.Win32;
using PowerGridAnalyzer.Views;

namespace PowerGridAnalyzer
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Content = new MainView();
        }

        private void ImportExcel_Click(object sender, RoutedEventArgs e)
        {
            // 导入功能在MainView中实现
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("电网数据分析系统 v1.0\n基于WPF的现代化电网数据分析工具", "关于");
        }
    }
}