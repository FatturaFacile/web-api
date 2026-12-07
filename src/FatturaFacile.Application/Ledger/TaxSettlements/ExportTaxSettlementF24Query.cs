// <copyright file="ExportTaxSettlementF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Gets the F24 payment data of a VAT settlement (Laravel "TaxSettlementController@f24").
/// </summary>
/// <param name="Id">The settlement identifier.</param>
public sealed record ExportTaxSettlementF24Query(Guid Id) : IQuery<TaxSettlementF24Dto>;
