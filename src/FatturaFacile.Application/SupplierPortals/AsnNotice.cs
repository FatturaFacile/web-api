// <copyright file="AsnNotice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// The message that tells a buyer or the warehouse about an announced shipment.
/// </summary>
/// <param name="Email">The recipient address.</param>
/// <param name="Name">The recipient name.</param>
/// <param name="SupplierName">The supplier.</param>
/// <param name="AsnId">The notice.</param>
/// <param name="AsnNumber">The notice number.</param>
/// <param name="OrderNumber">The order number.</param>
/// <param name="DeliveryNote">The delivery note number.</param>
/// <param name="ExpectedArrival">The expected arrival.</param>
/// <param name="Locale">The language of the recipient.</param>
public sealed record AsnNotice(
    string Email,
    string Name,
    string SupplierName,
    Guid AsnId,
    string AsnNumber,
    string OrderNumber,
    string DeliveryNote,
    DateOnly? ExpectedArrival,
    string? Locale);
