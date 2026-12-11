// <copyright file="SupplierLookupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// A supplier found by the receiving workbench.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The supplier code.</param>
/// <param name="Name">The company name.</param>
public sealed record SupplierLookupDto(Guid Id, string Code, string Name);
