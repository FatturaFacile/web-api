// <copyright file="ProcurementInsightsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeds and reads the rows of the analytics, document flow, offer, price check, purchase suggestion, SRM and supplier
/// document endpoint tests.
/// </summary>
public static class ProcurementInsightsTestSupport
{
    public const string AnalyticsRoot = ProcurementTestSupport.Root + "/analytics";

    public const string DocumentFlowRoot = ProcurementTestSupport.Root + "/document-flow";

    public const string EvaluationsRoot = ProcurementTestSupport.Root + "/evaluations";

    public const string OffersRoot = ProcurementTestSupport.Root + "/offers";

    public const string PriceChecksRoot = ProcurementTestSupport.Root + "/price-checks";

    public const string SuggestionsRoot = ProcurementTestSupport.Root + "/purchase-suggestions";

    public const string SrmRoot = ProcurementTestSupport.Root + "/srm";

    public const string SupplierDocumentsRoot = ProcurementTestSupport.Root + "/supplier-documents";

    public const string QualificationsRoot = ProcurementTestSupport.Root + "/supplier-qualifications";

    /// <summary>
    /// Seeds an open purchase suggestion.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="supplierId">The offered supplier, or <see langword="null"/> for a suggestion without an offer.</param>
    /// <param name="description">The description.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="requiredInDays">The required-by day in days from today, or <see langword="null"/>.</param>
    /// <param name="dismissed">Whether the suggestion is already dismissed.</param>
    /// <returns>The suggestion identifier.</returns>
    public static Task<Guid> AddSuggestionAsync(this ApiFactory factory, Guid tenantId, Guid? supplierId = null, string description = "Seed bolts", decimal quantity = 10m, int? requiredInDays = null, bool dismissed = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var suggestion = new PurchaseSuggestion(PurchaseSuggestionSources.ReorderRule, description, quantity);
            suggestion.AssignTenant(tenantId);
            suggestion.SetDemand("seed-" + Guid.NewGuid().ToString("N")[..8], null, null, "PCE", requiredInDays is { } days ? DateOnly.FromDateTime(DateTime.UtcNow).AddDays(days) : null);
            suggestion.SetOffer(supplierId, null, supplierId is null ? null : 3m);
            if (dismissed)
            {
                suggestion.Dismiss();
            }

            ctx.Set<PurchaseSuggestion>().Add(suggestion);
            await ctx.SaveChangesAsync();
            return suggestion.Id;
        });
    }

    /// <summary>
    /// Reads the status and the order of a suggestion.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="suggestionId">The suggestion.</param>
    /// <returns>The status and the linked order.</returns>
    public static Task<(string Status, Guid? OrderId)> SuggestionStateAsync(this ApiFactory factory, Guid suggestionId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var row = await ctx.Set<PurchaseSuggestion>().IgnoreQueryFilters().SingleAsync(s => s.Id == suggestionId);
            return (row.Status, row.PurchaseOrderId);
        });
    }

    /// <summary>
    /// Seeds a qualification document of a supplier and returns its identifier.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="type">The document type.</param>
    /// <param name="expiresInDays">The expiry in days from today, or <see langword="null"/>.</param>
    /// <param name="mandatory">Whether the document is mandatory for the qualification.</param>
    /// <returns>The document identifier.</returns>
    public static Task<Guid> AddSupplierDocumentWithIdAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, string type, int? expiresInDays, bool mandatory = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var document = new SupplierDocument(supplierId, type);
            document.AssignTenant(tenantId);
            document.Describe(null, null, expiresInDays is { } days ? DateOnly.FromDateTime(DateTime.UtcNow).AddDays(days) : null, mandatory, null, null);
            ctx.Set<SupplierDocument>().Add(document);
            await ctx.SaveChangesAsync();
            return document.Id;
        });
    }

    /// <summary>
    /// Tells whether a supplier document still exists.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="documentId">The document.</param>
    /// <returns><see langword="true"/> when the row exists.</returns>
    public static Task<bool> SupplierDocumentExistsAsync(this ApiFactory factory, Guid documentId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<SupplierDocument>().IgnoreQueryFilters([QueryFilterNames.Tenant]).AnyAsync(d => d.Id == documentId));
    }

    /// <summary>
    /// Reads the qualification status of a supplier.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <returns>The status.</returns>
    public static Task<string> QualificationOfAsync(this ApiFactory factory, Guid supplierId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx => (await ctx.Set<Supplier>().IgnoreQueryFilters().SingleAsync(s => s.Id == supplierId)).QualificationStatus);
    }

    /// <summary>
    /// Seeds a concluded evaluation of a supplier and returns its identifier.
    /// </summary>
    /// <param name="factory">The factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="rating">The overall rating.</param>
    /// <returns>The evaluation identifier.</returns>
    public static Task<Guid> AddEvaluationAsync(this ApiFactory factory, Guid tenantId, Guid supplierId, DateOnly periodStart, string rating = "A")
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var evaluation = new SupplierEvaluation(supplierId, Guid.NewGuid(), periodStart, periodStart.AddMonths(3));
            evaluation.AssignTenant(tenantId);
            evaluation.Conclude(90m, 80m, 70m, rating, isApprovedVendor: true, comments: null);
            ctx.Set<SupplierEvaluation>().Add(evaluation);
            await ctx.SaveChangesAsync();
            return evaluation.Id;
        });
    }
}
