// <copyright file="CalendarSyncReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>What a synchronisation run did.</summary>
public sealed record CalendarSyncReportDto
{
    /// <summary>Gets or sets the events written.</summary>
    public int Pushed { get; set; }

    /// <summary>Gets or sets the events removed.</summary>
    public int Removed { get; set; }

    /// <summary>Gets or sets the changes of the calendar applied to the ERP; none of the published records accepts changes.</summary>
    public int Pulled { get; set; }

    /// <summary>Gets or sets the echoes of own writes.</summary>
    public int Echoes { get; set; }

    /// <summary>Gets or sets the events that failed.</summary>
    public int Failed { get; set; }

    /// <summary>Gets or sets the first failure.</summary>
    public string? Error { get; set; }
}
