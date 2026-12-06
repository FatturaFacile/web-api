// <copyright file="PaymentTermDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// A payment term as exposed by the API: the stored attributes without "deleted_at" plus its installments (Laravel
/// "CatalogResource" with the "installments" relation loaded).
/// </summary>
/// <param name="Id">The payment term identifier.</param>
/// <param name="TenantId">The owning tenant, or <see langword="null"/> for a shared term.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Days">The net days.</param>
/// <param name="EndOfMonth">Whether the due date moves to the end of the month.</param>
/// <param name="DiscountPercent">The early-payment discount percentage, serialized with two decimals.</param>
/// <param name="DiscountDays">The days within which the early-payment discount applies.</param>
/// <param name="SdiTermsCode">The SDI payment-terms code.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
/// <param name="Installments">The installments in order.</param>
public sealed record PaymentTermDto(
    Guid Id,
    Guid? TenantId,
    string Code,
    string Name,
    int Days,
    bool EndOfMonth,
    [property: FixedScaleDecimal(2)] decimal? DiscountPercent,
    int? DiscountDays,
    string? SdiTermsCode,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy,
    IReadOnlyList<PaymentTermInstallmentDto> Installments);
