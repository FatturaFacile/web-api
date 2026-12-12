// <copyright file="DiscountListRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The body of a list, of its simulation and of a cheque deposit.</summary>
public sealed record DiscountListRequest
{
    /// <summary>Gets the list type; not read by the cheque deposit.</summary>
    public Optional<string?> ListType { get; init; }

    /// <summary>Gets the bank account.</summary>
    public Optional<Guid?> CompanyBankAccountId { get; init; }

    /// <summary>Gets the effects.</summary>
    public Optional<IReadOnlyList<string>?> EffectIds { get; init; }

    /// <summary>Gets the presentation date, today when missing.</summary>
    public Optional<DateOnly?> PresentationDate { get; init; }

    /// <summary>Gets the yearly discount rate.</summary>
    public Optional<decimal?> DiscountRatePercentage { get; init; }

    /// <summary>Gets the advance of an SBF list, 80 when missing.</summary>
    public Optional<decimal?> AdvancePercentage { get; init; }

    /// <summary>Gets the value days.</summary>
    public Optional<int?> ValueDays { get; init; }

    /// <summary>Gets the commission percentage.</summary>
    public Optional<decimal?> CommissionPercentage { get; init; }

    /// <summary>Gets the fixed commission per effect.</summary>
    public Optional<decimal?> CommissionFixedPerEffect { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
