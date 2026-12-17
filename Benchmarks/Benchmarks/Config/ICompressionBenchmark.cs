namespace Benchmarks.Benchmarks.Config
{
    public interface ICompressionBenchmark
    {
        int RawDataLength { get; }
        void Setup();
    }
}
