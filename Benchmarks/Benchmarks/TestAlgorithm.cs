using AuroraLib.Compression;
using AuroraLib.Compression.Interfaces;
using AuroraLib.Core.IO;
using BenchmarkDotNet.Attributes;
using Benchmarks.Benchmarks.Config;

namespace Benchmarks.Benchmarks
{
    [Config(typeof(CompressionBenchmarkConfig))]
    [MemoryDiagnoser]
    public class TestAlgorithm<T> : ICompressionBenchmark where T : ICompressionAlgorithm, new()
    {
        public const string TestFile = "Test.bmp";
        public Stream TestRawData = Stream.Null;
        public Stream TestComData = Stream.Null;
        public T Instance = new();

        public int RawDataLength => (int)TestRawData.Length;

        [Params(15)]
        public int Quality;

        [GlobalSetup]
        public void Setup()
        {
            using FileStream input = new(TestFile, FileMode.Open, FileAccess.Read);
            TestRawData = new MemoryPoolStream(input, 1024 * 1024); //read 1mb
            TestComData = Instance.Compress(TestRawData, Quality);
        }

        [GlobalCleanup]
        public void GlobalCleanup()
        {
            TestRawData.Dispose();
            TestComData.Dispose();
        }

        [Benchmark]
        public int Compress()
        {
            using MemoryPoolStream output = new();
            TestRawData.Position = 0;
            output.Position = 0;
            Instance.Compress(TestRawData, output, Quality);
            return (int)output.Length;
        }

        [Benchmark]
        public void Decompress()
        {
            using MemoryPoolStream output = new();
            TestComData.Position = 0;
            output.Position = 0;
            Instance.Decompress(TestComData, output);
        }
    }
}
