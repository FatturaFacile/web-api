// <copyright file="CompleteSchoolBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Completes a confirmed school booking after the visit.
/// </summary>
/// <param name="Id">The booking.</param>
public sealed record CompleteSchoolBookingCommand(Guid Id) : ICommand<SchoolBookingDto>, ITransactionalRequest;
