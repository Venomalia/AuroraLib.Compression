using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Reports;
using BenchmarkDotNet.Running;

namespace Benchmarks.Benchmarks.Config
{

    public class RatioColumn : IColumn
    {
        public string Id => nameof(RatioColumn);
        public string ColumnName => "Ratio";
        public bool AlwaysShow => true;
        public ColumnCategory Category => ColumnCategory.Custom;
        public int PriorityInCategory => 1;
        public bool IsNumeric => true;
        public UnitType UnitType => UnitType.Dimensionless;
        public string Legend => "Compressed size relative to the original size";

        public string GetValue(Summary summary, BenchmarkCase benchmarkCase)
        {
            var (outputSize, rawSize) = CompressionBenchmarkConfig.GetMetrics(benchmarkCase);
            return outputSize.HasValue ? $"{(double)outputSize.Value / rawSize * 100:F2} %" : "-";
        }

        public string GetValue(Summary summary, BenchmarkCase benchmarkCase, SummaryStyle style) => GetValue(summary, benchmarkCase);
        public bool IsDefault(Summary summary, BenchmarkCase benchmarkCase) => false;
        public bool IsAvailable(Summary summary) => true;
    }
}
