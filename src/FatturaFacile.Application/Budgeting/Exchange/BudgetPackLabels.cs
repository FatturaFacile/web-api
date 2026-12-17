// <copyright file="BudgetPackLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>The translated sheet titles, headers and values of the executive pack.</summary>
public sealed class BudgetPackLabels
{
    private const string Prefix = "budgetingApi.pack.";

    private readonly IReadOnlyDictionary<string, string> _labels;

    private BudgetPackLabels(IReadOnlyDictionary<string, string> labels)
    {
        _labels = labels;
    }

    /// <summary>Gets the English texts by key, without the "budgetingApi.pack." prefix.</summary>
    public static IReadOnlyDictionary<string, string> English { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["sheet.summary"] = "Summary",
        ["sheet.breakdown"] = "Breakdown",
        ["sheet.versions"] = "Versions",
        ["sheet.rolling"] = "Rolling forecast",
        ["sheet.variance_account"] = "Variance by account",
        ["sheet.variance_cost_center"] = "Variance by cost center",
        ["sheet.volume_price"] = "Volume and price",
        ["field.item"] = "Item",
        ["field.value"] = "Value",
        ["field.version"] = "Version",
        ["field.fiscal_year"] = "Fiscal year",
        ["field.type"] = "Type",
        ["field.status"] = "Status",
        ["field.currency"] = "Currency",
        ["field.approved_at"] = "Approved on",
        ["field.through_period"] = "Through period",
        ["field.budget"] = "Budget",
        ["field.actual"] = "Actual",
        ["field.variance"] = "Variance",
        ["field.variance_percent"] = "Variance %",
        ["field.account"] = "Account",
        ["field.account_name"] = "Account name",
        ["field.cost_center"] = "Cost center",
        ["field.project"] = "Project",
        ["field.total"] = "Total",
        ["field.scenario"] = "Scenario",
        ["field.revision"] = "Revision",
        ["field.reason"] = "Reason",
        ["field.period"] = "Period",
        ["field.forecast"] = "Forecast",
        ["field.code"] = "Code",
        ["field.name"] = "Name",
        ["field.traffic_light"] = "Traffic light",
        ["field.volume_variance"] = "Volume variance",
        ["field.price_variance"] = "Price variance",
        ["field.decomposable"] = "Decomposable",
        ["type.budget"] = "Budget",
        ["type.revised"] = "Revised budget",
        ["type.forecast"] = "Forecast",
        ["type.rolling_forecast"] = "Rolling forecast",
        ["type.scenario"] = "Scenario",
        ["status.draft"] = "Draft",
        ["status.submitted"] = "Submitted",
        ["status.approved"] = "Approved",
        ["status.locked"] = "Locked",
        ["scenario.best_case"] = "Best case",
        ["scenario.worst_case"] = "Worst case",
        ["scenario.custom"] = "Custom",
        ["light.green"] = "Green",
        ["light.amber"] = "Amber",
        ["light.red"] = "Red",
        ["sheet.rules"] = "Spend rules",
        ["sheet.commitments"] = "Commitments",
        ["sheet.overrides"] = "Overrides",
        ["field.mode"] = "Mode",
        ["field.threshold"] = "Threshold %",
        ["field.stages"] = "Stages",
        ["field.active"] = "Active",
        ["field.source"] = "Document",
        ["field.number"] = "Number",
        ["field.date"] = "Date",
        ["field.amount"] = "Amount",
        ["field.open_amount"] = "Open amount",
        ["field.scope"] = "Scope",
        ["field.requested"] = "Requested",
        ["field.approved"] = "Approved",
        ["field.decision_comment"] = "Decision comment",
        ["field.decided_at"] = "Decided on",
        ["field.valid_until"] = "Valid until",
        ["mode.allow"] = "Allow",
        ["mode.warning"] = "Warning",
        ["mode.hard_block"] = "Hard block",
        ["source.requisition"] = "Purchase requisition",
        ["source.purchase_order"] = "Purchase order",
        ["scope.document"] = "Document",
        ["scope.allowance"] = "Allowance",
        ["override_status.pending"] = "Pending",
        ["override_status.approved"] = "Approved",
        ["override_status.rejected"] = "Rejected",
        ["override_status.cancelled"] = "Cancelled",
        ["override_status.consumed"] = "Consumed",
        ["yes"] = "Yes",
        ["no"] = "No",
    };

    /// <summary>Gets a text.</summary>
    /// <param name="key">The key without prefix.</param>
    public string this[string key] => _labels.TryGetValue(key, out var text) ? text : key;

    /// <summary>Translates every text in the current language.</summary>
    /// <param name="translator">The translator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The labels.</returns>
    public static Task<BudgetPackLabels> LoadAsync(ITranslator translator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(translator);
        return LoadCoreAsync(translator, cancellationToken);
    }

    private static async Task<BudgetPackLabels> LoadCoreAsync(ITranslator translator, CancellationToken cancellationToken)
    {
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, english) in English)
        {
            labels[key] = await translator.TranslateAsync(Prefix + key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) ?? english;
        }

        return new BudgetPackLabels(labels);
    }
}
