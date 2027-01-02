// <copyright file="OrderWorkspaceLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A line of the order workspace.</summary>
/// <param name="Id">The line.</param>
/// <param name="LineNumber">The number.</param>
/// <param name="Description">The description.</param>
/// <param name="SupplierPartNumber">The part number of the supplier.</param>
/// <param name="Uom">The unit.</param>
/// <param name="QuantityOrdered">Ordered.</param>
/// <param name="QuantityCancelled">Cancelled.</param>
/// <param name="QuantityReceived">Received.</param>
/// <param name="OpenQuantity">Still to receive.</param>
/// <param name="UnitPrice">The net unit price.</param>
/// <param name="TaxRate">The VAT rate.</param>
/// <param name="LineNetAmount">The net amount.</param>
/// <param name="ExpectedDeliveryDate">The requested delivery date.</param>
/// <param name="ConfirmedQuantity">The confirmed quantity.</param>
/// <param name="ConfirmedDeliveryDate">The confirmed date.</param>
/// <param name="PromisedDeliveryDate">The promised date.</param>
/// <param name="IsClosed">Whether nothing more is expected.</param>
/// <param name="LotRequired">Whether the delivered item is tracked by lot.</param>
/// <param name="ExpiryRequired">Whether the delivered item has an expiry date.</param>
/// <param name="QuantityOnShippingNotices">The quantity already on the way on shipping notices.</param>
/// <param name="ShippableQuantity">The open quantity not yet on a notice.</param>
/// <param name="MaxShippableQuantity">The shippable quantity extended by the over-receipt tolerance.</param>
public sealed record OrderWorkspaceLineDto(Guid Id, int LineNumber, string Description, string? SupplierPartNumber, string Uom, string QuantityOrdered, string QuantityCancelled, string QuantityReceived, string OpenQuantity, string UnitPrice, string TaxRate, string LineNetAmount, DateOnly? ExpectedDeliveryDate, string? ConfirmedQuantity, DateOnly? ConfirmedDeliveryDate, DateOnly? PromisedDeliveryDate, bool IsClosed, bool LotRequired, bool ExpiryRequired,
    string QuantityOnShippingNotices,
    string ShippableQuantity,
    string MaxShippableQuantity);
