// <copyright file="ListMyTasksQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Rules of the inbox filters.</summary>
public sealed class ListMyTasksQueryValidator : AbstractValidator<ListMyTasksQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListMyTasksQueryValidator"/> class.</summary>
    public ListMyTasksQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WorkflowQueryRules.OneOf(failures, "state", query.State, WorkflowTaskStates.All);
            if (query.DefinitionCode is { Length: > 100 })
            {
                ContractRules.Add(failures, "definition_code", "The definition code field must not be greater than 100 characters.");
            }

            if (query.ApprovableType is { Length: > 255 })
            {
                ContractRules.Add(failures, "approvable_type", "The approvable type field must not be greater than 255 characters.");
            }

            WorkflowQueryRules.PageSize(failures, query.PerPage);
        });
    }
}
