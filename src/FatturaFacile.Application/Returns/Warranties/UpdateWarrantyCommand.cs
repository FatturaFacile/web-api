// <copyright file="UpdateWarrantyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Changes the period and the coverage of an active warranty ("PUT /api/v1/returns/warranties/{id}"). The product, the customer
/// and the unit are fixed: a wrong warranty is voided and registered again.
/// </summary>
public sealed record UpdateWarrantyCommand : ICommand<WarrantyDto>, ITransactionalRequest
{
    /// <summary>Gets the warranty.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the first day of the warranty.</summary>
    public Optional<DateOnly?> StartsOn { get; init; }

    /// <summary>Gets the last day of the warranty.</summary>
    public Optional<DateOnly?> EndsOn { get; init; }

    /// <summary>Gets what the warranty covers (full, parts, labor or limited).</summary>
    public Optional<string?> CoverageType { get; init; }

    /// <summary>Gets the terms of the coverage (at most 2000 characters).</summary>
    public Optional<string?> CoverageTerms { get; init; }
}
