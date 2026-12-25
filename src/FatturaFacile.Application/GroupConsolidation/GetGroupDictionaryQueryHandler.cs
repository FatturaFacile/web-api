// <copyright file="GetGroupDictionaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="GetGroupDictionaryQuery"/>.</summary>
/// <param name="companies">The companies.</param>
public sealed class GetGroupDictionaryQueryHandler(GroupCompanyDirectory companies)
    : IRequestHandler<GetGroupDictionaryQuery, GroupDictionaryDto>
{
    /// <inheritdoc/>
    public Task<GroupDictionaryDto> Handle(GetGroupDictionaryQuery request, CancellationToken cancellationToken) =>
        HandleCoreAsync(cancellationToken);

    private static IReadOnlyList<GroupOptionDto> Options(string group, IReadOnlyList<string> values) =>
        [.. values.Select(v => new GroupOptionDto { Value = v, LabelKey = "CONS.ENUM." + group + "." + v.ToUpperInvariant() })];

    private async Task<GroupDictionaryDto> HandleCoreAsync(CancellationToken cancellationToken) =>
        new()
        {
            Standards = Options("STANDARD", GroupConsolidationVocabulary.Standards),
            Currencies = GroupConsolidationVocabulary.PresentationCurrencies,
            NodeCurrencies = GroupConsolidationVocabulary.NodeCurrencies,
            Methods = Options("METHOD", GroupConsolidationVocabulary.Methods),
            Natures = Options("NATURE", GroupConsolidationVocabulary.Natures),
            Phases = Options("PHASE", GroupConsolidationVocabulary.Phases),
            Statuses = Options("STATUS", GroupConsolidationVocabulary.Statuses),
            IcTags = Options("IC_TAG", GroupConsolidationVocabulary.IcTags),
            RateTypes = Options("RATE_TYPE", GroupConsolidationVocabulary.RateTypes),
            LotKinds = Options("LOT_KIND", GroupConsolidationVocabulary.LotKinds),
            GoodwillPolicies = Options("GOODWILL_POLICY", GroupConsolidationVocabulary.GoodwillPolicies),
            Sections = Options("SECTION", GroupConsolidationVocabulary.Sections),
            Countries = GroupConsolidationVocabulary.Countries,
            Companies = await companies.ListAsync(cancellationToken).ConfigureAwait(false),
        };
}
