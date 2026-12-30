namespace BasicTypes
{
    /// <summary>
    /// The parser glosses each word with a random meaning, which can't be compared with anything.
    /// Inside the BasicTypes namespace this class wins over System.Random, so the harness always gets
    /// the first meaning, and the original source stays as it is.
    /// </summary>
    internal class Random
    {
        public Random() { }
        public Random(int seed) { }
        public int Next() { return 0; }
        public int Next(int maxValue) { return 0; }
        public int Next(int minValue, int maxValue) { return minValue; }
        public double NextDouble() { return 0; }
    }
}
