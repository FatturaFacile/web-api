// <copyright file="PayslipBatchListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>The grid columns of the payslip batches.</summary>
public static class PayslipBatchListing
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PayslipSplitBatch> Columns { get; } = new GridColumnMap<PayslipSplitBatch>()
        .Add("id", x => x.Id)
        .Add("original_filename", x => x.OriginalFilename)
        .Add("document_type", x => x.DocumentType)
        .Add("period_year", x => x.PeriodYear)
        .Add("period_month", x => x.PeriodMonth)
        .Add("status", x => x.Status)
        .Add("created_at", x => x.CreatedAt);
}
