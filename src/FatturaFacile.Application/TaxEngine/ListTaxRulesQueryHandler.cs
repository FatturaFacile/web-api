// <copyright file="ListTaxRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Handles <see cref="ListTaxRulesQuery"/>.</summary>
/// <param name="reference">The codes and rules.</param>
public sealed class ListTaxRulesQueryHandler(TaxReferenceReader reference) : IRequestHandler<ListTaxRulesQuery, IReadOnlyList<TaxRuleDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<TaxRuleDto>> Handle(ListTaxRulesQuery request, CancellationToken cancellationToken)
    {
        var language = TaxDeterminationService.RequestLocale().Language;
        var rules = await reference.RulesAsync(cancellationToken).ConfigureAwait(false);
        return rules.Select(r => new TaxRuleDto(
            r.Id,
            r.Key,
            r.Priority,
            r.SellerCountry,
            r.ShipFromCountry,
            r.ShipToCountry,
            r.BuyerType,
            r.ProductGroup,
            r.RequiresOssExceeded,
            r.RequiresMailOrderExceeded,
            r.RequiresValidVies,
            r.MaxConsignmentValueEur,
            r.VatCode,
            r.RateResolution,
            r.Regime,
            TaxTexts.List(r.Flags),
            r.IsActive,
            r.TenantId is null,
            TaxTexts.Pick(TaxTexts.Map(r.Names), language) ?? r.Key,
            TaxTexts.Pick(TaxTexts.Map(r.Explanations), language) ?? string.Empty)).ToList();
    }
}
