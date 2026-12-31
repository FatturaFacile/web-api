// <copyright file="GetDashboardKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Reads the figures of the tenant.</summary>
public sealed record GetDashboardKpisQuery : IRequest<DashboardKpisDto>;
