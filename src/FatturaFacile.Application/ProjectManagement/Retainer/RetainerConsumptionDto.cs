// <copyright file="RetainerConsumptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>What a consumption run burned against the retainer.</summary>
public sealed record RetainerConsumptionDto
{
    /// <summary>Gets the hours burned.</summary>
    public decimal ConsumedHours { get; init; }

    /// <summary>Gets the amount burned.</summary>
    public decimal ConsumedAmount { get; init; }

    /// <summary>Gets the time entries burned.</summary>
    public IReadOnlyList<Guid> TimesheetIds { get; init; } = [];
}
