// <copyright file="GetDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>One dashboard with its widgets.</summary>
/// <param name="Id">The dashboard.</param>
public sealed record GetDashboardQuery(Guid Id) : IQuery<DashboardDto>;
