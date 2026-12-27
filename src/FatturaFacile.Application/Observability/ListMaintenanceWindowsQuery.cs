// <copyright file="ListMaintenanceWindowsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>The latest maintenance windows.</summary>
public sealed record ListMaintenanceWindowsQuery : IRequest<IReadOnlyList<MaintenanceWindowDto>>;
