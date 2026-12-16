// <copyright file="ListLedgerEntriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Ledger;

/// <summary>Validates <see cref="ListLedgerEntriesQuery"/>.</summary>
public sealed class ListLedgerEntriesQueryValidator : AbstractValidator<ListLedgerEntriesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListLedgerEntriesQueryValidator"/> class.</summary>
    public ListLedgerEntriesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            var filter = query.Filter;
            _ = QueryRules.Date(failures, "date_from", filter.DateFrom);
            _ = QueryRules.Date(failures, "date_to", filter.DateTo);
            QueryRules.WholeNumber(failures, "fiscal_year", filter.FiscalYear, required: false, int.MinValue, int.MaxValue);
            QueryRules.WholeNumber(failures, "fiscal_month", filter.FiscalMonth, required: false, 1, 12);
            QueryRules.Uuid(failures, "cost_center_id", filter.CostCenterId);
            QueryRules.Uuid(failures, "job_id", filter.JobId);
            QueryRules.OneOf(failures, "nature_type", filter.NatureType, ControllingContract.Natures);
            QueryRules.OneOf(failures, "source_type", filter.SourceType, ControllingContract.SourceTypes);
            QueryRules.Uuid(failures, "allocation_run_id", filter.AllocationRunId);
        });
    }
}
