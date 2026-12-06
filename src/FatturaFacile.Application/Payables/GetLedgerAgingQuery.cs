// <copyright file="GetLedgerAgingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Gets the payables aging of the supplier ledger, with the detail lines unless "detail" is off.
/// </summary>
/// <param name="Filter">The raw query string.</param>
public sealed record GetLedgerAgingQuery(PayablesAgingFilter Filter) : IQuery<LedgerAgingDto>;
