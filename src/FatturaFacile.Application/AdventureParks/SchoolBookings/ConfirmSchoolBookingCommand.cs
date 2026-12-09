// <copyright file="ConfirmSchoolBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Confirms a draft school booking.
/// </summary>
/// <param name="Id">The booking.</param>
public sealed record ConfirmSchoolBookingCommand(Guid Id) : ICommand<SchoolBookingDto>, ITransactionalRequest;
