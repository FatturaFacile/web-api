// <copyright file="RecentDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A dashboard changed lately.</summary>
/// <param name="Id">The dashboard.</param>
/// <param name="Name">The name.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record RecentDashboardDto(Guid Id, string Name, DateTime? UpdatedAt);
