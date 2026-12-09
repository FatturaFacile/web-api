// <copyright file="CreateSchoolBookingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Validates a new school booking.
/// </summary>
public sealed class CreateSchoolBookingCommandValidator : SchoolBookingFieldsValidator<CreateSchoolBookingCommand>;
