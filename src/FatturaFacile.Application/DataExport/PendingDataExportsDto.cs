// <copyright file="PendingDataExportsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataExport;

/// <summary>The work of the worker in one tenant.</summary>
/// <param name="ScheduleIds">The due schedules.</param>
/// <param name="JobIds">The queued exports.</param>
public sealed record PendingDataExportsDto(IReadOnlyList<Guid> ScheduleIds, IReadOnlyList<Guid> JobIds);
