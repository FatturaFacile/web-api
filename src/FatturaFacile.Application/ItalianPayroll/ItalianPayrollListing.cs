// <copyright file="ItalianPayrollListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ItalianPayroll;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The columns of the lists of the Italian payroll a grid can sort and filter by.</summary>
public static class ItalianPayrollListing
{
    /// <summary>Gets the columns of the periods.</summary>
    public static GridColumnMap<ItalianPayrollPeriod> Periods { get; } = new GridColumnMap<ItalianPayrollPeriod>()
        .Add("id", x => x.Id)
        .Add("legal_entity_id", x => x.LegalEntityId)
        .Add("year", x => x.Year)
        .Add("month", x => x.Month)
        .Add("include_tredicesima", x => x.IncludeTredicesima)
        .Add("include_quattordicesima", x => x.IncludeQuattordicesima)
        .Add("status", x => x.Status)
        .Add("export_format", x => x.ExportFormat)
        .Add("validated_at", x => x.ValidatedAt)
        .Add("exported_at", x => x.ExportedAt)
        .Add("paid_at", x => x.PaidAt);
}
