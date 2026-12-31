// <copyright file="DataExportScheduleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>A recurring export.</summary>
public sealed record DataExportScheduleDto
{
    /// <summary>Gets the identifier.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the dataset.</summary>
    public required string Dataset { get; init; }

    /// <summary>Gets the frequency.</summary>
    public required string Frequency { get; init; }

    /// <summary>Gets the period.</summary>
    public required string Period { get; init; }

    /// <summary>Gets a value indicating whether it runs.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the next day it runs.</summary>
    public DateOnly NextRunOn { get; init; }

    /// <summary>Gets when it last ran.</summary>
    public DateTime? LastRunAt { get; init; }
}
