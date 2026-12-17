using AuroraLib.Compression;
using AuroraLib.Compression.Formats.Common;
using AuroraLib.Core;
using BenchmarkDotNet.Attributes;
using Benchmarks.Benchmarks.Config;

namespace Benchmarks.Benchmarks
{
    [Config(typeof(CompressionBenchmarkConfig))]
    [MemoryDiagnoser]
    public unsafe class LZ4ComparisonBenchmark : ICompressionBenchmark
    {
        public const string TestFile = "Test.bmp";

        private byte[] RawTestData = null!;

        public int RawDataLength => RawTestData.Length;

        private byte[] _compressedTestData = null!;

        private MemoryStream _buffer = new MemoryStream();

        private byte[] _comBuffer = null!;

        [GlobalSetup]
        public void Setup()
        {
            RawTestData = File.ReadAllBytes(TestFile);
            LZ4.CompressBlockHeaderless(RawTestData, _buffer, CompressionSettings.Maximum);
            _compressedTestData = _buffer.ToArray();

            // Worst-Case buffer
            int maxLen = K4os.Compression.LZ4.LZ4Codec.MaximumOutputSize(RawDataLength);
            _comBuffer = new byte[maxLen];
        }

        private static void CompressAurora(ReadOnlySpan<byte> input, Stream output, CompressionSettings settings)
        {
            output.SetLength(0);
            LZ4.CompressBlockHeaderless(input, output, settings);
        }

        private static void DecompressAurora(ReadOnlySpan<byte> compressed, Stream output)
        {
            output.SetLength(0);
            LZ4.DecompressBlockHeaderless(compressed.AsReadOnlyStream(), output, (uint)compressed.Length);
        }

        [Benchmark(Description = "Compress: AuroraLib (Fastest)")]
        public int BenchCompressAuroraFast()
        {
            CompressAurora(RawTestData, _buffer, CompressionSettings.Fastest);
            return (int)_buffer.Length;
        }

        [Benchmark(Description = "Compress: AuroraLib (Balanced)")]
        public int BenchCompressAuroraBalanced()
        {
            CompressAurora(RawTestData, _buffer, CompressionSettings.Balanced);
            return (int)_buffer.Length;
        }

        [Benchmark(Description = "Compress: AuroraLib (Maximum)")]
        public int BenchCompressAuroraBest()
        {
            CompressAurora(RawTestData, _buffer, CompressionSettings.Maximum);
            return (int)_buffer.Length;
        }

        [Benchmark(Description = "Decompress: AuroraLib")]
        public void BenchDecompressAurora() =>
            DecompressAurora(_compressedTestData, _buffer);

        [Benchmark(Description = "Compress: K4os (L00_FAST)")]
        public int BenchCompressK4os() =>
            K4os.Compression.LZ4.LZ4Codec.Encode(RawTestData, _comBuffer, K4os.Compression.LZ4.LZ4Level.L00_FAST);

        [Benchmark(Description = "Compress: K4os (L10_OPT)")]
        public int BenchCompressK4osOPT() =>
            K4os.Compression.LZ4.LZ4Codec.Encode(RawTestData, _comBuffer, K4os.Compression.LZ4.LZ4Level.L10_OPT);

        [Benchmark(Description = "Compress: K4os (L12_MAX)")]
        public int BenchCompressK4osMax() =>
            K4os.Compression.LZ4.LZ4Codec.Encode(RawTestData, _comBuffer, K4os.Compression.LZ4.LZ4Level.L12_MAX);

        [Benchmark(Description = "Decompress: K4os")]
        public void BenchDecompressK4os() =>
            K4os.Compression.LZ4.LZ4Codec.Decode(_compressedTestData, _comBuffer);
    }
}
