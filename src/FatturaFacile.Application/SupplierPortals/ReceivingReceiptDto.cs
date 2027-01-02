// <copyright file="ReceivingReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// A goods receipt prefilled from a notice.
/// </summary>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="SupplierDeliveryNoteRef">The delivery note.</param>
/// <param name="Lines">The lines.</param>
public sealed record ReceivingReceiptDto(
    Guid PurchaseOrderId,
    string SupplierDeliveryNoteRef,
    IReadOnlyList<ReceivingReceiptLineDto> Lines);
