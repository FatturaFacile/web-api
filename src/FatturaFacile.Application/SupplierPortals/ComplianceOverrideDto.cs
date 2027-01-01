// <copyright file="ComplianceOverrideDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An emergency override.</summary>
/// <param name="Id">The override.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Scope">What it covers.</param>
/// <param name="Reason">Why it was granted.</param>
/// <param name="GrantedBy">Who granted it.</param>
/// <param name="GrantedAt">When it was granted.</param>
/// <param name="ExpiresAt">When it ends.</param>
/// <param name="RevokedAt">When it was revoked.</param>
/// <param name="RevokedBy">Who revoked it.</param>
/// <param name="RevokeReason">Why it was revoked.</param>
/// <param name="IsActive">Whether it applies now.</param>
/// <param name="UseCount">How often it was used.</param>
/// <param name="LastUsedAt">When it was last used.</param>
public sealed record ComplianceOverrideDto(Guid Id, Guid SupplierId, string Scope, string Reason, Guid GrantedBy, DateTime GrantedAt, DateTime ExpiresAt, DateTime? RevokedAt, Guid? RevokedBy, string? RevokeReason, bool IsActive, int UseCount, DateTime? LastUsedAt);
