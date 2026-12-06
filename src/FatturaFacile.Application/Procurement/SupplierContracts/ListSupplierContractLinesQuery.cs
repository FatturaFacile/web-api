// <copyright file="ListSupplierContractLinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Lists the items of a framework agreement, by the start of their price validity ("GET /procurement/contracts/{id}/lines").
/// </summary>
/// <param name="ContractId">The agreement.</param>
public sealed record ListSupplierContractLinesQuery(Guid ContractId) : IQuery<IReadOnlyList<SupplierContractLineDto>>;
