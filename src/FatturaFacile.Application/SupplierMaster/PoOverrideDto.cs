// <copyright file="PoOverrideDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierMaster;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>An override of the purchasing blocks.</summary>
/// <param name="Id">The override.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Actions">The stages it covers.</param>
/// <param name="Reason">The justification.</param>
/// <param name="ValidUntil">The last valid day.</param>
/// <param name="GrantedBy">Who granted it.</param>
/// <param name="GrantedAt">When.</param>
/// <param name="RevokedAt">When it was revoked.</param>
/// <param name="Active">Whether it applies today.</param>
public sealed record PoOverrideDto(
    Guid Id,
    Guid SupplierId,
    IReadOnlyList<string> Actions,
    string Reason,
    DateOnly? ValidUntil,
    Guid? GrantedBy,
    DateTime? GrantedAt,
    DateTime? RevokedAt,
    bool Active)
{
    /// <summary>Maps an override.</summary>
    /// <param name="o">The override.</param>
    /// <param name="today">Today.</param>
    /// <returns>The view.</returns>
    public static PoOverrideDto From(SupplierPoOverride o, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(o);
        return new PoOverrideDto(
            o.Id,
            o.SupplierId,
            o.Actions.Split(','),
            o.Reason,
            o.ValidUntil,
            o.GrantedBy,
            o.CreatedAt,
            o.RevokedAt,
            o.RevokedAt is null && (o.ValidUntil is null || o.ValidUntil >= today));
    }
}
