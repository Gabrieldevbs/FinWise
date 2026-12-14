using System.Diagnostics.CodeAnalysis;

namespace FinWise.Domain.Extensions
{
    public static class StringExtension
    {
        public static bool IsNotEmpty([NotNullWhen(true)]this string? Text)
        {
            return !string.IsNullOrWhiteSpace(Text);
        }
    }
}
