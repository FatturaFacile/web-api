// <copyright file="CsvProfilePresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Turns a CSV profile into its representation, and the other way round for its column mapping.
/// </summary>
public static class CsvProfilePresenter
{
    /// <summary>Presents a profile.</summary>
    /// <param name="profile">The profile.</param>
    /// <returns>The profile, as the API shows it.</returns>
    public static CsvProfileDto Present(StatementCsvProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new CsvProfileDto(
            profile.Id,
            profile.Name,
            profile.AccountIban,
            profile.Currency,
            profile.Delimiter,
            profile.HasHeader,
            profile.DateFormat,
            profile.DecimalSeparator,
            profile.ThousandsSeparator,
            ColumnsOf(profile));
    }

    /// <summary>
    /// Reads the column mapping a profile stores.
    /// </summary>
    /// <param name="profile">The profile.</param>
    /// <returns>The field names, with the header name or the position of their column.</returns>
    public static IReadOnlyDictionary<string, string?> ColumnsOf(StatementCsvProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return JsonSerializer.Deserialize<Dictionary<string, string?>>(profile.ColumnsJson) ?? [with(StringComparer.Ordinal)];
    }
}
