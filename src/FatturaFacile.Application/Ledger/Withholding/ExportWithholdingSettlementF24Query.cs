// <copyright file="ExportWithholdingSettlementF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Gets the F24 payment data of a withholding settlement (Laravel "WithholdingSettlementController@f24").
/// </summary>
/// <param name="Id">The settlement identifier.</param>
public sealed record ExportWithholdingSettlementF24Query(Guid Id) : IQuery<WithholdingSettlementF24Dto>;
