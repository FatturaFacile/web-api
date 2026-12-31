// <copyright file="DossierInvoiceRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A row of the supporting invoice schedule.</summary>
/// <param name="RunId">The run.</param>
/// <param name="AgreementId">The agreement.</param>
/// <param name="ContractCode">The contract code.</param>
/// <param name="RecipientTenantId">The recipient.</param>
/// <param name="InvoiceNumber">The invoice.</param>
/// <param name="NetAmount">The net amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
public sealed record DossierInvoiceRow(
    Guid RunId,
    Guid AgreementId,
    string ContractCode,
    Guid RecipientTenantId,
    string? InvoiceNumber,
    string NetAmount,
    string Currency,
    string Status);
