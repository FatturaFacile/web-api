// <copyright file="TreeNodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.CashPools;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>A participant in the tree of a pool, with its balances and its safe harbour badge.</summary>
public sealed record TreeNodeDto
{
    /// <summary>Gets the participant.</summary>
    public Guid ParticipantId { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid CompanyId { get; init; }

    /// <summary>Gets the legal name of the company.</summary>
    public string? CompanyName { get; init; }

    /// <summary>Gets the jurisdiction of the participant.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the bank account of the participant.</summary>
    public Guid BankAccountId { get; init; }

    /// <summary>Gets the IBAN of the account.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the name of the bank.</summary>
    public string? BankName { get; init; }

    /// <summary>Gets the balance of the account.</summary>
    public decimal Balance { get; init; }

    /// <summary>Gets the balance of the intercompany current account.</summary>
    public decimal IntercompanyBalance { get; init; }

    /// <summary>Gets the lower limit of the band.</summary>
    public decimal? TargetFloor { get; init; }

    /// <summary>Gets the upper limit of the band.</summary>
    public decimal? TargetCeiling { get; init; }

    /// <summary>Gets a value indicating whether the participant takes part in the sweeps.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the safe harbour status of the participant.</summary>
    public ParticipantComplianceDto SafeHarbour { get; init; } = new();
}
