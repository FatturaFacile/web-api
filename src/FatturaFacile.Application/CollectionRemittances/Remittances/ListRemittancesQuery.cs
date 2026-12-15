// <copyright file="ListRemittancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Lists the remittances, newest number first.</summary>
/// <param name="Grid">The paging, sorting and filtering.</param>
public sealed record ListRemittancesQuery(GridRequest Grid) : IQuery<GridResult<RemittanceBatchDto>>
{
    /// <summary>Gets the type filter.</summary>
    public string? BatchType { get; init; }

    /// <summary>Gets the accounting mode filter.</summary>
    public string? AccountingMode { get; init; }

    /// <summary>Gets the status filter.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the bank account filter.</summary>
    public string? BankAccountId { get; init; }

    /// <summary>Gets the first remittance day (yyyy-MM-dd).</summary>
    public string? From { get; init; }

    /// <summary>Gets the last remittance day (yyyy-MM-dd).</summary>
    public string? To { get; init; }
}
