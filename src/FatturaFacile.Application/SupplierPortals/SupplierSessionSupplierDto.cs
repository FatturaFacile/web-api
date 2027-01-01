// <copyright file="SupplierSessionSupplierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The supplier of a session.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="CompanyName">The name.</param>
/// <param name="TenantId">The company it belongs to.</param>
public sealed record SupplierSessionSupplierDto(Guid Id, string CompanyName, Guid? TenantId);
