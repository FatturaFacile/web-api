// <copyright file="PublicMaintenanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The announced maintenance.</summary>
/// <param name="Active">Running now.</param>
/// <param name="Upcoming">Starting within 30 days.</param>
public sealed record PublicMaintenanceDto(IReadOnlyList<MaintenanceWindowDto> Active, IReadOnlyList<MaintenanceWindowDto> Upcoming);
