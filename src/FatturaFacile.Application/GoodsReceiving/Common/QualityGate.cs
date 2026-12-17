// <copyright file="QualityGate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// Decides whether the goods of a line need an incoming quality inspection and so go to quarantine (Laravel "QualityGate"). The
/// most specific protocol wins: the item, then its category, then the supplier. Without a protocol the goods are accepted (the
/// mandatory control plans of the quality module are not ported yet). One instance reads the protocols of the tenant once.
/// </summary>
/// <param name="rules">The quality-control protocols.</param>
/// <param name="inspections">The control plans that apply.</param>
public sealed class QualityGate(IRepository<GoodsReceivingQcRule> rules, InspectionOpener inspections)
{
    private IReadOnlyList<GoodsReceivingQcRule>? _rules;

    /// <summary>
    /// Determines whether the goods of an item need an incoming inspection.
    /// </summary>
    /// <param name="item">The stock item, <see langword="null"/> for a service or a non-stock purchase.</param>
    /// <param name="supplierId">The supplier of the order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the goods go to quarantine.</returns>
    public Task<bool> RequiresInspectionAsync(StockItem? item, Guid supplierId, CancellationToken cancellationToken) =>
        RequiresCoreAsync(item, supplierId, cancellationToken);

    private async Task<bool> RequiresCoreAsync(StockItem? item, Guid supplierId, CancellationToken cancellationToken)
    {
        if (item is null)
        {
            return false;
        }

        _rules ??= await rules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        (string Scope, Guid Id)[] scopes =
        [
            (QcScopes.Item, item.Id),
            (QcScopes.ItemCategory, item.CategoryId),
            (QcScopes.Supplier, supplierId),
        ];
        foreach (var (scope, id) in scopes)
        {
            var rule = _rules.FirstOrDefault(r => string.Equals(r.ScopeType, scope, StringComparison.Ordinal) && r.ScopeId == id);
            if (rule is not null)
            {
                return rule.IsRequired;
            }
        }

        // Without a rule, a mandatory inbound control plan of the product asks for the inspection.
        if (item.ProductId is not { } productId)
        {
            return false;
        }

        var plans = await inspections.ApplicableAsync(QualityInspectionVocabulary.InboundGoodsReceipt, productId, cancellationToken).ConfigureAwait(false);
        return plans.Any(p => p.IsMandatory);
    }
}
