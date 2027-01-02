// <copyright file="ReceivingInfoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// What the warehouse needs to receive a shipping notice.
/// </summary>
/// <param name="Asn">The notice.</param>
/// <param name="PurchaseOrder">The order.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Receivable">Whether goods can still be received against the notice.</param>
/// <param name="LogisticUnit">The unit the data is limited to.</param>
/// <param name="LogisticUnits">All units of the notice.</param>
/// <param name="Lines">The lines still expected.</param>
/// <param name="Receipt">The payload of a goods receipt on the order.</param>
public sealed record ReceivingInfoDto(
    ReceivingNoticeDto Asn,
    ReceivingOrderDto PurchaseOrder,
    Guid SupplierId,
    bool Receivable,
    ReceivingUnitRefDto? LogisticUnit,
    IReadOnlyList<AsnUnitDto> LogisticUnits,
    IReadOnlyList<ReceivingLineDto> Lines,
    ReceivingReceiptDto Receipt);
