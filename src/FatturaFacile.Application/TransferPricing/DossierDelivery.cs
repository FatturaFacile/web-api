// <copyright file="DossierDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The proof that a service was delivered: the costs behind it.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="CostEntries">The number of ledger entries.</param>
/// <param name="CostSources">The origins of the entries.</param>
/// <param name="PeriodStart">The first posting date.</param>
/// <param name="PeriodEnd">The last posting date.</param>
/// <param name="TotalCosts">The costs attributed to the agreement.</param>
public sealed record DossierDelivery(
    Guid AgreementId,
    string ContractCode,
    int CostEntries,
    IReadOnlyList<string> CostSources,
    DateOnly? PeriodStart,
    DateOnly? PeriodEnd,
    string TotalCosts);
