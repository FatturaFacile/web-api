// <copyright file="CalendarSyncResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>A binding after a run, with its report.</summary>
/// <param name="Binding">The binding.</param>
/// <param name="Report">The report.</param>
public sealed record CalendarSyncResultDto(CalendarBindingDto Binding, CalendarSyncReportDto Report);
