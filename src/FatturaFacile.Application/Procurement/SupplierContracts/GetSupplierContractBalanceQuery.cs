// <copyright file="GetSupplierContractBalanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Gets the live balance of a framework agreement ("GET /procurement/contracts/{id}/balance").
/// </summary>
/// <param name="ContractId">The agreement.</param>
public sealed record GetSupplierContractBalanceQuery(Guid ContractId) : IQuery<ContractBalanceDto>;
