// <copyright file="GetDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The figures of the command center; refreshes the traffic lights first.
/// </summary>
public sealed record GetDashboardQuery : ICommand<DashboardDto>;
