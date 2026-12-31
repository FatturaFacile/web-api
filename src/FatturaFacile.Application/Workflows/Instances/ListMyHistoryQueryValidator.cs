// <copyright file="ListMyHistoryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Workflows;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Rules of the history filters.</summary>
public sealed class ListMyHistoryQueryValidator : AbstractValidator<ListMyHistoryQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListMyHistoryQueryValidator"/> class.</summary>
    public ListMyHistoryQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WorkflowQueryRules.OneOf(failures, "decision", query.Decision, [WorkflowDecisionTypes.Approved, WorkflowDecisionTypes.Rejected]);
            var from = WorkflowQueryRules.Date(failures, "from", query.From);
            var to = WorkflowQueryRules.Date(failures, "to", query.To);
            if (from is not null && to is not null && to < from)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }

            WorkflowQueryRules.PageSize(failures, query.PerPage);
        });
    }
}
