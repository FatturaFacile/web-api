// <copyright file="GetBeekeepingDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The overview figures of the module.
/// </summary>
public sealed record GetBeekeepingDashboardQuery : IQuery<BeekeepingDashboardDto>;
