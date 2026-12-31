// <copyright file="GetCustomsDossierMonthlySummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Sums up the dossiers a customer opened in a month.</summary>
/// <param name="ContactId">The customer.</param>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
public sealed record GetCustomsDossierMonthlySummaryQuery(Guid? ContactId, int? Year, int? Month) : IRequest<CustomsMonthlySummaryDto>;
