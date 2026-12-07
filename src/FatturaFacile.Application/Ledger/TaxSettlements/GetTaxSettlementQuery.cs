// <copyright file="GetTaxSettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Gets a VAT settlement (Laravel "TaxSettlementController@show").
/// </summary>
/// <param name="Id">The settlement identifier.</param>
public sealed record GetTaxSettlementQuery(Guid Id) : IQuery<VatSettlementDto>;
