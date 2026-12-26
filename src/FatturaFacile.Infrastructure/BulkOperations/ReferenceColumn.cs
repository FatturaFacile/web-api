// <copyright file="ReferenceColumn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.BulkOperations;

/// <summary>A property that may hold the id of a record.</summary>
/// <param name="Property">The property name.</param>
/// <param name="Nullable">Whether the property is nullable.</param>
/// <param name="TenantNullable">Whether the type has a tenant, and if that tenant is nullable; null without tenant.</param>
/// <param name="TenantId">The tenant whose rows are touched.</param>
/// <param name="PointsAtOwnType">Whether the property belongs to the referenced type.</param>
public sealed record ReferenceColumn(string Property, bool Nullable, bool? TenantNullable, Guid TenantId, bool PointsAtOwnType);
