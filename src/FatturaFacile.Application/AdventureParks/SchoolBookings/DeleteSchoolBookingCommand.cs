// <copyright file="DeleteSchoolBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Deletes a draft school booking with its workshops.
/// </summary>
/// <param name="Id">The booking.</param>
public sealed record DeleteSchoolBookingCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
