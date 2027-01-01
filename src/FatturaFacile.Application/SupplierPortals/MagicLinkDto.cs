// <copyright file="MagicLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An access link, without its token.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="SubjectId">The subject.</param>
/// <param name="SentTo">The recipient.</param>
/// <param name="ExpiresAt">The expiry.</param>
/// <param name="RedeemedAt">Redemption time.</param>
/// <param name="RevokedAt">Revocation time.</param>
/// <param name="IsUsable">Whether it can still be redeemed.</param>
/// <param name="CreatedAt">Creation time.</param>
public sealed record MagicLinkDto(Guid Id, Guid SupplierId, string Purpose, Guid? SubjectId, string SentTo, DateTime ExpiresAt, DateTime? RedeemedAt, DateTime? RevokedAt, bool IsUsable, DateTime? CreatedAt)
{
    /// <summary>Gets the kind of record the link opens.</summary>
    public string? SubjectType => SubjectId is null ? null : Purpose;
}
