// <copyright file="SwissVatLedgerFlow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The source movements of a period.
/// </summary>
/// <param name="Sales">The sales lines.</param>
/// <param name="Purchases">The purchase lines.</param>
public sealed record SwissVatLedgerFlow(
    IReadOnlyList<SwissVatSaleLineInput> Sales,
    IReadOnlyList<SwissVatPurchaseLineInput> Purchases);
