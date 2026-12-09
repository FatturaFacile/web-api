// <copyright file="ListTicketsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Validates the filters of the ticket list.
/// </summary>
public sealed class ListTicketsQueryValidator : AbstractValidator<ListTicketsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListTicketsQueryValidator"/> class.
    /// </summary>
    public ListTicketsQueryValidator()
    {
        _ = RuleFor(q => q.Date)
            .Must(ParkDay.IsValid)
            .WithMessage("The date field must match the format Y-m-d.")
            .OverridePropertyName("date");
        _ = RuleFor(q => q.Status)
            .Must(value => string.IsNullOrEmpty(value) || TicketStatuses.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
    }
}
