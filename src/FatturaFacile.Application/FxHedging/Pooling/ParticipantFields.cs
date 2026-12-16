// <copyright file="ParticipantFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The fields of a participant of a cash pool, as sent; the ones that are not sent keep their value when a participant is changed.</summary>
public abstract record ParticipantFields
{
    /// <summary>Gets the subsidiary; sent when a participant is added, prohibited when it is changed.</summary>
    public Optional<Guid?> SubsidiaryCompanyId { get; init; }

    /// <summary>Gets the bank account of the subsidiary; sent when a participant is added, prohibited when it is changed.</summary>
    public Optional<Guid?> SubsidiaryBankAccountId { get; init; }

    /// <summary>Gets the ledger account of the intercompany current account.</summary>
    public Optional<Guid?> IntercompanyCurrentAccountId { get; init; }

    /// <summary>Gets the jurisdiction (two letters); the country of the subsidiary when it is left out.</summary>
    public Optional<string?> Jurisdiction { get; init; }

    /// <summary>Gets the lower limit of the balance band of a target balancing pool.</summary>
    public Optional<decimal?> TargetFloor { get; init; }

    /// <summary>Gets the upper limit of the balance band of a target balancing pool.</summary>
    public Optional<decimal?> TargetCeiling { get; init; }

    /// <summary>Gets a value indicating whether the participant takes part in the sweeps.</summary>
    public Optional<bool?> IsActive { get; init; }
}
