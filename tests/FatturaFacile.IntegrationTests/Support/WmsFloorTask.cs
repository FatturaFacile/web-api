// <copyright file="WmsFloorTask.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A WMS task to seed.
/// </summary>
/// <param name="Reference">The reference.</param>
/// <param name="Priority">The priority.</param>
/// <param name="Type">The task type.</param>
/// <param name="Status">The task status.</param>
/// <param name="DueAt">When the task is due.</param>
/// <param name="AssignedTo">The operator the task is assigned to.</param>
public sealed record WmsFloorTask(
    string Reference,
    int Priority = 50,
    string Type = WmsTaskTypes.Pick,
    string Status = WmsTaskStatuses.Open,
    DateTime? DueAt = null,
    Guid? AssignedTo = null);
