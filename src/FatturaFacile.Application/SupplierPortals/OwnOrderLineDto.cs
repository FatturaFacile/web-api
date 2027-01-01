// <copyright file="OwnOrderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A line of a purchase order of the supplier.</summary>
/// <param name="Id">The line.</param>
/// <param name="LineNumber">The number.</param>
/// <param name="Description">The description.</param>
/// <param name="Uom">The unit.</param>
/// <param name="QuantityOrdered">Ordered.</param>
/// <param name="QuantityReceived">Received.</param>
/// <param name="UnitPrice">The net unit price.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="LineNetAmount">The net amount.</param>
/// <param name="ExpectedDeliveryDate">The requested delivery date.</param>
public sealed record OwnOrderLineDto(Guid Id, int LineNumber, string Description, string Uom, string QuantityOrdered, string QuantityReceived, string UnitPrice, string TaxRate, string LineNetAmount, DateOnly? ExpectedDeliveryDate);
