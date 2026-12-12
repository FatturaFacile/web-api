// <copyright file="GetPortfolioDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Dashboard;

/// <summary>The dashboard of the portfolio.</summary>
public sealed record GetPortfolioDashboardQuery : IQuery<PortfolioDashboardDto>;
