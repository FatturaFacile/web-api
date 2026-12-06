// <copyright file="CreateNumberingSeriesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Creates the numbering series of a document type for a fiscal year ("POST /api/v1/invoicing/numbering-series").
/// </summary>
public sealed record CreateNumberingSeriesCommand : ICommand<NumberingSeriesDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the document type (required, one of the numbered document types).
    /// </summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>
    /// Gets the fiscal year (required, 2000 to 2100); the type and the year are unique inside the tenant.
    /// </summary>
    public Optional<int?> FiscalYear { get; init; }

    /// <summary>
    /// Gets the prefix (letters, digits and ". _ / -", at most 20 characters); the default prefix of the type when omitted.
    /// </summary>
    public Optional<string?> Prefix { get; init; }

    /// <summary>
    /// Gets the padding (1 to 10, 4 when omitted).
    /// </summary>
    public Optional<int?> Padding { get; init; }

    /// <summary>
    /// Gets the number the series hands out first (1 to 999999999, 1 when omitted).
    /// </summary>
    public Optional<int?> NextNumber { get; init; }
}
