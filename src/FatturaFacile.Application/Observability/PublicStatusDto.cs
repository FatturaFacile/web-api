// <copyright file="PublicStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The public platform status.</summary>
/// <param name="OverallStatus">The worst component status.</param>
/// <param name="Components">The components.</param>
/// <param name="Incidents">The published incidents.</param>
/// <param name="Maintenance">The maintenance.</param>
/// <param name="GeneratedAt">When the page was built (UTC).</param>
public sealed record PublicStatusDto(string OverallStatus, IReadOnlyList<PublicComponentDto> Components, PublicIncidentsDto Incidents, PublicMaintenanceDto Maintenance, DateTime GeneratedAt);
