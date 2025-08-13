using System;
using System.Collections.Generic;
using System.Linq;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using PowerGridAnalyzer.Models;

namespace PowerGridAnalyzer.Services
{
    public class ChartService
    {
        public PlotModel CreateLoadCurveChart(List<PowerDataModel> data)
        {
            var model = new PlotModel { Title = "负荷曲线图" };

            var dateTimeAxis = new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                Title = "时间",
                StringFormat = "MM-dd HH:mm"
            };
            model.Axes.Add(dateTimeAxis);

            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "功率 (MW)"
            };
            model.Axes.Add(valueAxis);

            var series = new LineSeries
            {
                Title = "功率负荷",
                MarkerType = MarkerType.Circle,
                MarkerSize = 3,
                StrokeThickness = 2
            };

            foreach (var item in data.OrderBy(d => d.Timestamp))
            {
                series.Points.Add(new DataPoint(DateTimeAxis.ToDouble(item.Timestamp), item.Power));
            }

            model.Series.Add(series);
            return model;
        }

        public PlotModel CreateVoltageChart(List<PowerDataModel> data)
        {
            var model = new PlotModel { Title = "电压时间轴图" };

            var dateTimeAxis = new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                Title = "时间",
                StringFormat = "MM-dd HH:mm"
            };
            model.Axes.Add(dateTimeAxis);

            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "电压 (kV)"
            };
            model.Axes.Add(valueAxis);

            var series = new LineSeries
            {
                Title = "电压",
                Color = OxyColors.Blue,
                MarkerType = MarkerType.Diamond,
                MarkerSize = 2
            };

            foreach (var item in data.OrderBy(d => d.Timestamp))
            {
                series.Points.Add(new DataPoint(DateTimeAxis.ToDouble(item.Timestamp), item.Voltage));
            }

            model.Series.Add(series);
            return model;
        }

        public PlotModel CreatePowerBarChart(List<PowerDataModel> data)
        {
            var model = new PlotModel
            {
                Title = "功率柱状图",
                PlotMargins = new OxyThickness(80, 20, 20, 80)
            };

            var groupedData = data.GroupBy(d => d.StationName)
                                 .Select(g => new { Station = g.Key, AveragePower = g.Average(d => d.Power) })
                                 .OrderByDescending(x => x.AveragePower)
                                 .Take(20)
                                 .ToList();

            // 创建分类轴（Y轴，因为是水平柱状图）
            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                Title = "电站名称",
                FontSize = 10,
                TitleFontSize = 12
            };

            // 创建数值轴（X轴）
            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "平均功率 (MW)",
                Minimum = 0,
                MinimumPadding = 0,
                MaximumPadding = 0.1,
                FontSize = 10,
                TitleFontSize = 12,
                MajorGridlineStyle = LineStyle.Dot,
                MajorGridlineColor = OxyColor.FromArgb(100, 128, 128, 128)
            };

            model.Axes.Add(categoryAxis);
            model.Axes.Add(valueAxis);

            // 使用 BarSeries 创建水平柱状图
            var barSeries = new BarSeries
            {
                Title = "平均功率",
                FillColor = OxyColor.FromRgb(70, 130, 180),
                StrokeColor = OxyColors.Black,
                StrokeThickness = 1
            };

            // 添加数据和标签
            for (int i = 0; i < groupedData.Count; i++)
            {
                var item = groupedData[i];
                categoryAxis.Labels.Add(item.Station);
                barSeries.Items.Add(new BarItem { Value = item.AveragePower });
            }

            model.Series.Add(barSeries);
            model.IsLegendVisible = false;

            return model;
        }

        // 根据比例返回渐变颜色的辅助方法
        private OxyColor GetGradientColor(double ratio)
        {
            // ratio: 0-1，0为最小值，1为最大值
            if (ratio >= 0.8) return OxyColor.FromRgb(220, 20, 60);   // 红色（最高）
            if (ratio >= 0.6) return OxyColor.FromRgb(255, 140, 0);   // 橙色
            if (ratio >= 0.4) return OxyColor.FromRgb(255, 215, 0);   // 金色
            if (ratio >= 0.2) return OxyColor.FromRgb(50, 205, 50);   // 绿色
            return OxyColor.FromRgb(70, 130, 180);                    // 蓝色（最低）
        }


        public PlotModel CreateStatusPieChart(List<PowerDataModel> data)
        {
            var model = new PlotModel { Title = "状态分布" };

            var statusGroups = data.GroupBy(d => d.Status)
                                  .Select(g => new { Status = g.Key, Count = g.Count() })
                                  .ToList();

            // 创建真正的饼图
            var pieSeries = new PieSeries
            {
                StrokeThickness = 2.0,
                InsideLabelPosition = 0.8,
                AngleSpan = 360,
                StartAngle = 0
            };

            // 定义颜色
            var colors = new OxyColor[]
            {
        OxyColors.Red,
        OxyColors.Green,
        OxyColors.Blue,
        OxyColors.Orange,
        OxyColors.Purple,
        OxyColors.Yellow,
        OxyColors.Cyan,
        OxyColors.Magenta
            };

            // 为每个状态添加饼图切片
            for (int i = 0; i < statusGroups.Count; i++)
            {
                var group = statusGroups[i];
                var slice = new PieSlice(group.Status, group.Count)
                {
                    IsExploded = false,
                    Fill = i < colors.Length ? colors[i] : GetColorByIndex(i)
                };

                pieSeries.Slices.Add(slice);
            }

            model.Series.Add(pieSeries);
            return model;
        }

        // 根据索引返回不同颜色
        private OxyColor GetColorByIndex(int index)
        {
            var colors = new[]
            {
                OxyColors.Blue,
                OxyColors.Red,
                OxyColors.Green,
                OxyColors.Orange,
                OxyColors.Purple,
                OxyColors.Brown,
                OxyColors.Pink,
                OxyColors.Gray
            };
            return colors[index % colors.Length];
        }
    }
}