using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Parameters;
using BenchmarkDotNet.Running;

namespace Benchmarks.Benchmarks.Config
{
    public class CompressionBenchmarkConfig : ManualConfig
    {
        public CompressionBenchmarkConfig()
        {
            AddColumn(new ThroughputColumn());
            AddColumn(new RatioColumn());
        }

        private static readonly Dictionary<string, (int? outputSize, int rawSize)> _cache = new();

        internal static (int? outputSize, int rawSize) GetMetrics(BenchmarkCase benchmarkCase)
        {
            string paramKey = string.Join("_", benchmarkCase.Parameters.Items.Select(p => $"{p.Name}={p.Value}"));
            string key = $"{benchmarkCase.Descriptor.WorkloadMethod.Name}_{paramKey}";

            if (!_cache.TryGetValue(key, out var result))
            {
                var type = benchmarkCase.Descriptor.Type;
                var instance = (ICompressionBenchmark)Activator.CreateInstance(type)!;

                foreach (ParameterInstance param in benchmarkCase.Parameters.Items)
                {
                    var prop = type.GetProperty(param.Name);
                    if (prop != null)
                    {
                        prop.SetValue(instance, param.Value);
                    }
                    else
                    {
                        type.GetField(param.Name)?.SetValue(instance, param.Value);
                    }
                }

                instance.Setup();

                int rawSize = instance.RawDataLength;
                int? outputSize = null;

                if (benchmarkCase.Descriptor.WorkloadMethod.ReturnType == typeof(int))
                {
                    outputSize = (int)benchmarkCase.Descriptor.WorkloadMethod.Invoke(instance, null)!;
                }

                result = (outputSize, rawSize);
                _cache[key] = result;
            }

            return result;
        }
    }
}
