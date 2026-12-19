// <copyright file="RosterPeerShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>An upcoming shift of a colleague that could be received in exchange.</summary>
public sealed record RosterPeerShiftDto
{
    /// <summary>Gets the identifier of the shift.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the local day.</summary>
    public DateOnly ShiftDate { get; init; }

    /// <summary>Gets the code of the template.</summary>
    public string? TemplateCode { get; init; }

    /// <summary>Gets the start (UTC).</summary>
    public DateTime StartAt { get; init; }

    /// <summary>Gets the end (UTC).</summary>
    public DateTime EndAt { get; init; }
}
