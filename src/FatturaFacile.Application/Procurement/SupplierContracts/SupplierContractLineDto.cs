// <copyright file="SupplierContractLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// An agreement line as the API returns it (Laravel "SupplierContractLineResource").
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="SupplierContractId">The agreement.</param>
/// <param name="SupplierCatalogId">The catalogue entry.</param>
/// <param name="Description">The description.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="UnitPrice">The agreed unit price, with four decimals.</param>
/// <param name="TaxRate">The tax rate, with two decimals.</param>
/// <param name="CommittedQuantity">The committed quantity, with four decimals.</param>
/// <param name="ReleasedQuantity">The released quantity, with four decimals.</param>
/// <param name="RemainingQuantity">The remaining quantity, with four decimals.</param>
/// <param name="PriceValidFrom">The first day the price applies.</param>
/// <param name="PriceValidTo">The last day the price applies.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record SupplierContractLineDto(
    Guid Id,
    Guid SupplierContractId,
    Guid? SupplierCatalogId,
    string Description,
    string Uom,
    string UnitPrice,
    string TaxRate,
    string? CommittedQuantity,
    string ReleasedQuantity,
    string? RemainingQuantity,
    DateOnly PriceValidFrom,
    DateOnly? PriceValidTo);
