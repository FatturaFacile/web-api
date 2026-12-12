// <copyright file="GetCashRegisterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Shows a cash register ("GET /api/v1/treasury/cash-registers/{id}").
/// </summary>
/// <param name="CashRegisterId">The cash register.</param>
public sealed record GetCashRegisterQuery(Guid CashRegisterId) : IQuery<CashRegisterDto>;
