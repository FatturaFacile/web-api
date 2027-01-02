// <copyright file="PortalSelfBillingDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>An issued document as its supplier sees it.</summary>
/// <param name="Id">The id.</param>
/// <param name="AgreementId">The agreement id.</param>
/// <param name="AgreementNumber">The agreement number.</param>
/// <param name="FiscalRegime">The fiscal regime.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="DocumentDate">The document date.</param>
/// <param name="PeriodFrom">The period from.</param>
/// <param name="PeriodTo">The period to.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DocumentLanguage">The document language.</param>
/// <param name="TotalNet">The total net.</param>
/// <param name="TotalTax">The total tax.</param>
/// <param name="TotalGross">The total gross.</param>
/// <param name="VatBreakdown">The vat breakdown.</param>
/// <param name="PaymentReference">The payment reference.</param>
/// <param name="PaymentDueDate">The payment due date.</param>
/// <param name="IssuedAt">The issued at.</param>
/// <param name="SdiStatus">The sdi status.</param>
/// <param name="Downloads">The downloads.</param>
/// <param name="Lines">The lines.</param>
public sealed record PortalSelfBillingDocumentDto(Guid Id, Guid AgreementId, string? AgreementNumber, string FiscalRegime, string? DocumentType, string? DocumentNumber, DateOnly? DocumentDate, DateOnly PeriodFrom, DateOnly PeriodTo, string Currency, string? DocumentLanguage, string TotalNet, string TotalTax, string TotalGross, IReadOnlyList<SelfBillingVatDto> VatBreakdown, string? PaymentReference, DateOnly? PaymentDueDate, DateTime? IssuedAt, string? SdiStatus, PortalSelfBillingDownloadsDto Downloads, IReadOnlyList<PortalSelfBillingLineDto>? Lines);
