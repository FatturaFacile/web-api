// <copyright file="CheckReleaseQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Validates <see cref="CheckReleaseQuery"/>.</summary>
public sealed class CheckReleaseQueryValidator : AbstractValidator<CheckReleaseQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CheckReleaseQueryValidator"/> class.</summary>
    public CheckReleaseQueryValidator()
    {
        this.Check((query, failures) =>
        {
            if (query.SourceType is not { Length: > 0 and <= 60 })
            {
                ContractRules.Add(failures, "source_type", "The source type field is required.");
            }

            if (query.SourceId is null)
            {
                ContractRules.Add(failures, "source_id", "The source id field must be a valid UUID.");
            }
        });
    }
}
