using System;
using System.Text;

namespace PerfSamples
{
    /// <summary>
    /// String concat and span-based samples.
    /// </summary>
    public static class StringSamples
    {
        public static string ConcatUsingPlus(string a, string b, string c)
        {
            return a + b + c;
        }

        public static string ConcatUsingStringBuilder(string a, string b, string c)
        {
            var sb = new StringBuilder();
            sb.Append(a);
            sb.Append(b);
            sb.Append(c);
            return sb.ToString();
        }

        // Using string.Create + Span<char> for minimal allocations
        public static string ConcatUsingStringCreate(string a, string b, string c)
        {
            int len = a.Length + b.Length + c.Length;
            return string.Create(len, (a, b, c), (span, state) =>
            {
                var (x, y, z) = state;
                int pos = 0;
                x.AsSpan().CopyTo(span.Slice(pos, x.Length)); pos += x.Length;
                y.AsSpan().CopyTo(span.Slice(pos, y.Length)); pos += y.Length;
                z.AsSpan().CopyTo(span.Slice(pos, z.Length));
            });
        }
    }
}
