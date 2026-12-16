// <copyright file="ActivateCashPoolResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The activated pool and the safe harbour status of its participants.</summary>
public sealed record ActivateCashPoolResultDto
{
    /// <summary>Gets the pool.</summary>
    public required CashPoolDto Pool { get; init; }

    /// <summary>Gets the safe harbour status of every participant, by participant.</summary>
    public required IReadOnlyDictionary<string, ParticipantComplianceDto> Compliance { get; init; }
}
