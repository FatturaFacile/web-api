// <copyright file="DossierReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The cost plus cost base reconciliation of an agreement.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="TotalCosts">The costs attributed to the agreement.</param>
/// <param name="ExcludedShareholder">The excluded shareholder costs.</param>
/// <param name="PassThrough">The costs recharged at cost.</param>
/// <param name="EligibleBase">The base of the mark-up.</param>
/// <param name="Markup">The mark-up.</param>
/// <param name="Recharge">The recharged amount.</param>
/// <param name="Driver">The allocation driver.</param>
/// <param name="DriverSharePct">The share of the driver.</param>
public sealed record DossierReconciliation(
    Guid AgreementId,
    string ContractCode,
    string TotalCosts,
    string ExcludedShareholder,
    string PassThrough,
    string EligibleBase,
    string Markup,
    string Recharge,
    string Driver,
    decimal DriverSharePct);
