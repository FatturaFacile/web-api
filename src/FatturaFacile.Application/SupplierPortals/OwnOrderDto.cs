// <copyright file="OwnOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A purchase order in the list of the supplier.</summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="Date">The date.</param>
/// <param name="ExpectedDeliveryDate">The requested delivery date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalGross">The gross total.</param>
public sealed record OwnOrderDto(Guid Id, string OrderNumber, string Status, DateOnly Date, DateOnly? ExpectedDeliveryDate, string Currency, string TotalNet, string TotalGross);
