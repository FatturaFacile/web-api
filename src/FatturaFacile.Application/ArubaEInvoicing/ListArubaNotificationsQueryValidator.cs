// <copyright file="ListArubaNotificationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Validates <see cref="ListArubaNotificationsQuery"/>.</summary>
public sealed class ListArubaNotificationsQueryValidator : AbstractValidator<ListArubaNotificationsQuery>
{
    private const int MaxSearch = 100;
    private const int MaxPerPage = 100;

    /// <summary>Initializes a new instance of the <see cref="ListArubaNotificationsQueryValidator"/> class.</summary>
    public ListArubaNotificationsQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Direction is { } direction && !ArubaDirections.All.Contains(direction, StringComparer.Ordinal))
            {
                context.AddFailure("direction", "The selected direction is invalid.");
            }

            if (query.Type is { } type && !ArubaNotificationTypes.All.Contains(type, StringComparer.Ordinal))
            {
                context.AddFailure("type", "The selected type is invalid.");
            }

            if (query.Search is { Length: > MaxSearch })
            {
                context.AddFailure("search", "The search field must not be greater than 100 characters.");
            }

            if (query.Grid.PerPage is < 1 or > MaxPerPage)
            {
                context.AddFailure("per_page", "The per page field must be between 1 and 100.");
            }
        });
    }
}
