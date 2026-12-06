// <copyright file="CallOffLineDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// A line of a call-off order as the agreement prices it.
/// </summary>
/// <param name="SupplierContractLineId">The agreement line.</param>
/// <param name="SupplierCatalogId">The catalogue entry of the item.</param>
/// <param name="Description">The description of the item.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="Quantity">The ordered quantity.</param>
/// <param name="UnitPrice">The agreed unit price.</param>
/// <param name="TaxRate">The tax rate in percent.</param>
/// <param name="ExpectedDeliveryDate">The expected delivery of the line.</param>
/// <param name="NetAmount">The net amount of the line, rounded to two decimals.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat value record handed to the order writer.")]
public sealed record CallOffLineDraft(
    Guid SupplierContractLineId,
    Guid? SupplierCatalogId,
    string Description,
    string Uom,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    DateOnly ExpectedDeliveryDate,
    decimal NetAmount);
