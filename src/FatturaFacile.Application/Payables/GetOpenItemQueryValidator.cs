// <copyright file="GetOpenItemQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the query string of the open item detail: the rules of the Laravel "ShowOpenItemRequest".
/// </summary>
public sealed class GetOpenItemQueryValidator : AbstractValidator<GetOpenItemQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetOpenItemQueryValidator"/> class.
    /// </summary>
    public GetOpenItemQueryValidator()
    {
        _ = RuleFor(q => q.AsOf)
            .Must(value => PayableInputs.Day(value) is not null)
            .WithMessage("The as of field must be a valid date.")
            .When(q => !string.IsNullOrWhiteSpace(q.AsOf))
            .OverridePropertyName("as_of");
    }
}
