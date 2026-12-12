// <copyright file="RmaSettlementLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// The financial decision on one line of a return.
/// </summary>
public sealed record RmaSettlementLineInput
{
    /// <summary>Gets the line of the return.</summary>
    public Optional<Guid?> LineId { get; init; }

    /// <summary>Gets the financial resolution.</summary>
    public Optional<string?> FinancialResolution { get; init; }

    /// <summary>Gets the restocking fee, in percent.</summary>
    public Optional<decimal?> RestockingFeePercent { get; init; }

    /// <summary>Gets the product shipped as a replacement.</summary>
    public Optional<Guid?> ReplacementProductId { get; init; }
}
