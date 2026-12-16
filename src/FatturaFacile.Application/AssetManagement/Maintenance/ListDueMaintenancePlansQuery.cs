// <copyright file="ListDueMaintenancePlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Lists the plans due by a date.</summary>
/// <param name="AsOf">The date (yyyy-MM-dd); today when empty.</param>
public sealed record ListDueMaintenancePlansQuery(string? AsOf) : IQuery<IReadOnlyList<MaintenancePlanDto>>;
