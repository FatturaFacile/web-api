// <copyright file="DossierTableLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The tables of each section of a dossier export, before translation.</summary>
public static class DossierTableLayout
{
    /// <summary>The Italian tables.</summary>
    public const string Italy = "it";

    /// <summary>The Swiss tables.</summary>
    public const string Switzerland = "ch";

    /// <summary>The invoice schedule.</summary>
    public const string Schedule = "schedule";

    /// <summary>Every table.</summary>
    public const string All = "all";

    /// <summary>Gets the sections.</summary>
    public static IReadOnlyList<string> Sections { get; } = [All, Italy, Switzerland, Schedule];

    /// <summary>Gets the tables of a section.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="section">The section.</param>
    /// <returns>The table codes, their columns and their rows.</returns>
    public static IReadOnlyList<(string Name, IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<object?>> Rows)> Of(DossierDto dossier, string section)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        var tables = new List<(string, IReadOnlyList<string>, IReadOnlyList<IReadOnlyList<object?>>)>();

        void Add<T>(string name, IEnumerable<T> rows, params (string Column, Func<T, object?> Value)[] columns) =>
            tables.Add((name, [.. columns.Select(c => c.Column)], [.. rows.Select(row => (IReadOnlyList<object?>)[.. columns.Select(c => c.Value(row))])]));

        if (Includes(section, Italy))
        {
            var file = dossier.ItCountryFile;
            Add("it_entities", file.EntityStructure, ("role", r => r.Role), ("name", r => r.Name), ("country", r => r.Country), ("currency", r => r.Currency), ("vat_number", r => r.VatNumber));
            Add(
                "it_transactions",
                file.Transactions,
                ("contract_code", r => r.ContractCode),
                ("title", r => r.Title),
                ("service_category", r => r.ServiceCategory),
                ("tp_method", r => r.TpMethod),
                ("jurisdiction_axis", r => r.JurisdictionAxis),
                ("markup_percentage", r => r.MarkupPercentage),
                ("recharge_amount", r => r.RechargeAmount),
                ("currency", r => r.Currency));
            Add(
                "it_reconciliation",
                file.CostBaseReconciliation,
                ("contract_code", r => r.ContractCode),
                ("total_costs", r => r.TotalCosts),
                ("excluded_shareholder", r => r.ExcludedShareholder),
                ("pass_through", r => r.PassThrough),
                ("eligible_base", r => r.EligibleBase),
                ("markup", r => r.Markup),
                ("recharge", r => r.Recharge),
                ("driver", r => r.Driver),
                ("driver_share_pct", r => r.DriverSharePct));
            Add(
                "it_pli",
                file.PliBenchmarks,
                ("contract_code", r => r.ContractCode),
                ("indicator", r => r.Indicator),
                ("value", r => r.Value),
                ("q1", r => r.Q1),
                ("median", r => r.Median),
                ("q3", r => r.Q3),
                ("status", r => r.Status));
        }

        if (Includes(section, Switzerland))
        {
            var file = dossier.ChEstvDossier;
            Add("ch_benefit_test", file.BenefitTest, ("contract_code", r => r.ContractCode), ("description", r => r.Description), ("verified", r => r.Verified ? 1 : 0));
            Add(
                "ch_service_delivery",
                file.ServiceDelivery,
                ("contract_code", r => r.ContractCode),
                ("cost_entries", r => r.CostEntries),
                ("cost_sources", r => string.Join(", ", r.CostSources)),
                ("period_start", r => Day(r.PeriodStart)),
                ("period_end", r => Day(r.PeriodEnd)),
                ("total_costs", r => r.TotalCosts));
            Add("ch_duplicates", file.DuplicateServices, ("contract_code", r => r.ContractCode), ("source_reference_id", r => r.SourceReferenceId), ("other_run_code", r => r.OtherRunCode));
            Add(
                "ch_arm_length",
                file.ArmLengthDefense,
                ("contract_code", r => r.ContractCode),
                ("indicator", r => r.Indicator),
                ("value", r => r.Value),
                ("q1", r => r.Q1),
                ("median", r => r.Median),
                ("q3", r => r.Q3),
                ("status", r => r.Status),
                ("markup_percentage", r => r.MarkupPercentage));
            Add(
                "ch_withholding",
                [file.WithholdingTaxRisk],
                ("rate", r => r.Rate),
                ("at_risk_amount", r => r.AtRiskAmount),
                ("exposure_amount", r => r.ExposureAmount),
                ("currency", r => r.Currency),
                ("reasons", r => string.Join(", ", r.Reasons)));
        }

        if (Includes(section, Schedule))
        {
            Add(
                "schedule",
                dossier.BenefitTestEvidence.InvoiceSchedule,
                ("contract_code", r => r.ContractCode),
                ("invoice_number", r => r.InvoiceNumber),
                ("net_amount", r => r.NetAmount),
                ("currency", r => r.Currency),
                ("status", r => r.Status));
        }

        return tables;
    }

    /// <summary>Writes a cell as text.</summary>
    /// <param name="value">The cell.</param>
    /// <returns>The text.</returns>
    public static string Text(object? value) => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;

    private static bool Includes(string section, string part) =>
        string.Equals(section, All, StringComparison.Ordinal) || string.Equals(section, part, StringComparison.Ordinal);

    private static string? Day(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
