// <copyright file="PrintTemplateSlug.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Builds template codes from names.</summary>
public static class PrintTemplateSlug
{
    private const int MaxSlug = 70;
    private const int MaxBeforeSuffix = 74;

    /// <summary>Gets the slug of a name: lower case ASCII words joined by dashes.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The slug, "template" when nothing is left.</returns>
    public static string Of(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var slug = new StringBuilder();
        foreach (var character in name.Replace("\u00DF", "ss", StringComparison.Ordinal).Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(character))
            {
                _ = slug.Append(char.ToLowerInvariant(character));
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark && slug.Length > 0 && slug[^1] != '-')
            {
                _ = slug.Append('-');
            }
        }

        var text = slug.ToString(0, Math.Min(slug.Length, MaxSlug)).Trim('-');
        return text.Length > 0 ? text : "template";
    }

    /// <summary>Makes a code free by adding -2, -3 and so on.</summary>
    /// <param name="code">The wanted code.</param>
    /// <param name="used">The codes already taken.</param>
    /// <returns>A free code.</returns>
    public static string Unique(string code, IReadOnlyCollection<string> used)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentNullException.ThrowIfNull(used);
        var candidate = code;
        var suffix = 1;
        while (used.Contains(candidate, StringComparer.Ordinal))
        {
            suffix++;
            candidate = string.Create(CultureInfo.InvariantCulture, $"{code[..Math.Min(code.Length, MaxBeforeSuffix)]}-{suffix}");
        }

        return candidate;
    }
}
