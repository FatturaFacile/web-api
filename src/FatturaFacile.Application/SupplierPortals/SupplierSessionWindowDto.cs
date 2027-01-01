// <copyright file="SupplierSessionWindowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The validity of a session.</summary>
/// <param name="ExpiresAt">When it ends.</param>
/// <param name="TwoFactorVerified">Whether a second factor was checked.</param>
public sealed record SupplierSessionWindowDto(DateTime ExpiresAt, bool TwoFactorVerified);
