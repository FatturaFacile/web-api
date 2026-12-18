// <copyright file="RecognitionListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>The grid columns of the recognition and valuation lists.</summary>
public static class RecognitionListing
{
    /// <summary>Gets the columns of the revenue recognition runs.</summary>
    public static GridColumnMap<PrjRevenueRecognition> Recognitions { get; } = new GridColumnMap<PrjRevenueRecognition>()
        .Add("id", x => x.Id)
        .Add("accounting_period_date", x => x.AccountingPeriodDate)
        .Add("recognition_method", x => x.RecognitionMethod)
        .Add("cumulative_recognized_revenue", x => x.CumulativeRecognizedRevenue)
        .Add("contract_asset_balance", x => x.ContractAssetBalance)
        .Add("is_posted_to_gl", x => x.IsPostedToGl);

    /// <summary>Gets the columns of the work in progress valuation runs.</summary>
    public static GridColumnMap<PrjWipValuationRun> Runs { get; } = new GridColumnMap<PrjWipValuationRun>()
        .Add("id", x => x.Id)
        .Add("period_end_date", x => x.PeriodEndDate)
        .Add("project_id", x => x.ProjectId)
        .Add("valuation_method", x => x.ValuationMethod)
        .Add("recognized_revenue_to_date", x => x.RecognizedRevenueToDate)
        .Add("wip_asset_or_deferred_revenue_diff", x => x.WipAssetOrDeferredRevenueDiff);
}
