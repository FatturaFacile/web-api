// <copyright file="AllocationRunReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Builds the audit trail, the adjustments and the analytical postings of a run (Laravel "BabAllocationEngineService").</summary>
public static class AllocationRunReport
{
    /// <summary>Gets the audit trail with center codes.</summary>
    /// <param name="method">The algorithm.</param>
    /// <param name="inputs">The centers.</param>
    /// <param name="cascade">The allocation.</param>
    /// <returns>The trail.</returns>
    public static StepDownAuditDto Audit(string method, IReadOnlyList<CenterInput> inputs, CascadeResult cascade)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(cascade);
        var codes = inputs.ToDictionary(i => i.Center.Id, i => i.Center.Code);
        return new StepDownAuditDto(
            method,
            inputs.ToDictionary(i => i.Center.Id.ToString(), i => new CenterAmountDto(i.Center.Code, i.Primary), StringComparer.Ordinal),
            [.. cascade.Transfers.Select(t => new AuditTransferDto(codes[t.From], codes[t.To], t.Amount, t.Share, t.Step))],
            [.. inputs.Select(i => new CenterAmountDto(i.Center.Code, cascade.Gross[i.Center.Id]))],
            cascade.Unallocated);
    }

    /// <summary>Gets the imputed costs of the centers that have any.</summary>
    /// <param name="inputs">The centers.</param>
    /// <returns>The adjustments.</returns>
    public static IReadOnlyList<ImputedAdjustmentDto> Adjustments(IReadOnlyList<CenterInput> inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return [.. inputs.Where(i => i.Imputed.Total != 0m).Select(i => new ImputedAdjustmentDto(i.Center.Code, i.Imputed.Depreciation, i.Imputed.Interest, i.Imputed.Total))];
    }

    /// <summary>Gets the double entries: cost element to center, center to center, production center to work in progress.</summary>
    /// <param name="date">The last day of the period.</param>
    /// <param name="inputs">The centers.</param>
    /// <param name="cascade">The allocation.</param>
    /// <returns>The postings, without the null ones.</returns>
    public static IReadOnlyList<AnalyticalPostingDto> Postings(DateOnly date, IReadOnlyList<CenterInput> inputs, CascadeResult cascade)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(cascade);
        var postings = new List<AnalyticalPostingDto>();
        void Add(string kind, PostingSideDto debit, PostingSideDto credit, decimal amount)
        {
            if (amount != 0m)
            {
                postings.Add(new AnalyticalPostingDto(postings.Count + 1, date, kind, debit, credit, amount, kind));
            }
        }

        foreach (var input in inputs)
        {
            var element = string.IsNullOrEmpty(input.Center.GlAccountPrefix) ? "PRIMARY" : input.Center.GlAccountPrefix;
            Add("primary", Center(input.Center.Code), new PostingSideDto("cost_element", element), input.Center.FixedCostPool + input.Variable);
            Add("imputed", Center(input.Center.Code), new PostingSideDto("cost_element", "KALK"), input.Imputed.Total);
        }

        var codes = inputs.ToDictionary(i => i.Center.Id, i => i.Center.Code);
        foreach (var transfer in cascade.Transfers)
        {
            Add("secondary", Center(codes[transfer.To]), Center(codes[transfer.From]), transfer.Amount);
        }

        foreach (var input in inputs.Where(i => string.Equals(i.Center.Category, CostCenterCategories.ProductionDirect, StringComparison.Ordinal)))
        {
            Add("absorption", new PostingSideDto("cost_object", "WIP"), Center(input.Center.Code), cascade.Net[input.Center.Id]);
        }

        return postings;
    }

    private static PostingSideDto Center(string code) => new("cost_center", code);
}
