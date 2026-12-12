// <copyright file="PreviewRmaSettlementQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// Checks the body of a settlement preview.
/// </summary>
public sealed class PreviewRmaSettlementQueryValidator : AbstractValidator<PreviewRmaSettlementQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreviewRmaSettlementQueryValidator"/> class.
    /// </summary>
    public PreviewRmaSettlementQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var failures = new List<ValidationFailure>();
            RmaSettlementRules.Check(failures, query.Resolutions);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
