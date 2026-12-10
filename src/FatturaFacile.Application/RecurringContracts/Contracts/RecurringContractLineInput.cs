// <copyright file="RecurringContractLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// One line of a contract as the client sent it.
/// </summary>
/// <param name="ProductId">The product, or null.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity (above zero).</param>
/// <param name="UnitPrice">The unit price (zero or more).</param>
/// <param name="DiscountPercent">The discount in percent (0 to 100).</param>
/// <param name="VatRateId">The VAT code, or null.</param>
/// <param name="TaxRate">The VAT rate in percent (0 to 100).</param>
/// <param name="ProrationMode">How a partial period is prorated.</param>
/// <param name="SortOrder">The position; the index of the line when absent.</param>
public sealed record RecurringContractLineInput(
    Optional<Guid?> ProductId,
    Optional<string?> Description,
    Optional<decimal?> Quantity,
    Optional<decimal?> UnitPrice,
    Optional<decimal?> DiscountPercent,
    Optional<Guid?> VatRateId,
    Optional<decimal?> TaxRate,
    Optional<string?> ProrationMode,
    Optional<int?> SortOrder);
