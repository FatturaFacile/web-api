// <copyright file="SelfBillingRunPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The dry run of a billing run.</summary>
/// <param name="AgreementId">The agreement id.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="PeriodFrom">The period from.</param>
/// <param name="PeriodTo">The period to.</param>
/// <param name="Currency">The currency.</param>
/// <param name="LineCount">The line count.</param>
/// <param name="Items">The items.</param>
/// <param name="TotalNet">The total net.</param>
/// <param name="TotalTax">The total tax.</param>
/// <param name="TotalGross">The total gross.</param>
/// <param name="VatBreakdown">The vat breakdown.</param>
public sealed record SelfBillingRunPreviewDto(Guid AgreementId, Guid SupplierId, DateOnly PeriodFrom, DateOnly PeriodTo, string Currency, int LineCount, IReadOnlyList<SelfBillingSourceDto> Items, string TotalNet, string TotalTax, string TotalGross, IReadOnlyList<SelfBillingVatDto> VatBreakdown);
