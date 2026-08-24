namespace SlotsHelper.RNG
{
    public sealed class RngHelper
    {
        private readonly Mt19937 _mt;

        // Default: entropy-seeded. One per thread, streamed across that thread's spins.
        public RngHelper()
        {
            // fast, non-crypto seeding — RandomNumberGenerator.Fill is pathologically slow on Unity Mono
            var seeder = new Random(Environment.TickCount ^ Guid.NewGuid().GetHashCode());
            var key = new uint[4];
            for (int i = 0; i < 4; i++)
                key[i] = (uint)seeder.Next();
            _mt = new Mt19937(key);
        }

        // Optional: explicit seed for reproducible debugging runs.
        public RngHelper(uint seed) => _mt = new Mt19937(seed);

        public uint NextUInt() => _mt.NextUInt();

        // [0, bound) — unbiased via rejection.
        public int Next(int bound)
        {
            if (bound <= 0) throw new ArgumentOutOfRangeException(nameof(bound));
            uint b = (uint)bound;
            uint limit = uint.MaxValue - (uint.MaxValue % b);
            uint r;
            do { r = NextUInt(); } while (r >= limit);
            return (int)(r % b);
        }

        // [min, max)
        public int Next(int min, int max)
        {
            if (max <= min) throw new ArgumentOutOfRangeException(nameof(max));
            return min + Next(max - min);
        }

        // [0, 1) with 53-bit precision.
        public double NextDouble()
        {
            uint a = NextUInt() >> 5; // 27 bits
            uint b = NextUInt() >> 6; // 26 bits
            return (a * 67108864.0 + b) / 9007199254740992.0;
        }

        // Computes its own total — no external totalWeight to fall out of sync.
        public int GetIndex(int[] weights)
        {
            int total = 0;
            for (int i = 0; i < weights.Length; i++) total += weights[i];
            if (total <= 0) throw new ArgumentException("weights sum to zero", nameof(weights));

            int pick = Next(total);
            for (int i = 0; i < weights.Length; i++)
            {
                if (pick < weights[i]) return i;
                pick -= weights[i];
            }
            return weights.Length - 1; // unreachable; guards float/edge drift
        }

        public void Shuffle<T>(T[] array)
        {
            for (int i = array.Length; i > 1; i--)
            {
                int j = Next(i);
                (array[j], array[i - 1]) = (array[i - 1], array[j]);
            }
        }

        // [min, max)
        public long NextLong(long min, long max)
        {
            if (max <= min) throw new ArgumentOutOfRangeException(nameof(max));
            ulong range = (ulong)(max - min);
            ulong limit = ulong.MaxValue - (ulong.MaxValue % range);
            ulong r;
            do
            {
                r = ((ulong)NextUInt() << 32) | NextUInt();
            } while (r >= limit);
            return (long)(r % range) + min;
        }
    }
}
