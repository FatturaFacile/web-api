// <copyright file="ListRmaSourcesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Validates <see cref="ListRmaSourcesQuery"/>: the customer is required and is an identifier.
/// </summary>
public sealed class ListRmaSourcesQueryValidator : AbstractValidator<ListRmaSourcesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListRmaSourcesQueryValidator"/> class.
    /// </summary>
    public ListRmaSourcesQueryValidator()
    {
        _ = RuleFor(q => q.ContactId)
            .NotEmpty().WithMessage("The contact id field is required.")
            .Must(value => Guid.TryParse(value, out _)).WithMessage("The contact id field must be a valid UUID.");
    }
}
