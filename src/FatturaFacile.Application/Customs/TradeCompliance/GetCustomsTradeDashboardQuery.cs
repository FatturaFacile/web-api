// <copyright file="GetCustomsTradeDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.TradeCompliance;

/// <summary>Gets the foreign trade dashboard.</summary>
public sealed record GetCustomsTradeDashboardQuery : IRequest<CustomsTradeDashboardDto>;
