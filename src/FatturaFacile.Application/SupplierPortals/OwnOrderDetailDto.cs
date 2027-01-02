// <copyright file="OwnOrderDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A purchase order of the supplier with its lines.</summary>
/// <param name="Id">The order.</param>
/// <param name="OrderNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="Date">The date.</param>
/// <param name="ExpectedDeliveryDate">The requested delivery date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalNet">The net total.</param>
/// <param name="TotalTax">The VAT total.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="PaymentTermsCode">The payment terms.</param>
/// <param name="SupplierConfirmationNumber">The number of the confirmation.</param>
/// <param name="Lines">The lines.</param>
public sealed record OwnOrderDetailDto(Guid Id, string OrderNumber, string Status, DateOnly Date, DateOnly? ExpectedDeliveryDate, string Currency, string TotalNet, string TotalTax, string TotalGross, string? PaymentTermsCode, string? SupplierConfirmationNumber, IReadOnlyList<OwnOrderLineDto> Lines);
