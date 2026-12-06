// <copyright file="UpdateNumberingSeriesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Changes a numbering series ("PUT /api/v1/invoicing/numbering-series/{id}"); the omitted fields keep their value. Once the
/// series handed out a number its prefix and padding are frozen and its next number can only move forward (the numbers of
/// fiscal documents are never reused).
/// </summary>
/// <param name="Id">The series to change.</param>
public sealed record UpdateNumberingSeriesCommand(Guid Id) : ICommand<NumberingSeriesDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the prefix (letters, digits and ". _ / -", at most 20 characters).
    /// </summary>
    public Optional<string?> Prefix { get; init; }

    /// <summary>
    /// Gets the padding (1 to 10).
    /// </summary>
    public Optional<int?> Padding { get; init; }

    /// <summary>
    /// Gets the number the series hands out next (1 to 999999999).
    /// </summary>
    public Optional<int?> NextNumber { get; init; }
}
