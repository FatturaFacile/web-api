// <copyright file="BulkUpdatePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>A checked bulk update.</summary>
/// <param name="Entity">The entity.</param>
/// <param name="Changes">The changes.</param>
/// <param name="Records">The selected records.</param>
public sealed record BulkUpdatePlan(BulkEntityDefinition Entity, IReadOnlyList<BulkPlannedChange> Changes, IReadOnlyList<BulkRecord> Records);
