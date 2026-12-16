// <copyright file="CashPoolDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>A cash pool with its participants.</summary>
public sealed record CashPoolDetailDto
{
    /// <summary>Gets the pool.</summary>
    public required CashPoolDto Pool { get; init; }

    /// <summary>Gets the participants.</summary>
    public required IReadOnlyList<ParticipantDto> Participants { get; init; }
}
