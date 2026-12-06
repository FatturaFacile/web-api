// <copyright file="StatementSchemeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// A statement scheme with its rows as the API shows it (Laravel "StatementSchemeResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="StatementType">The statement type.</param>
/// <param name="Description">The description.</param>
/// <param name="IsActive">Whether the scheme is active.</param>
/// <param name="Rows">The rows, in order.</param>
public sealed record StatementSchemeDto(
    Guid Id,
    string Name,
    string StatementType,
    string? Description,
    bool IsActive,
    IReadOnlyList<StatementSchemeRowDto> Rows)
{
    /// <summary>
    /// Builds the DTO of a scheme.
    /// </summary>
    /// <param name="scheme">The scheme.</param>
    /// <param name="rows">The rows of the scheme, in order.</param>
    /// <returns>The DTO.</returns>
    public static StatementSchemeDto From(StatementScheme scheme, IEnumerable<StatementSchemeRow> rows)
    {
        ArgumentNullException.ThrowIfNull(scheme);
        ArgumentNullException.ThrowIfNull(rows);
        return new StatementSchemeDto(
            scheme.Id,
            scheme.Name,
            scheme.StatementType,
            scheme.Description,
            scheme.IsActive,
            [.. rows.Select(r => new StatementSchemeRowDto(r.Code, r.Label, r.RowType, r.Sign, r.AccountPrefixes, r.Formula))]);
    }
}
