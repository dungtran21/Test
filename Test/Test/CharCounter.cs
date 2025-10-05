using System;
using System.Collections.Generic;
using System.Text;

namespace Test
{
    internal class CharCounter

    {
        private readonly Dictionary<char, int> _counts = new();
        private readonly List<char> _order = new();
        private bool IsAsciiAlphaNum(char c)
        {
            return (c >= '0' && c <= '9')
                || (c >= 'A' && c <= 'Z')
                || (c >= 'a' && c <= 'z');
        }
        public void Count(string input)
        {
            _counts.Clear();
            _order.Clear();

            foreach (char c in input)
            {
                if (IsAsciiAlphaNum(c))
                {
                    if (_counts.TryGetValue(c, out int count))
                    {
                        _counts[c] = count + 1;
                    }
                    else
                    {
                        _counts[c] = 1;
                        _order.Add(c);
                    }
                }
            }
        }
        public void PrintInAppearanceOrder()
        {
            foreach (var ch in _order)
            {
                Console.WriteLine($"{ch}: {_counts[ch]}");
            }
        }
    }
}
