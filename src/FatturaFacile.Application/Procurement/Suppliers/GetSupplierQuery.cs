// <copyright file="GetSupplierQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Suppliers;

/// <summary>
/// Reads a supplier ("GET /procurement/suppliers/{id}").
/// </summary>
/// <param name="Id">The supplier.</param>
public sealed record GetSupplierQuery(Guid Id) : IQuery<SupplierDto>;
