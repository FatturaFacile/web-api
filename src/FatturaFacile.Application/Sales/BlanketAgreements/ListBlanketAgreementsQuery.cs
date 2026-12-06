// <copyright file="ListBlanketAgreementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Lists the blanket agreements, the ones starting latest first ("GET /api/v1/blanket-agreements").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
/// <param name="ContactId">Restricts the agreements to a customer.</param>
/// <param name="Status">The exact status filter.</param>
/// <param name="ExpiringWithinDays">Restricts the list to active agreements ending within that many days, as sent (validated
/// by <see cref="ListBlanketAgreementsQueryValidator"/>).</param>
public sealed record ListBlanketAgreementsQuery(GridRequest Grid, Guid? ContactId = null, string? Status = null, string? ExpiringWithinDays = null)
    : IQuery<GridResult<BlanketAgreementDto>>;
