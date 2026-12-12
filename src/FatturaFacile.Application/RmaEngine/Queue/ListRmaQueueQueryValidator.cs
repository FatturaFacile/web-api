// <copyright file="ListRmaQueueQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// Validates <see cref="ListRmaQueueQuery"/>.
/// </summary>
public sealed class ListRmaQueueQueryValidator : AbstractValidator<ListRmaQueueQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListRmaQueueQueryValidator"/> class.
    /// </summary>
    public ListRmaQueueQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var failures = new List<ValidationFailure>();
            RmaQueueValidation.Check(failures, query.Filter);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
