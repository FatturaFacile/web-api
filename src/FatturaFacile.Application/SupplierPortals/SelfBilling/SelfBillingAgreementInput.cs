// <copyright file="SelfBillingAgreementInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The content of an agreement.</summary>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="AgreementNumber">The agreement number.</param>
/// <param name="FiscalRegime">The fiscal regime.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="SourceType">The source type.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="EffectiveFrom">The effective from.</param>
/// <param name="EffectiveTo">The effective to.</param>
/// <param name="SeriesPrefix">The series prefix.</param>
/// <param name="SeriesStartNumber">The series start number.</param>
/// <param name="SeriesYearlyReset">The series yearly reset.</param>
/// <param name="SeriesPadding">The series padding.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DocumentLanguage">The document language.</param>
/// <param name="SupplierFiscalRegime">The supplier fiscal regime.</param>
/// <param name="DefaultVatRate">The default vat rate.</param>
/// <param name="DefaultVatNature">The default vat nature.</param>
/// <param name="VatLegalReference">The vat legal reference.</param>
/// <param name="PaymentTermsDays">The payment terms days.</param>
/// <param name="PaymentTermsCode">The payment terms code.</param>
/// <param name="Notes">The notes.</param>
public sealed record SelfBillingAgreementInput(Guid? SupplierId, string? AgreementNumber, string? FiscalRegime, string? DocumentType, string? SourceType, string? Frequency, DateOnly? EffectiveFrom, DateOnly? EffectiveTo, string? SeriesPrefix, int? SeriesStartNumber, bool? SeriesYearlyReset, int? SeriesPadding, string? Currency, string? DocumentLanguage, string? SupplierFiscalRegime, decimal? DefaultVatRate, string? DefaultVatNature, string? VatLegalReference, int? PaymentTermsDays, string? PaymentTermsCode, string? Notes);
