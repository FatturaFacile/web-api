// <copyright file="ListMrpRunsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.MrpPlanning;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.MrpPlanning.Runs;

/// <summary>Checks the run filters.</summary>
public sealed class ListMrpRunsQueryValidator : AbstractValidator<ListMrpRunsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListMrpRunsQueryValidator"/> class.</summary>
    public ListMrpRunsQueryValidator()
    {
        this.Check((request, failures) =>
        {
            if (request.Status is not null && !MrpVocabulary.RunStatuses.Contains(request.Status, StringComparer.Ordinal))
            {
                failures.Add(new ValidationFailure("status", "The selected status is invalid."));
            }
        });
    }
}
