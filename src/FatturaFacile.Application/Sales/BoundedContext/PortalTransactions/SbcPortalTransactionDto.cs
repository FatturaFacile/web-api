// <copyright file="SbcPortalTransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.PortalTransactions;

/// <summary>
/// A portal transaction, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="DossierId">The dossier identifier.</param>
/// <param name="DdtInvoiceId">The DDT invoice identifier.</param>
/// <param name="TransactionCode">The transaction code.</param>
/// <param name="TransactionType">The transaction type.</param>
/// <param name="PaymentProvider">The payment provider.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="OpenBalanceAfter">The open balance after.</param>
/// <param name="QrBillReference">The QR bill reference.</param>
/// <param name="PaymentReference">The payment reference.</param>
/// <param name="SupportSubject">The support subject.</param>
/// <param name="SupportStatus">The support status.</param>
/// <param name="SettledAt">The settled at.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcPortalTransactionDto(
    Guid Id,
    Guid? TenantId,
    Guid? DossierId,
    Guid? DdtInvoiceId,
    string TransactionCode,
    string TransactionType,
    string PaymentProvider,
    [property: FixedScaleDecimal(2)] decimal Amount,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal OpenBalanceAfter,
    string? QrBillReference,
    string? PaymentReference,
    string? SupportSubject,
    string? SupportStatus,
    DateTime? SettledAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
