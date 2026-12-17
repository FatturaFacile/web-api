// <copyright file="GetPlmDictionaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.Plm.Dictionary;

/// <summary>Reads the PLM dictionary.</summary>
/// <param name="translator">The translator.</param>
public sealed class GetPlmDictionaryQueryHandler(ITranslator translator)
    : IRequestHandler<GetPlmDictionaryQuery, PlmDictionaryDto>
{
    /// <inheritdoc/>
    public Task<PlmDictionaryDto> Handle(GetPlmDictionaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlmDictionaryDto> HandleCoreAsync(GetPlmDictionaryQuery request, CancellationToken cancellationToken)
    {
        var locale = LocaleCode.ResolveBestMatch(request.Locale) ?? LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default;
        string[] prefixes = ["PLM.", "NAV.PLM_", "PAGE_TITLE.PLM_"];
        var bundle = await translator.GetBundleAsync(locale, group: null, cancellationToken).ConfigureAwait(false);
        return new PlmDictionaryDto
        {
            Locale = locale.Value,
            Translations = bundle
                .Where(pair => Array.Exists(prefixes, prefix => pair.Key.StartsWith(prefix, StringComparison.Ordinal)))
                .ToDictionary(pair => pair.Key, pair => pair.Value, StringComparer.Ordinal),
            Enums = new PlmEnumsDto
            {
                LifecycleStates = PlmVocabulary.LifecycleStates,
                WorkflowStages = PlmVocabulary.WorkflowStages,
                ChangeReasons = PlmVocabulary.ChangeReasons,
                StockDispositionRules = PlmVocabulary.StockDispositionRules,
                ApprovalDepartments = PlmVocabulary.ApprovalDepartments,
                CadSourceSystems = PlmVocabulary.CadSourceSystems,
                DocumentCategories = PlmVocabulary.DocumentCategories,
                DocumentStatuses = PlmVocabulary.DocumentStatuses,
                DocumentExtensions = PlmVocabulary.DocumentExtensions,
            },
        };
    }
}
