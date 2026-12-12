// <copyright file="ListSupplierOpenItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>Lists the open invoices of a supplier; none without a supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record ListSupplierOpenItemsQuery(string? SupplierId) : IQuery<IReadOnlyList<SupplierOpenItemDto>>;
