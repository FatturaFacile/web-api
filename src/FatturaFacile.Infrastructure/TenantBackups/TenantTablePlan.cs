// <copyright file="TenantTablePlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// How one table takes part in a tenant backup.
/// </summary>
/// <param name="Name">The table name.</param>
/// <param name="QualifiedName">The quoted name, with the schema when there is one.</param>
/// <param name="Columns">The columns that are exported and restored.</param>
/// <param name="TenantColumn">The tenant column of a table that belongs to the tenant directly; <see langword="null"/> for a child table.</param>
/// <param name="Predicate">The SQL condition (parameter "@tenant") that selects the rows of the tenant.</param>
/// <param name="SelfReference">The self-referencing foreign key of the table, when it has one.</param>
public sealed record TenantTablePlan(
    string Name,
    string QualifiedName,
    IReadOnlyList<TenantColumnPlan> Columns,
    string? TenantColumn,
    string Predicate,
    TenantSelfReference? SelfReference);
