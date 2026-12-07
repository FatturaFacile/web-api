// <copyright file="GetVatPeriodSettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// Gets a VAT period settlement with its calculation (Laravel "VatPeriodSettlementController@show").
/// </summary>
/// <param name="Id">The period settlement identifier.</param>
public sealed record GetVatPeriodSettlementQuery(Guid Id) : IQuery<VatPeriodSettlementDto>;
