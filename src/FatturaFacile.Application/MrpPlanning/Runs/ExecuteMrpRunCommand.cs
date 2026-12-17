// <copyright file="ExecuteMrpRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.MrpPlanning.Common;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>Executes a run.</summary>
public sealed record ExecuteMrpRunCommand : ICommand<MrpRunDto>
{
    /// <summary>Gets the run mode.</summary>
    public string? RunMode { get; init; }

    /// <summary>Gets the horizon in days.</summary>
    public int? PlanningHorizonDays { get; init; }

    /// <summary>Gets the capacity mode.</summary>
    public string? CapacitySchedulingMode { get; init; }

    /// <summary>Gets the scheduling direction.</summary>
    public string? SchedulingDirection { get; init; }

    /// <summary>Gets a value indicating whether customs days apply.</summary>
    public bool IncludeCrossBorderCustomsLeadTime { get; init; }

    /// <summary>Gets a value indicating whether supplier shutdowns apply.</summary>
    public bool ApplySupplierShutdownCalendars { get; init; }
}
