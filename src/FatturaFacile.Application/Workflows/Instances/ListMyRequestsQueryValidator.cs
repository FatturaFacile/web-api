// <copyright file="ListMyRequestsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Workflows;
using FluentValidation;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Rules of the own requests.</summary>
public sealed class ListMyRequestsQueryValidator : AbstractValidator<ListMyRequestsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListMyRequestsQueryValidator"/> class.</summary>
    public ListMyRequestsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            WorkflowQueryRules.OneOf(failures, "status", query.Status, WorkflowInstanceStatuses.All);
            WorkflowQueryRules.PageSize(failures, query.PerPage);
        });
    }
}
