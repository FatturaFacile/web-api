// <copyright file="OpenTasksDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The open WMS tasks of the dashboard.
/// </summary>
/// <param name="ByStatus">The open tasks per status.</param>
/// <param name="ByType">The open tasks per task type.</param>
/// <param name="Total">The open tasks.</param>
public sealed record OpenTasksDto(TaskStatusCountsDto ByStatus, TaskCountsDto ByType, int Total);
