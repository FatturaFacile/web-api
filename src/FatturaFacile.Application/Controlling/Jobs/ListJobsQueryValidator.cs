// <copyright file="ListJobsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Validates <see cref="ListJobsQuery"/>.</summary>
public sealed class ListJobsQueryValidator : AbstractValidator<ListJobsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListJobsQueryValidator"/> class.</summary>
    public ListJobsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.OneOf(failures, "status", query.Filter.Status, ControllingContract.JobStatuses);
            QueryRules.Uuid(failures, "cost_center_id", query.Filter.CostCenterId);
        });
    }
}
