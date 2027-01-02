// <copyright file="PortalSelfBillingAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>An agreement as its supplier sees it: never the internal approval trail or notes.</summary>
/// <param name="Id">The id.</param>
/// <param name="AgreementNumber">The agreement number.</param>
/// <param name="Status">The status.</param>
/// <param name="FiscalRegime">The fiscal regime.</param>
/// <param name="DocumentType">The document type.</param>
/// <param name="SourceType">The source type.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="EffectiveFrom">The effective from.</param>
/// <param name="EffectiveTo">The effective to.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DocumentLanguage">The document language.</param>
/// <param name="PaymentTermsDays">The payment terms days.</param>
/// <param name="NumberingPrefix">The numbering prefix.</param>
/// <param name="IsAccepted">The is accepted.</param>
/// <param name="AcceptedAt">The accepted at.</param>
/// <param name="AcceptanceSignedOn">The acceptance signed on.</param>
/// <param name="AcceptanceReference">The acceptance reference.</param>
/// <param name="CanAccept">The can accept.</param>
public sealed record PortalSelfBillingAgreementDto(Guid Id, string AgreementNumber, string Status, string FiscalRegime, string? DocumentType, string SourceType, string Frequency, DateOnly EffectiveFrom, DateOnly? EffectiveTo, string Currency, string? DocumentLanguage, int PaymentTermsDays, string NumberingPrefix, bool IsAccepted, DateTime? AcceptedAt, DateOnly? AcceptanceSignedOn, string? AcceptanceReference, bool CanAccept);
