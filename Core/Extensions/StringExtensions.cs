using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace Core.Extensions;

public static class StringExtensions
{
    public static string NormalizeForSearch(this string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return input;

        // Türkçe karakterleri İngilizce karakterlere çevir
        input = input.Replace('ı', 'i')
                    .Replace('İ', 'i')
                    .Replace('ğ', 'g')
                    .Replace('Ğ', 'g')
                    .Replace('ü', 'u')
                    .Replace('Ü', 'u')
                    .Replace('ş', 's')
                    .Replace('Ş', 's')
                    .Replace('ö', 'o')
                    .Replace('Ö', 'o')
                    .Replace('ç', 'c')
                    .Replace('Ç', 'c');

        // Küçük harfe çevir ve boşlukları temizle
        return Regex.Replace(input.ToLowerInvariant(), @"\s+", " ").Trim();
    }

    public static string NormalizeColor(this string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            return color;

        // Özel durumlar
        if (color.Equals("Renk degisimi", StringComparison.OrdinalIgnoreCase))
            return color;

        // Renkleri ayır (eğer çift renk varsa)
        var colors = color.Split('/');

        // Sayıları ve boşlukları temizle
        var cleanColors = colors.Select(c => Regex.Replace(c.Trim(), @"\d+", "")).ToList();

        // Tek renk durumu
        if (cleanColors.Count == 1)
            return cleanColors[0];

        // Çift renk durumu
        if (cleanColors.Count == 2)
        {
            // İki renk aynıysa
            if (cleanColors[0].Equals(cleanColors[1], StringComparison.OrdinalIgnoreCase))
                return cleanColors[0];

            // Farklı iki renk
            return $"{cleanColors[0]}/{cleanColors[1]}";
        }

        return color;
    }
}