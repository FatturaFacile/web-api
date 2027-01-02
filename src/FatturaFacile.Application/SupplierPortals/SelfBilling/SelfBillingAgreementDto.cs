// <copyright file="SelfBillingAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>An agreement as the buyer sees it.</summary>
/// <param name="Id">The id.</param>
/// <param name="AgreementNumber">The agreement number.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="Status">The status.</param>
/// <param name="FiscalRegime">The fiscal regime.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="SourceType">The source type.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="EffectiveFrom">The effective from.</param>
/// <param name="EffectiveTo">The effective to.</param>
/// <param name="Series">The series.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DocumentLanguage">The document language.</param>
/// <param name="SupplierFiscalRegime">The supplier fiscal regime.</param>
/// <param name="DefaultVatRate">The default vat rate.</param>
/// <param name="DefaultVatNature">The default vat nature.</param>
/// <param name="VatLegalReference">The vat legal reference.</param>
/// <param name="PaymentTermsDays">The payment terms days.</param>
/// <param name="PaymentTermsCode">The payment terms code.</param>
/// <param name="Acceptance">The acceptance.</param>
/// <param name="CreatedBy">The created by.</param>
/// <param name="SubmittedBy">The submitted by.</param>
/// <param name="SubmittedAt">The submitted at.</param>
/// <param name="DecidedBy">The decided by.</param>
/// <param name="DecidedAt">The decided at.</param>
/// <param name="StatusReason">The status reason.</param>
/// <param name="LastPeriodTo">The last period to.</param>
/// <param name="NextRunOn">The next run on.</param>
/// <param name="LastRunAt">The last run at.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The created at.</param>
/// <param name="UpdatedAt">The updated at.</param>
public sealed record SelfBillingAgreementDto(Guid Id, string AgreementNumber, Guid SupplierId, string? SupplierName, string Status, string FiscalRegime, string? DocumentType, string SourceType, string Frequency, DateOnly EffectiveFrom, DateOnly? EffectiveTo, SelfBillingSeriesDto Series, string Currency, string? DocumentLanguage, string? SupplierFiscalRegime, string? DefaultVatRate, string? DefaultVatNature, string? VatLegalReference, int PaymentTermsDays, string? PaymentTermsCode, SelfBillingAcceptanceDto Acceptance, Guid? CreatedBy, Guid? SubmittedBy, DateTime? SubmittedAt, Guid? DecidedBy, DateTime? DecidedAt, string? StatusReason, DateOnly? LastPeriodTo, DateOnly? NextRunOn, DateTime? LastRunAt, string? Notes, DateTime? CreatedAt, DateTime? UpdatedAt);
