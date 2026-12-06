// <copyright file="RequisitionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Buying.Requisitions;

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// Listing rules of the requisitions: the grid columns.
/// </summary>
public static class RequisitionListing
{
    /// <summary>
    /// Gets the grid columns (the stored attributes).
    /// </summary>
    public static GridColumnMap<PurchaseRequisition> Columns { get; } = new GridColumnMap<PurchaseRequisition>()
        .Add("id", r => r.Id)
        .Add("tenant_id", r => r.TenantId)
        .Add("requisition_number", r => r.RequisitionNumber)
        .Add("title", r => r.Title)
        .Add("requester_user_id", r => r.RequesterUserId)
        .Add("department_id", r => r.DepartmentId)
        .Add("cost_center_id", r => r.CostCenterId)
        .Add("project_id", r => r.ProjectId)
        .Add("urgency", r => r.Urgency)
        .Add("requested_delivery_date", r => r.RequestedDeliveryDate)
        .Add("currency", r => r.Currency)
        .Add("total_estimated_amount", r => r.TotalEstimatedAmount)
        .Add("status", r => r.Status)
        .Add("is_locked", r => r.IsLocked)
        .Add("submitted_at", r => r.SubmittedAt)
        .Add("approved_at", r => r.ApprovedAt)
        .Add("created_at", r => r.CreatedAt)
        .Add("updated_at", r => r.UpdatedAt);
}
