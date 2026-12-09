// <copyright file="UpdateSchoolBookingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Validates the change of a school booking.
/// </summary>
public sealed class UpdateSchoolBookingCommandValidator : SchoolBookingFieldsValidator<UpdateSchoolBookingCommand>;
