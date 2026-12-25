// <copyright file="ArtifactNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The download names of the documents: only letters, digits and dashes.</summary>
public static class ArtifactNames
{
    /// <summary>Builds a name.</summary>
    /// <param name="extension">The extension without dot.</param>
    /// <param name="parts">The parts of the name.</param>
    /// <returns>The file name.</returns>
    public static string File(string extension, params string[] parts)
    {
        var text = string.Join('-', parts).ToLowerInvariant();
        var safe = new string([.. text.Select(c => char.IsAsciiLetterOrDigit(c) ? c : '-')]);
        return string.Join('-', safe.Split('-', StringSplitOptions.RemoveEmptyEntries)) + "." + extension;
    }
}
