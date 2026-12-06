// <copyright file="PaymentTermInstallmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// An installment of a payment term as exposed by the API: the stored attributes without "deleted_at".
/// </summary>
/// <param name="Id">The installment identifier.</param>
/// <param name="PaymentTermId">The owning payment term.</param>
/// <param name="Sequence">The 1-based position.</param>
/// <param name="Percent">The share of the amount, serialized with two decimals.</param>
/// <param name="Days">The days after the base date.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The last update time.</param>
/// <param name="TenantId">The tenant of the owning payment term.</param>
/// <param name="CreatedBy">The creating user.</param>
/// <param name="UpdatedBy">The last updating user.</param>
/// <param name="DeletedBy">The deleting user, always empty for a visible row.</param>
public sealed record PaymentTermInstallmentDto(
    Guid Id,
    Guid PaymentTermId,
    int Sequence,
    [property: FixedScaleDecimal(2)] decimal Percent,
    int Days,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    Guid? TenantId,
    Guid? CreatedBy,
    Guid? UpdatedBy,
    Guid? DeletedBy);
