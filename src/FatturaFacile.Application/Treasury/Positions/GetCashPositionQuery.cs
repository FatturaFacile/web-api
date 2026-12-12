// <copyright file="GetCashPositionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// Shows the cash of the bank accounts and the cash registers ("GET /api/v1/treasury/positions/cash").
/// </summary>
public sealed record GetCashPositionQuery : IQuery<CashPositionDto>;
