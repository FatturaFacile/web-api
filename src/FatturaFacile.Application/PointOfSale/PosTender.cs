// <copyright file="PosTender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A payment as settled.</summary>
/// <param name="TenderType">The tender.</param>
/// <param name="Amount">The value applied.</param>
/// <param name="CashTendered">The cash handed over.</param>
/// <param name="ChangeGiven">The change.</param>
/// <param name="Input">The payment sent by the till.</param>
public sealed record PosTender(string TenderType, decimal Amount, decimal? CashTendered, decimal? ChangeGiven, PosPaymentInput Input);
