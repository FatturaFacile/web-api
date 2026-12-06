// <copyright file="AwardRfqResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The outcome of an award (Laravel "AwardRfqResult"): the awarded RFQ and the purchase orders it generated.
/// </summary>
/// <param name="Rfq">The awarded RFQ.</param>
/// <param name="PurchaseOrders">The generated purchase orders, one per winning supplier.</param>
public sealed record AwardRfqResult(RfqDto Rfq, IReadOnlyList<PurchaseOrderDto> PurchaseOrders);
