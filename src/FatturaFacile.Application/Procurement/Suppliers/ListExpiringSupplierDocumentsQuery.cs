// <copyright file="ListExpiringSupplierDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Lists the qualification documents that expire within some days, or already expired, the earliest expiry first
/// ("GET /procurement/supplier-documents/expiring").
/// </summary>
/// <param name="Days">The horizon in days as sent by the caller (0 to 365; 30 when absent).</param>
public sealed record ListExpiringSupplierDocumentsQuery(string? Days) : IQuery<IReadOnlyList<SupplierDocumentDto>>;
