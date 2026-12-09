// <copyright file="ListSchoolBookingsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Validates the filter of the list of school bookings.
/// </summary>
public sealed class ListSchoolBookingsQueryValidator : AbstractValidator<ListSchoolBookingsQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ListSchoolBookingsQueryValidator"/> class.
    /// </summary>
    public ListSchoolBookingsQueryValidator()
    {
        _ = RuleFor(q => q.Status)
            .Must(status => string.IsNullOrEmpty(status) || SchoolBookingStatuses.All.Contains(status, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.")
            .OverridePropertyName("status");
    }
}
