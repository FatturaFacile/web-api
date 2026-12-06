// <copyright file="ContractCallOffLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// A line of a call-off request: how much of an agreement line to order.
/// </summary>
/// <param name="SupplierContractLineId">The agreement line.</param>
/// <param name="QuantityOrdered">The quantity to order.</param>
/// <param name="ExpectedDeliveryDate">The expected delivery of the line, when it differs from the order.</param>
public sealed record ContractCallOffLineInput(Guid? SupplierContractLineId, decimal? QuantityOrdered, DateOnly? ExpectedDeliveryDate);
