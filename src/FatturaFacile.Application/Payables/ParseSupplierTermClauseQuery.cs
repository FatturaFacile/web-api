// <copyright file="ParseSupplierTermClauseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Reads the cash-discount terms of a payment clause without saving anything ("POST .../supplier-terms/parse").
/// </summary>
public sealed record ParseSupplierTermClauseQuery : IQuery<SupplierTermClauseDto>
{
    /// <summary>
    /// Gets the text of the payment clause.
    /// </summary>
    public Optional<string?> Clause { get; init; }
}
