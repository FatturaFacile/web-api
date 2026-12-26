// <copyright file="ExportWorkflowSlaReportQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>Rules of <see cref="ExportWorkflowSlaReportQuery"/>.</summary>
public sealed class ExportWorkflowSlaReportQueryValidator : AbstractValidator<ExportWorkflowSlaReportQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportWorkflowSlaReportQueryValidator"/> class.</summary>
    public ExportWorkflowSlaReportQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (query.Format is not ("xlsx" or "pdf"))
            {
                ContractRules.Add(failures, "format", "The selected format is invalid.");
            }
        });
    }
}
