// <copyright file="DocumentComparison.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Matches the documents of two revisions by code and checksum.</summary>
public static class DocumentComparison
{
    /// <summary>Compares the documents.</summary>
    /// <param name="from">The older revision.</param>
    /// <param name="to">The newer revision.</param>
    /// <param name="before">The documents of the older revision.</param>
    /// <param name="after">The documents of the newer revision.</param>
    /// <returns>The comparison.</returns>
    public static DocumentComparisonDto Compare(Guid from, Guid to, IReadOnlyList<ComparedDocumentDto> before, IReadOnlyList<ComparedDocumentDto> after)
    {
        ArgumentNullException.ThrowIfNull(before);
        ArgumentNullException.ThrowIfNull(after);
        var older = before.ToDictionary(d => d.Code, StringComparer.Ordinal);
        var newer = after.Select(d => d.Code).ToHashSet(StringComparer.Ordinal);
        return new DocumentComparisonDto
        {
            From = from,
            To = to,
            Added = [.. after.Where(d => !older.ContainsKey(d.Code))],
            Removed = [.. before.Where(d => !newer.Contains(d.Code))],
            Changed =
            [
                .. after
                    .Where(d => older.TryGetValue(d.Code, out var old) && !string.Equals(old.ChecksumSha256, d.ChecksumSha256, StringComparison.Ordinal))
                    .Select(d => new ChangedDocumentDto(d.Code, d.Title, older[d.Code], d)),
            ],
            Unchanged = [.. after.Where(d => older.TryGetValue(d.Code, out var old) && string.Equals(old.ChecksumSha256, d.ChecksumSha256, StringComparison.Ordinal))],
        };
    }
}
