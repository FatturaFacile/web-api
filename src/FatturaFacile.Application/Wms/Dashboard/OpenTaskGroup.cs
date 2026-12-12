// <copyright file="OpenTaskGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The open WMS tasks of one status and one type.
/// </summary>
/// <param name="Status">The task status.</param>
/// <param name="TaskType">The task type.</param>
/// <param name="Total">The tasks.</param>
public sealed record OpenTaskGroup(string Status, string TaskType, int Total);
