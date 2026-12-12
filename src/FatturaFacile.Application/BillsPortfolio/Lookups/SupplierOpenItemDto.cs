// <copyright file="SupplierOpenItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lookups;

/// <summary>An open supplier invoice a payable bill can settle.</summary>
/// <param name="ApOpenItemId">The open item.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="OpenAmount">What is open.</param>
/// <param name="Currency">The currency.</param>
public sealed record SupplierOpenItemDto(Guid ApOpenItemId, Guid SupplierId, string DocumentNumber, DateOnly DueDate, decimal OpenAmount, string Currency);
