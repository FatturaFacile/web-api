// <copyright file="RenewEffectCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Renews a bill in whole or in part, with the deferral interest.</summary>
public sealed record RenewEffectCommand : ICommand<RenewalResultDto>, ITransactionalRequest
{
    /// <summary>Gets the effect.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the new due date.</summary>
    public Optional<DateOnly?> NewDueDate { get; init; }

    /// <summary>Gets the number of the new instrument.</summary>
    public Optional<string?> NewEffectNumber { get; init; }

    /// <summary>Gets the yearly deferral interest rate.</summary>
    public Optional<decimal?> InterestRatePercentage { get; init; }

    /// <summary>Gets the days of deferral (from the old to the new due date by default).</summary>
    public Optional<int?> DeferralDays { get; init; }

    /// <summary>Gets the payment on account.</summary>
    public Optional<decimal?> PartialPaymentAmount { get; init; }

    /// <summary>Gets the company bank account of the payment on account.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the stamp duty declared on the new instrument.</summary>
    public Optional<decimal?> StampDutyDeclared { get; init; }

    /// <summary>Gets the day of the renewal (today by default).</summary>
    public Optional<DateOnly?> RenewedAt { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
