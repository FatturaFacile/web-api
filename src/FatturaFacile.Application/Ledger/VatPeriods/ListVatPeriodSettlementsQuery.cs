// <copyright file="ListVatPeriodSettlementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Lists the VAT period settlements, latest period first (Laravel "VatPeriodSettlementController@index").
/// </summary>
public sealed record ListVatPeriodSettlementsQuery : IQuery<IReadOnlyList<VatPeriodSettlementDto>>;
