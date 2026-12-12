// <copyright file="RegisterReturnCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Registers the recall, the unpaid return or the protest of an effect.</summary>
public sealed record RegisterReturnCommand : ICommand<DossierDto>, ITransactionalRequest
{
    /// <summary>Gets the effect.</summary>
    public Guid EffectId { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the day of the event (today by default).</summary>
    public Optional<DateOnly?> EventDate { get; init; }

    /// <summary>Gets the reason code.</summary>
    public Optional<string?> ReasonCode { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the notary.</summary>
    public Optional<string?> NotaryName { get; init; }

    /// <summary>Gets the bank fees.</summary>
    public Optional<decimal?> BankFeesAmount { get; init; }

    /// <summary>Gets the protest fees.</summary>
    public Optional<decimal?> ProtestFeesAmount { get; init; }

    /// <summary>Gets the default interest.</summary>
    public Optional<decimal?> DefaultInterestAmount { get; init; }

    /// <summary>Gets the company bank account the fees were debited to.</summary>
    public Optional<Guid?> BankAccountId { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
