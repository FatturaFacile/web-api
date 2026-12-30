// <copyright file="SqlSanitizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Observability;

/// <summary>Removes the literals of SQL statements, so that equal shapes can be grouped and nothing personal is stored.</summary>
public static partial class SqlSanitizer
{
    [GeneratedRegex(@"/\*.*?\*/", RegexOptions.Singleline, 1000)]
    private static partial Regex BlockComments { get; }

    [GeneratedRegex(@"--[^\r\n]*", RegexOptions.None, 1000)]
    private static partial Regex LineComments { get; }

    [GeneratedRegex(@"'(?:[^']|'')*'", RegexOptions.None, 1000)]
    private static partial Regex Strings { get; }

    [GeneratedRegex(@"(?<![\w.""@$:])-?\b\d+(?:\.\d+)?\b(?![\w""])", RegexOptions.None, 1000)]
    private static partial Regex Numbers { get; }

    [GeneratedRegex(@"\b(?<keyword>in|values)\s*\(\s*(?:\?|[@$:]\w+)(?:\s*,\s*(?:\?|[@$:]\w+))*\s*\)", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Lists { get; }

    [GeneratedRegex(@"\s+", RegexOptions.None, 1000)]
    private static partial Regex Spaces { get; }

    [GeneratedRegex(@"^\s*(?:\(\s*)*(?:select|with)\b", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Reads { get; }

    /// <summary>Replaces comments, literals and parameter lists with placeholders.</summary>
    /// <param name="sql">The statement.</param>
    /// <returns>The normalized statement.</returns>
    public static string Normalize(string sql)
    {
        ArgumentNullException.ThrowIfNull(sql);
        sql = BlockComments.Replace(sql, " ");
        sql = LineComments.Replace(sql, " ");
        sql = Strings.Replace(sql, "?");
        sql = Numbers.Replace(sql, "?");
        sql = Lists.Replace(sql, "${keyword} (?)");
        return Spaces.Replace(sql, " ").Trim().TrimEnd(';');
    }

    /// <summary>Identifies a normalized statement.</summary>
    /// <param name="normalized">The normalized statement.</param>
    /// <returns>The fingerprint.</returns>
    public static string Fingerprint(string normalized)
    {
        ArgumentNullException.ThrowIfNull(normalized);
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(normalized.ToUpperInvariant()));
        return Convert.ToHexStringLower(hash)[..40];
    }

    /// <summary>Determines whether a statement only reads.</summary>
    /// <param name="sql">The statement.</param>
    /// <returns><see langword="true"/> for SELECT and WITH.</returns>
    public static bool IsSelect(string sql)
    {
        ArgumentNullException.ThrowIfNull(sql);
        return Reads.IsMatch(sql);
    }
}
