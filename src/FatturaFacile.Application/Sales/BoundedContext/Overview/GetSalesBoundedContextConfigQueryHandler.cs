// <copyright file="GetSalesBoundedContextConfigQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Sales.BoundedContext;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.Overview;

/// <summary>
/// Handles <see cref="GetSalesBoundedContextConfigQuery"/> (Laravel "SalesBoundedContextConfigController::show"): the texts come
/// from the translations table (group "sales_bounded_context", keys "ui.*", "statuses.*" and "presets.*") in the language of the
/// caller, and every option list pairs the codes of an enum with the label of its status key (the code when untranslated).
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class GetSalesBoundedContextConfigQueryHandler(ITranslator translator) : IRequestHandler<GetSalesBoundedContextConfigQuery, SbcConfigDto>
{
    private const string Group = "sales_bounded_context";
    private const string UiPrefix = Group + ".ui.";
    private const string StatusPrefix = Group + ".statuses.";
    private const string PresetPrefix = Group + ".presets.";

    /// <inheritdoc/>
    public Task<SbcConfigDto> Handle(GetSalesBoundedContextConfigQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static IReadOnlyDictionary<string, string> Section(IReadOnlyDictionary<string, string> bundle, string prefix) =>
        bundle.Where(pair => pair.Key.StartsWith(prefix, StringComparison.Ordinal))
            .ToDictionary(pair => pair.Key[prefix.Length..], pair => pair.Value, StringComparer.Ordinal);

    private static IReadOnlyList<SbcOptionDto> Options(IReadOnlyList<string> codes, IReadOnlyDictionary<string, string> labels) =>
        [.. codes.Select(code => new SbcOptionDto(code, labels.TryGetValue(code, out var label) ? label : code))];

    private async Task<SbcConfigDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var locale = LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default;
        var bundle = await translator.GetBundleAsync(locale, Group, cancellationToken).ConfigureAwait(false);
        var statuses = Section(bundle, StatusPrefix);
        return new SbcConfigDto(
            Section(bundle, UiPrefix),
            Section(bundle, PresetPrefix),
            Options(CustomerHierarchyRoles.Values, statuses),
            Options(InsolvencyRiskStatuses.Values, statuses),
            Options(LeadLifecycleStages.Values, statuses),
            Options(ForecastCategories.Values, statuses),
            Options(ElectronicSignatureStandards.Values, statuses),
            Options(SubscriptionLifecycleActions.Values, statuses),
            Options(CommissionAccrualBases.Values, statuses),
            Options(PortalPaymentProviders.Values, statuses),
            Options(RfmSegmentCodes.Values, statuses),
            Options(TenderProcurementFrameworks.Values, statuses),
            Options(BStockConditionGrades.Values, statuses),
            Options(NpsRespondentCategories.Values, statuses),
            Options(WelfareFiscalRegimes.Values, statuses));
    }
}
