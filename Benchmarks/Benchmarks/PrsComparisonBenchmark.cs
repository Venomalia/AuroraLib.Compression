using AuroraLib.Compression;
using AuroraLib.Compression.Formats.Sega;
using AuroraLib.Compression.Interfaces;
using BenchmarkDotNet.Attributes;
using Benchmarks.Benchmarks.Config;
using prs_rs.Net.Sys;

namespace Benchmarks.Benchmarks
{
    [Config(typeof(CompressionBenchmarkConfig))]
    [MemoryDiagnoser]
    public unsafe class PrsComparisonBenchmark : ICompressionBenchmark
    {
        public const string TestFile = "Test.bmp";

        private byte[] RawTestData = null!;

        public int RawDataLength => RawTestData.Length;

        private byte[] _compressedTestData = null!;

        private MemoryStream _buffer = new MemoryStream();

        private byte[] _prsBuffer = null!;

        private static ICompressionAlgorithm Instance = new PRS();

        [GlobalSetup]
        public void Setup()
        {
            RawTestData = File.ReadAllBytes(TestFile);

            CompressAurora(RawTestData, _buffer, CompressionSettings.Maximum);
            _compressedTestData = _buffer.ToArray();

            // Worst-Case buffer
            nuint maxLen = NativeMethods.prs_calculate_max_compressed_size((nuint)RawTestData.Length);
            _prsBuffer = new byte[maxLen];
        }

        private static void CompressAurora(ReadOnlySpan<byte> input, Stream output, CompressionSettings settings)
        {
            output.SetLength(0);
            Instance.Compress(input, output, settings);
        }

        private static void DecompressAurora(ReadOnlySpan<byte> compressed, Stream output)
        {
            output.SetLength(0);
            Instance.Decompress(compressed, output);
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
        public void BenchDecompressAurora() => DecompressAurora(_compressedTestData, _buffer);


        [Benchmark(Description = "Compress: prs-rs (Rust)")]
        public int BenchCompressPrsRs()
        {
            fixed (byte* srcPtr = RawTestData)
            fixed (byte* dstPtr = _prsBuffer)
            {
                return (int)NativeMethods.prs_compress(srcPtr, dstPtr, (nuint)RawTestData.Length);
            }
        }

        [Benchmark(Description = "Decompress: prs-rs (Rust)")]
        public void BenchDecompressPrsRs()
        {
            fixed (byte* srcPtr = _compressedTestData)
            fixed (byte* dstPtr = _prsBuffer)
            {
                NativeMethods.prs_decompress(srcPtr, dstPtr);
            }
        }

    }
}
