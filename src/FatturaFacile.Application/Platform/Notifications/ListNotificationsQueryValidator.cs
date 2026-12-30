// <copyright file="ListNotificationsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The rules of <see cref="ListNotificationsQuery"/>.</summary>
public sealed class ListNotificationsQueryValidator : AbstractValidator<ListNotificationsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListNotificationsQueryValidator"/> class.</summary>
    public ListNotificationsQueryValidator()
    {
        _ = RuleFor(q => q.Page).InclusiveBetween(1, 1_000_000).OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).InclusiveBetween(1, 100).OverridePropertyName("per_page");
    }
}
