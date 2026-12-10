// <copyright file="MarginGuardrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.Resolution;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Pricing.Margin;

/// <summary>
/// The margin guardrail (Laravel "MarginGuardrail"): the theoretical gross margin of a line, the policy that applies to it
/// and, for a document, whether it may be confirmed. A blocked document needs a margin override approval whose margin it
/// still meets.
/// </summary>
/// <param name="policies">The margin policies.</param>
/// <param name="stock">The stock items, for the average cost.</param>
/// <param name="approvals">The override approvals.</param>
/// <param name="products">The catalogue products.</param>
public sealed class MarginGuardrail(
    IRepository<MarginPolicy> policies,
    IRepository<StockItem> stock,
    IRepository<MarginOverrideApproval> approvals,
    IRepository<CatalogProduct> products)
{
    /// <summary>The percentage points above the minimum within which a line is only a warning.</summary>
    public const decimal WarningBand = 5m;

    private IReadOnlyList<MarginPolicy>? _policies;

    /// <summary>
    /// Computes ((net - cost) / net) * 100.
    /// </summary>
    /// <param name="netUnitPrice">The net unit price.</param>
    /// <param name="cost">The unit cost.</param>
    /// <returns>The margin with two decimals, or <see langword="null"/> when the price is not positive (free goods have no meaningful margin).</returns>
    public static decimal? MarginPercent(decimal netUnitPrice, decimal cost)
    {
        if (netUnitPrice <= 0m)
        {
            return null;
        }

        var difference = PricingMath.Truncate(netUnitPrice - cost, 6);
        return PricingMath.Truncate(PricingMath.Truncate(difference / netUnitPrice, 8) * 100m, 2);
    }

    /// <summary>
    /// Gets the worst verdict and its margin over the evaluated lines.
    /// </summary>
    /// <param name="evaluations">The evaluations.</param>
    /// <returns>The summary; an empty list is OK.</returns>
    public static MarginSummary Summarize(IReadOnlyCollection<MarginEvaluation> evaluations)
    {
        ArgumentNullException.ThrowIfNull(evaluations);
        var status = MarginStatuses.Ok;
        if (evaluations.Any(e => IsStatus(e, MarginStatuses.Blocked)))
        {
            status = MarginStatuses.Blocked;
        }
        else if (evaluations.Any(e => IsStatus(e, MarginStatuses.Warning)))
        {
            status = MarginStatuses.Warning;
        }

        var sameStatus = evaluations.Where(e => IsStatus(e, status)).ToList();
        var lowest = sameStatus.Where(e => e.MarginPercent is not null).OrderBy(e => e.MarginPercent).FirstOrDefault();
        var threshold = lowest?.ThresholdPercent ?? sameStatus.FirstOrDefault()?.ThresholdPercent;
        return new MarginSummary(status, lowest?.MarginPercent, threshold);
    }

    /// <summary>
    /// Gets the reference cost of a product for the cost basis of a policy: the moving average cost of its stock item when
    /// asked for and positive, the cost price of the product otherwise.
    /// </summary>
    /// <param name="product">The product.</param>
    /// <param name="costBasis">The cost basis (see <see cref="MarginCostBases"/>).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The unit cost.</returns>
    public Task<decimal> ReferenceCostAsync(CatalogProduct product, string costBasis, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        return ReferenceCostCoreAsync(product, costBasis, cancellationToken);
    }

    /// <summary>
    /// Finds the most specific policy: product, then price list, then category, then global.
    /// </summary>
    /// <param name="product">The product.</param>
    /// <param name="priceListId">The price list of the line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy, or <see langword="null"/> when none applies.</returns>
    public Task<MarginPolicy?> PolicyForAsync(CatalogProduct product, Guid? priceListId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        return PolicyForCoreAsync(product, priceListId, cancellationToken);
    }

    /// <summary>
    /// Judges the margin of a line.
    /// </summary>
    /// <param name="product">The product.</param>
    /// <param name="netUnitPrice">The net unit price.</param>
    /// <param name="priceListId">The price list of the line.</param>
    /// <param name="overrideCost">The cost recorded on the line; ignored when not positive.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    public Task<MarginEvaluation> EvaluateAsync(CatalogProduct product, decimal netUnitPrice, Guid? priceListId, decimal? overrideCost, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(product);
        return EvaluateCoreAsync(product, netUnitPrice, priceListId, overrideCost, cancellationToken);
    }

    /// <summary>
    /// Judges the lines of a stored sales document; lines without a known product are skipped.
    /// </summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluations, in line order.</returns>
    public Task<IReadOnlyList<MarginEvaluation>> EvaluateDocumentAsync(MarginDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return EvaluateDocumentCoreAsync(document, cancellationToken);
    }

    /// <summary>
    /// Determines whether an override approval exists for the document.
    /// </summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the document has an approval.</returns>
    public Task<bool> HasApprovalAsync(string documentType, Guid documentId, CancellationToken cancellationToken) =>
        approvals.AnyAsync(a => a.DocumentType == documentType && a.DocumentId == documentId, cancellationToken);

    /// <summary>
    /// Refuses to confirm a document with a blocked line unless a still valid override approval exists.
    /// </summary>
    /// <param name="documentType">The document type.</param>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the document is allowed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The document is blocked and has no valid approval.</exception>
    public Task AssertDocumentAllowedAsync(string documentType, MarginDocument document, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return AssertDocumentAllowedCoreAsync(documentType, document, cancellationToken);
    }

    private static bool IsStatus(MarginEvaluation evaluation, string status) => string.Equals(evaluation.Status, status, StringComparison.Ordinal);

    private static string StatusOf(MarginPolicy policy, decimal? margin, decimal cost)
    {
        // A line sold for nothing against a real cost is below any minimum margin.
        var below = margin is null ? cost > 0m : margin < policy.MinMarginPercent;
        if (below)
        {
            return policy.BlockOnViolation ? MarginStatuses.Blocked : MarginStatuses.Warning;
        }

        var warned = margin is not null && margin < policy.MinMarginPercent + WarningBand;
        return warned ? MarginStatuses.Warning : MarginStatuses.Ok;
    }

    private async Task<decimal> ReferenceCostCoreAsync(CatalogProduct product, string costBasis, CancellationToken cancellationToken)
    {
        if (string.Equals(costBasis, MarginCostBases.AverageCost, StringComparison.Ordinal))
        {
            var sku = product.Sku;
            var items = await stock.ListAsync(s => s.Sku == sku, cancellationToken).ConfigureAwait(false);
            var average = items.Select(s => s.CurrentMovingAverageCost).FirstOrDefault();
            if (average > 0m)
            {
                return PricingMath.Truncate(average, 4);
            }
        }

        return PricingMath.Truncate(product.CostPrice, 4);
    }

    private async Task<MarginPolicy?> PolicyForCoreAsync(CatalogProduct product, Guid? priceListId, CancellationToken cancellationToken)
    {
        if (_policies is null)
        {
            var found = await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
            _policies = [.. found.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id)];
        }

        var all = _policies;

        MarginPolicy? Match(string scope, Guid? id) =>
            all.FirstOrDefault(p => string.Equals(p.Scope, scope, StringComparison.Ordinal) && id is not null && p.ScopeId == id);

        return Match(MarginScopes.Product, product.Id)
            ?? Match(MarginScopes.PriceList, priceListId)
            ?? Match(MarginScopes.Category, product.CategoryId)
            ?? all.FirstOrDefault(p => string.Equals(p.Scope, MarginScopes.Global, StringComparison.Ordinal));
    }

    private async Task<MarginEvaluation> EvaluateCoreAsync(CatalogProduct product, decimal netUnitPrice, Guid? priceListId, decimal? overrideCost, CancellationToken cancellationToken)
    {
        var policy = await PolicyForCoreAsync(product, priceListId, cancellationToken).ConfigureAwait(false);
        var cost = overrideCost is > 0m
            ? PricingMath.Truncate(overrideCost.Value, 4)
            : await ReferenceCostCoreAsync(product, policy?.CostBasis ?? MarginCostBases.LastPurchaseCost, cancellationToken).ConfigureAwait(false);
        var margin = MarginPercent(netUnitPrice, cost);

        return policy is null
            ? new MarginEvaluation(margin, MarginStatuses.Ok, ThresholdPercent: null, cost, BlockOnViolation: false, RequiresApprovalRole: null)
            : new MarginEvaluation(margin, StatusOf(policy, margin, cost), PricingMath.Truncate(policy.MinMarginPercent, 2), cost, policy.BlockOnViolation, policy.RequiresApprovalRole);
    }

    private async Task<IReadOnlyList<MarginEvaluation>> EvaluateDocumentCoreAsync(MarginDocument document, CancellationToken cancellationToken)
    {
        var evaluations = new List<MarginEvaluation>();
        foreach (var line in document.Lines)
        {
            var product = line.ProductId is { } productId
                ? await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false)
                : null;
            if (product is null)
            {
                continue;
            }

            var factor = 1m - PricingMath.Truncate(line.DiscountPercentage / 100m, 8);
            var net = PricingMath.Truncate(line.UnitPrice * factor, 4);
            evaluations.Add(await EvaluateCoreAsync(product, net, document.PriceListId, line.CostPrice, cancellationToken).ConfigureAwait(false));
        }

        return evaluations;
    }

    private async Task AssertDocumentAllowedCoreAsync(string documentType, MarginDocument document, CancellationToken cancellationToken)
    {
        var evaluations = await EvaluateDocumentCoreAsync(document, cancellationToken).ConfigureAwait(false);
        var summary = Summarize([.. evaluations]);
        if (!string.Equals(summary.Status, MarginStatuses.Blocked, StringComparison.Ordinal))
        {
            return;
        }

        var found = await approvals.ListAsync(a => a.DocumentType == documentType && a.DocumentId == document.Id, cancellationToken).ConfigureAwait(false);
        var latest = found.OrderByDescending(a => a.ApprovedAt).FirstOrDefault();
        if (latest is not null && (summary.MarginPercent ?? 0m) >= latest.CalculatedMarginPercent - 0.01m)
        {
            return;
        }

        throw PricingErrors.OverrideRequired(PricingMath.Format(summary.MarginPercent, 2), PricingMath.Format(summary.ThresholdPercent, 2));
    }
}
