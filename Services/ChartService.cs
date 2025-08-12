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

        // 修改后的柱状图方法，使用LineSeries模拟柱状图效果
        public PlotModel CreatePowerBarChart(List<PowerDataModel> data)
        {
            var model = new PlotModel { Title = "功率柱状图" };

            var categoryAxis = new CategoryAxis { Position = AxisPosition.Bottom };
            var valueAxis = new LinearAxis { Position = AxisPosition.Left, Title = "功率 (MW)" };

            model.Axes.Add(categoryAxis);
            model.Axes.Add(valueAxis);

            // 使用LineSeries或直接使用Series基类
            var groupedData = data.GroupBy(d => d.StationName)
                                 .Select(g => new { Station = g.Key, AveragePower = g.Average(d => d.Power) })
                                 .OrderByDescending(x => x.AveragePower)
                                 .ToList();

            // 为每个数据点创建独立的线段来模拟柱状图
            for (int i = 0; i < groupedData.Count; i++)
            {
                var item = groupedData[i];
                categoryAxis.Labels.Add(item.Station);

                var barSeries = new LineSeries
                {
                    Title = item.Station,
                    StrokeThickness = 30, // 调整粗细来模拟柱子宽度
                    Color = GetColorByIndex(i)
                };

                // 创建从0到值的垂直线段
                barSeries.Points.Add(new DataPoint(i, 0));
                barSeries.Points.Add(new DataPoint(i, item.AveragePower));

                model.Series.Add(barSeries);
            }

            return model;
        }

        // 简化版的饼图替代方案，使用简单的线图
        public PlotModel CreateStatusPieChart(List<PowerDataModel> data)
        {
            var model = new PlotModel { Title = "状态分布" };

            var categoryAxis = new CategoryAxis { Position = AxisPosition.Bottom };
            var valueAxis = new LinearAxis { Position = AxisPosition.Left, Title = "数量" };

            model.Axes.Add(categoryAxis);
            model.Axes.Add(valueAxis);

            var statusGroups = data.GroupBy(d => d.Status)
                                  .Select(g => new { Status = g.Key, Count = g.Count() })
                                  .ToList();

            // 使用简单的柱状图替代饼图
            var barSeries = new LineSeries
            {
                Title = "状态数量",
                StrokeThickness = 25,
                Color = OxyColors.Green
            };

            for (int i = 0; i < statusGroups.Count; i++)
            {
                var group = statusGroups[i];
                categoryAxis.Labels.Add(group.Status);
                barSeries.Points.Add(new DataPoint(i, group.Count));
            }

            model.Series.Add(barSeries);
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