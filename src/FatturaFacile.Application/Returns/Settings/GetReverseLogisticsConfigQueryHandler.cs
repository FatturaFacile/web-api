// <copyright file="GetReverseLogisticsConfigQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using MediatR;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Handles <see cref="GetReverseLogisticsConfigQuery"/> (Laravel "ReverseLogisticsConfigController::show"): the rules of the
/// company and the backend-seeded labels of the reasons, the grades and the tax rules, in the language of the request.
/// </summary>
/// <param name="provider">The settings provider.</param>
/// <param name="reader">The settings reader.</param>
/// <param name="translator">The translator.</param>
public sealed class GetReverseLogisticsConfigQueryHandler(ReturnsSettingsProvider provider, ReturnsSettingsReader reader, ITranslator translator)
    : IRequestHandler<GetReverseLogisticsConfigQuery, ReverseLogisticsConfigDto>
{
    /// <inheritdoc/>
    public Task<ReverseLogisticsConfigDto> Handle(GetReverseLogisticsConfigQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ReverseLogisticsConfigDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var setting = await provider.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var reasons = await reader.ReasonsAsync(activeOnly: true, cancellationToken).ConfigureAwait(false);

        var reasonViews = new List<ReverseLogisticsReasonDto>(reasons.Count);
        foreach (var reason in reasons)
        {
            var label = await TextAsync("returns_rl.reasons." + reason.Code, reason.Label, cancellationToken).ConfigureAwait(false);
            reasonViews.Add(new ReverseLogisticsReasonDto(reason.Code, label, reason.IsDefect));
        }

        var grades = new List<ReverseLogisticsGradeDto>
        {
            new("grade_a", await TextAsync("returns_rl.grades.grade_a", "Grade A", cancellationToken).ConfigureAwait(false), "restock_primary", 0m),
            new("grade_b", await TextAsync("returns_rl.grades.grade_b", "Grade B", cancellationToken).ConfigureAwait(false), "convert_b_stock", setting.OutletDevaluationGradeBPercent),
            new("grade_c", await TextAsync("returns_rl.grades.grade_c", "Grade C", cancellationToken).ConfigureAwait(false), "convert_b_stock", setting.OutletDevaluationGradeCPercent),
            new("scrap_or_supplier", await TextAsync("returns_rl.grades.scrap_or_supplier", "Scrap or return to supplier", cancellationToken).ConfigureAwait(false), "return_to_supplier", 100m),
        };

        var taxRules = new ReverseLogisticsTaxRulesDto(
            await TextAsync("returns_rl.tax_rules.it_art26_summary", string.Empty, cancellationToken).ConfigureAwait(false),
            await TextAsync("returns_rl.tax_rules.it_art26_n2_2_explanation", string.Empty, cancellationToken).ConfigureAwait(false),
            await TextAsync("returns_rl.tax_rules.ch_art41_summary", string.Empty, cancellationToken).ConfigureAwait(false));

        var rules = new ReverseLogisticsSettingsDto(
            setting.ReturnWindowDays,
            setting.WarrantyWindowDays,
            setting.DefaultRestockingFeePercent,
            setting.AdvanceReplacementSlaDays,
            setting.OutletDevaluationGradeBPercent,
            setting.OutletDevaluationGradeCPercent);
        return new ReverseLogisticsConfigDto(rules, reasonViews, grades, taxRules);
    }

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken)
    {
        var text = await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false);
        return string.IsNullOrEmpty(text) || string.Equals(text, key, StringComparison.Ordinal) ? fallback : text;
    }
}
