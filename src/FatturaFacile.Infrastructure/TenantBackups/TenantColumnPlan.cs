// <copyright file="TenantColumnPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// One column of a table of a tenant backup.
/// </summary>
/// <param name="Name">The column name.</param>
/// <param name="StoreType">The type of the column in the database.</param>
public sealed record TenantColumnPlan(string Name, string StoreType);
