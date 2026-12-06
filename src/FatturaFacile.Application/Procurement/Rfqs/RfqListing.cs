// <copyright file="RfqListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Buying.Rfqs;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The columns of the RFQ list grid.
/// </summary>
public static class RfqListing
{
    /// <summary>
    /// Gets the sortable, filterable and distinct-value columns.
    /// </summary>
    public static GridColumnMap<Rfq> Columns { get; } = new GridColumnMap<Rfq>()
        .Add("id", r => r.Id)
        .Add("rfq_number", r => r.RfqNumber)
        .Add("title", r => r.Title)
        .Add("status", r => r.Status)
        .Add("response_deadline", r => r.ResponseDeadline)
        .Add("expected_delivery_date", r => r.ExpectedDeliveryDate)
        .Add("currency", r => r.Currency)
        .Add("sealed_bidding", r => r.SealedBidding)
        .Add("buyer_user_id", r => r.BuyerUserId)
        .Add("cost_center_id", r => r.CostCenterId)
        .Add("purchase_requisition_id", r => r.PurchaseRequisitionId)
        .Add("awarded_at", r => r.AwardedAt)
        .Add("created_at", r => r.CreatedAt);
}
