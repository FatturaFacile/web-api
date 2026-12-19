// <copyright file="FrontierNoticeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The outcome of a teleworking threshold notice to a worker.</summary>
public sealed record FrontierNoticeDto
{
    /// <summary>Gets the notice, when one was recorded.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the level of the threshold: ok, warning, critical or breach.</summary>
    public string Level { get; init; } = FrontierTeleworkLevels.Ok;

    /// <summary>Gets the projected teleworking ratio in percent.</summary>
    public double ProjectedRatioPercent { get; init; }

    /// <summary>Gets a value indicating whether a notice was recorded: a worker below the warning level gets none.</summary>
    public bool Sent { get; init; }

    /// <summary>Gets the message of the sender.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the moment the notice was recorded.</summary>
    public DateTime? SentAt { get; init; }
}
