// <copyright file="SupplierPortalSessionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A supplier session; the token is only present when it was just issued.</summary>
/// <param name="Token">The bearer token.</param>
/// <param name="ExpiresAt">The expiry.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CompanyName">The supplier name.</param>
/// <param name="UserId">The portal user.</param>
/// <param name="UserName">The portal user name.</param>
/// <param name="Role">The organization role.</param>
public sealed record SupplierPortalSessionDto(string? Token, DateTime ExpiresAt, Guid SupplierId, string CompanyName, Guid? UserId, string? UserName, string Role);
