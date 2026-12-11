// <copyright file="GetSupplierReturnQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Gets a return to the supplier with its lines ("GET /api/v1/returns/supplier-returns/{id}").
/// </summary>
/// <param name="Id">The return.</param>
public sealed record GetSupplierReturnQuery(Guid Id) : IQuery<SupplierReturnDto>;
