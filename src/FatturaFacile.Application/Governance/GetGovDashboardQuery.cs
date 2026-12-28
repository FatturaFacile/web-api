// <copyright file="GetGovDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Governance;

/// <summary>The figures of governance.</summary>
/// <param name="Basis">"residual" (default: the residual score where assessed) or "inherent".</param>
public sealed record GetGovDashboardQuery(string? Basis)
    : IRequest<GovDashboardDto>;
