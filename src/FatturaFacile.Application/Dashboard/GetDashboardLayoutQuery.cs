// <copyright file="GetDashboardLayoutQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Dashboard;

/// <summary>
/// Gets the layout the current user saved, or the factory layout.
/// </summary>
public sealed record GetDashboardLayoutQuery : IQuery<DashboardLayoutDto>;
