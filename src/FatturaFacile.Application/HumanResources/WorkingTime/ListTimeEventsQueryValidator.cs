// <copyright file="ListTimeEventsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Validates <see cref="ListTimeEventsQuery"/>.</summary>
public sealed class ListTimeEventsQueryValidator : AbstractValidator<ListTimeEventsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTimeEventsQueryValidator"/> class.</summary>
    public ListTimeEventsQueryValidator()
    {
        this.Check<ListTimeEventsQuery>((query, failures) =>
        {
            if (query.From is { } from && query.To is { } to && to < from)
            {
                ContractRules.Add(failures, "to", "The to field must be a date after or equal to from.");
            }
        });
    }
}
