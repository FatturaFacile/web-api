// <copyright file="ListRetailChannelEventsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Validates <see cref="ListRetailChannelEventsQuery"/>.</summary>
public sealed class ListRetailChannelEventsQueryValidator : AbstractValidator<ListRetailChannelEventsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListRetailChannelEventsQueryValidator"/> class.</summary>
    public ListRetailChannelEventsQueryValidator()
    {
        _ = RuleFor(q => q.After).GreaterThanOrEqualTo(0).OverridePropertyName("after");
        _ = RuleFor(q => q.Type).MaximumLength(40).OverridePropertyName("type");
        _ = RuleFor(q => q.Limit).InclusiveBetween(1, 200).OverridePropertyName("limit");
    }
}
