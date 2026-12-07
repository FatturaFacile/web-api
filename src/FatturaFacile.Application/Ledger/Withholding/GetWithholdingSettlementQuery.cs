// <copyright file="GetWithholdingSettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Withholding;

/// <summary>
/// Gets a withholding settlement with its lines (Laravel "WithholdingSettlementController@show").
/// </summary>
/// <param name="Id">The settlement identifier.</param>
public sealed record GetWithholdingSettlementQuery(Guid Id) : IQuery<WithholdingSettlementDto>;
