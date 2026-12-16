// <copyright file="ParticipantComplianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The safe harbour status of a participant.</summary>
public sealed record ParticipantComplianceDto
{
    /// <summary>Gets the worst status of the two legs.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the verdict of the lending leg.</summary>
    public SafeHarbourVerdictDto? Lending { get; init; }

    /// <summary>Gets the verdict of the borrowing leg.</summary>
    public SafeHarbourVerdictDto? Borrowing { get; init; }
}
