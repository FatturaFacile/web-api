// <copyright file="GenerateRosterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>
/// Creates a draft roster, either from a rotation pattern (5x2, 6x6) laid over a team and a set of shift templates, or as a copy of
/// a previous period. The shifts are stored with their findings, blocking ones included: the planner fixes them in the matrix.
/// </summary>
public sealed record GenerateRosterCommand : ICommand<RosterGenerationResultDto>, ITransactionalRequest
{
    /// <summary>Gets the location or department.</summary>
    public Guid? LocationOrDepartmentId { get; init; }

    /// <summary>Gets the production line.</summary>
    public Guid? ProductionLineId { get; init; }

    /// <summary>Gets the length of the period (weekly or monthly).</summary>
    public string? PeriodType { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>Gets the labour-law regime; the country of the company when null.</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the rotation pattern; required without a period to copy.</summary>
    public string? Pattern { get; init; }

    /// <summary>Gets the team the pattern rotates.</summary>
    public IReadOnlyList<Guid?>? EmployeeIds { get; init; }

    /// <summary>Gets the templates the pattern rotates through.</summary>
    public IReadOnlyList<Guid?>? ShiftTemplateIds { get; init; }

    /// <summary>Gets the period to copy.</summary>
    public Guid? SourcePeriodId { get; init; }

    /// <summary>Gets the open shifts to add per working day: template identifier to number of shifts.</summary>
    public IReadOnlyDictionary<string, decimal>? OpenSlots { get; init; }
}
