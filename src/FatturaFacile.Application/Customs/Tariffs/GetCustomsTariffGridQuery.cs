// <copyright file="GetCustomsTariffGridQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Shows a tariff grid with its rates.</summary>
/// <param name="Id">The grid.</param>
public sealed record GetCustomsTariffGridQuery(Guid Id) : IRequest<CustomsTariffGridDto>;
