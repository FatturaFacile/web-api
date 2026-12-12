// <copyright file="GetRmaSummaryQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// Validates <see cref="GetRmaSummaryQuery"/>.
/// </summary>
public sealed class GetRmaSummaryQueryValidator : AbstractValidator<GetRmaSummaryQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetRmaSummaryQueryValidator"/> class.
    /// </summary>
    public GetRmaSummaryQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var failures = new List<ValidationFailure>();
            RmaQueueValidation.Check(failures, query.Filter.WithoutStatus());
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
