// <copyright file="GetCustomsDossierProfitabilityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Computes the profitability of a dossier; only for finance and the customs desk.</summary>
/// <param name="Id">The dossier.</param>
public sealed record GetCustomsDossierProfitabilityQuery(Guid Id) : IRequest<CustomsDossierProfitabilityDto>;
