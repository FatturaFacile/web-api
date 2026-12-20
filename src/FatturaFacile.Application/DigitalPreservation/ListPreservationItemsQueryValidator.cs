// <copyright file="ListPreservationItemsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Checks the filters of the list of the documents kept in the batches.</summary>
public sealed class ListPreservationItemsQueryValidator : AbstractValidator<ListPreservationItemsQuery>
{
    /// <summary>The longest search text.</summary>
    public const int MaxSearchLength = 100;

    /// <summary>Initializes a new instance of the <see cref="ListPreservationItemsQueryValidator"/> class.</summary>
    public ListPreservationItemsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Search is { Length: > MaxSearchLength })
            {
                context.AddFailure("search", $"The search field must not be greater than {MaxSearchLength} characters.");
            }

            if (query.Grid.PerPage is < 1 or > 100)
            {
                context.AddFailure("per_page", "The per page field must not be greater than 100.");
            }
        });
    }
}
