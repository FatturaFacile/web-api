// <copyright file="GetSupplierContractQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Gets a supplier contract ("GET /procurement/contracts/{contract}").
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record GetSupplierContractQuery(Guid Id) : IQuery<SupplierContractDto>;
