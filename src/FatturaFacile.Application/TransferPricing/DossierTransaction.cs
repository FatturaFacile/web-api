// <copyright file="DossierTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An intercompany transaction of the country file.</summary>
/// <param name="AgreementId">The agreement.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="Title">The title.</param>
/// <param name="ServiceCategory">The service category.</param>
/// <param name="TpMethod">The method.</param>
/// <param name="JurisdictionAxis">The axis.</param>
/// <param name="MarkupPercentage">The contractual mark-up.</param>
/// <param name="RechargeAmount">The recharged amount.</param>
/// <param name="Currency">The currency.</param>
public sealed record DossierTransaction(
    Guid AgreementId,
    string ContractCode,
    string Title,
    string ServiceCategory,
    string TpMethod,
    string JurisdictionAxis,
    string MarkupPercentage,
    string RechargeAmount,
    string Currency);
