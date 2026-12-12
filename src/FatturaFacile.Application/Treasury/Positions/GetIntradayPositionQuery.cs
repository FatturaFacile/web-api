// <copyright file="GetIntradayPositionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// Shows the cash of the active bank accounts right now ("GET /api/v1/treasury/positions/intraday").
/// </summary>
/// <param name="CompanyId">The company filter, echoed (the bank accounts belong to the company of the session).</param>
/// <param name="Currency">The currency to keep, as sent.</param>
public sealed record GetIntradayPositionQuery(string? CompanyId, string? Currency) : IQuery<IntradayPositionDto>;
