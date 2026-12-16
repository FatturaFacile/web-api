// <copyright file="ParticipantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>A participant of a cash pool.</summary>
public sealed record ParticipantDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the pool.</summary>
    public Guid PoolId { get; init; }

    /// <summary>Gets the subsidiary company.</summary>
    public Guid SubsidiaryCompanyId { get; init; }

    /// <summary>Gets the bank account of the subsidiary.</summary>
    public Guid SubsidiaryBankAccountId { get; init; }

    /// <summary>Gets the ledger account of the intercompany current account.</summary>
    public Guid? IntercompanyCurrentAccountId { get; init; }

    /// <summary>Gets the jurisdiction of the subsidiary.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the lower bound of the target band.</summary>
    public decimal? TargetFloor { get; init; }

    /// <summary>Gets the upper bound of the target band.</summary>
    public decimal? TargetCeiling { get; init; }

    /// <summary>Gets a value indicating whether the participant takes part in the sweeps.</summary>
    public bool IsActive { get; init; }
}
