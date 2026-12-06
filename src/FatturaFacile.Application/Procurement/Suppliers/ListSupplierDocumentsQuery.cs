// <copyright file="ListSupplierDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Lists the qualification documents of a supplier ("GET /procurement/suppliers/{id}/documents").
/// </summary>
/// <param name="SupplierId">The supplier.</param>
public sealed record ListSupplierDocumentsQuery(Guid SupplierId) : IQuery<IReadOnlyList<SupplierDocumentDto>>;
