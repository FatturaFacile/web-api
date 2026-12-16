// <copyright file="RemeasureLeaseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Measures an active lease again from a period start on.</summary>
public sealed record RemeasureLeaseCommand : ICommand<LeaseVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the lease.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the first day of the first month measured again.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the new payment.</summary>
    public Optional<decimal?> NewPaymentAmount { get; init; }

    /// <summary>Gets the remaining term in months.</summary>
    public Optional<int?> RemainingTermMonths { get; init; }

    /// <summary>Gets the revised discount rate.</summary>
    public Optional<decimal?> NewDiscountRatePercent { get; init; }

    /// <summary>Gets whether to post the journal; true when not sent.</summary>
    public Optional<bool?> PostJournal { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
