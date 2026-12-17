using AuroraLib.Compression;
using AuroraLib.Compression.Formats.Nintendo;
using AuroraLib.Compression.Interfaces;
using BenchmarkDotNet.Attributes;
using Benchmarks.Benchmarks.Config;

namespace Benchmarks.Benchmarks
{
    [Config(typeof(CompressionBenchmarkConfig))]
    [MemoryDiagnoser]
    public unsafe class Yaz0ComparisonBenchmark : ICompressionBenchmark
    {
        public const string TestFile = "Test.bmp";

        private byte[] RawTestData = null!;

        public int RawDataLength => RawTestData.Length;

        private byte[] _compressedTestData = null!;

        private MemoryStream _buffer = new MemoryStream();

        private byte[] _prsBuffer = null!;

        private static ICompressionAlgorithm Instance = new Yaz0();

        [GlobalSetup]
        public void Setup()
        {
            RawTestData = File.ReadAllBytes(TestFile);

            CompressAurora(RawTestData, _buffer, CompressionSettings.Maximum);
            _compressedTestData = _buffer.ToArray();
            _prsBuffer = new byte[RawTestData.Length];
        }

        private static void CompressAurora(ReadOnlySpan<byte> input, Stream output, CompressionSettings settings)
        {
            output.SetLength(0);
            Instance.Compress(input, output, settings);
        }

        [Benchmark(Description = "Compress: AuroraLib (Fastest)")]
        public int BenchCompressAuroraFast()
        {
            CompressAurora(RawTestData, _buffer, CompressionSettings.Fastest);
            return (int)_buffer.Length;
        }

        [Benchmark(Description = "Compress: AuroraLib (Maximum)")]
        public int BenchCompressAuroraBest()
        {
            CompressAurora(RawTestData, _buffer, CompressionSettings.Maximum);
            return (int)_buffer.Length;
        }

        [Benchmark(Description = "Decompress: AuroraLib")]
        public void BenchDecompressAurora()
        {
            _buffer.SetLength(0);
            Instance.Decompress(_compressedTestData, _buffer);
        }

        [Benchmark(Description = "Compress: CsYaz0 (Fastest (0))")]
        public int BenchCompressCsYaz0Fast()
        {
            using var com = CsYaz0.Yaz0.Compress(RawTestData, 0, 0);
            return com.AsSpan().Length;
        }

        [Benchmark(Description = "Compress: CsYaz0 (Best (9))")]
        public int BenchCompressCsYaz0Best()
        {
            using var com = CsYaz0.Yaz0.Compress(RawTestData, 0, 9);
            return com.AsSpan().Length;
        }

        [Benchmark(Description = "Decompress: CsYaz0")]
        public void BenchDecompressCsYaz0()
        {
            CsYaz0.Yaz0.Decompress(_compressedTestData, _prsBuffer);
        }

    }
}
