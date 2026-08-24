namespace SlotsHelper.RNG
{
    public sealed class Mt19937
    {
        private const int N = 624;
        private const int M = 397;
        private const uint MatrixA = 0x9908b0df;
        private const uint UpperMask = 0x80000000;
        private const uint LowerMask = 0x7fffffff;

        private readonly uint[] _mt = new uint[N];
        private int _index;

        public Mt19937(uint seed)
        {
            SeedScalar(seed);
            _index = N;
        }

        // Seed from a full key (e.g. multiple entropy words) for better state mixing.
        public Mt19937(uint[] key)
        {
            SeedScalar(19650218u);
            int i = 1, j = 0;
            int k = Math.Max(N, key.Length);
            unchecked
            {
                for (; k > 0; k--)
                {
                    _mt[i] = (_mt[i] ^ ((_mt[i - 1] ^ (_mt[i - 1] >> 30)) * 1664525u)) + key[j] + (uint)j;
                    i++; j++;
                    if (i >= N) { _mt[0] = _mt[N - 1]; i = 1; }
                    if (j >= key.Length) j = 0;
                }
                for (k = N - 1; k > 0; k--)
                {
                    _mt[i] = (_mt[i] ^ ((_mt[i - 1] ^ (_mt[i - 1] >> 30)) * 1566083941u)) - (uint)i;
                    i++;
                    if (i >= N) { _mt[0] = _mt[N - 1]; i = 1; }
                }
            }
            _mt[0] = 0x80000000u;
            _index = N;
        }

        private void SeedScalar(uint seed)
        {
            unchecked
            {
                _mt[0] = seed;
                for (uint i = 1; i < N; i++)
                    _mt[i] = 1812433253u * (_mt[i - 1] ^ (_mt[i - 1] >> 30)) + i;
            }
        }

        public uint NextUInt()
        {
            if (_index >= N) Generate();

            uint y = _mt[_index++];
            y ^= y >> 11;
            y ^= (y << 7) & 0x9d2c5680;
            y ^= (y << 15) & 0xefc60000;
            y ^= y >> 18;
            return y;
        }

        private void Generate()
        {
            for (int i = 0; i < N; i++)
            {
                uint y = (_mt[i] & UpperMask) | (_mt[(i + 1) % N] & LowerMask);
                _mt[i] = _mt[(i + M) % N] ^ (y >> 1);
                if ((y & 1) != 0) _mt[i] ^= MatrixA;
            }
            _index = 0;
        }
    }
}
