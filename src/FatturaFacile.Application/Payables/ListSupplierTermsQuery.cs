// <copyright file="ListSupplierTermsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Lists the cash-discount agreements ("GET .../supplier-terms").
/// </summary>
/// <param name="SupplierId">The supplier the agreements are restricted to, as the client sent it.</param>
public sealed record ListSupplierTermsQuery(string? SupplierId) : IQuery<IReadOnlyList<SupplierTermDto>>;
