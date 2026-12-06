// <copyright file="SbcPublicPrivateTenderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Tenders;

/// <summary>
/// Listing rules of the public or private tender records: the grid columns and the order.
/// </summary>
public sealed class SbcPublicPrivateTenderListing : ISbcListing<SbcPublicPrivateTender>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcPublicPrivateTender> Columns { get; } = new GridColumnMap<SbcPublicPrivateTender>()
        .Add("id", e => e.Id)
        .Add("dossier_id", e => e.DossierId)
        .Add("converted_order_id", e => e.ConvertedOrderId)
        .Add("tender_code", e => e.TenderCode)
        .Add("title", e => e.Title)
        .Add("procurement_framework", e => e.ProcurementFramework)
        .Add("contracting_authority", e => e.ContractingAuthority)
        .Add("cig_code", e => e.CigCode)
        .Add("cup_code", e => e.CupCode)
        .Add("soa_category", e => e.SoaCategory)
        .Add("edgue_status", e => e.EdgueStatus)
        .Add("fvoe_passoe_ref", e => e.FvoePassoeRef)
        .Add("admin_envelope_status", e => e.AdminEnvelopeStatus)
        .Add("technical_envelope_score", e => e.TechnicalEnvelopeScore)
        .Add("economic_envelope_score", e => e.EconomicEnvelopeScore)
        .Add("total_award_score", e => e.TotalAwardScore)
        .Add("bid_amount", e => e.BidAmount)
        .Add("currency", e => e.Currency)
        .Add("pipeline_stage", e => e.PipelineStage)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcPublicPrivateTender> Order(IQueryable<SbcPublicPrivateTender> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
