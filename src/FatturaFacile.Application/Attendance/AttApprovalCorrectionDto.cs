// <copyright file="AttApprovalCorrectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A pending correction request with the original punches of its day, for the side-by-side comparison.</summary>
public sealed record AttApprovalCorrectionDto
{
    /// <summary>Gets the request.</summary>
    public AttCorrectionDto Request { get; init; } = new();

    /// <summary>Gets the punches of the day.</summary>
    public IReadOnlyList<AttClockEventDto> OriginalEvents { get; init; } = [];
}
