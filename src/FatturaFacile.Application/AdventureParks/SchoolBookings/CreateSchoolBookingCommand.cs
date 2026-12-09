// <copyright file="CreateSchoolBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Books a school trip as a draft: it is priced and the picnic seats are checked against the capacity of the day.
/// </summary>
public sealed record CreateSchoolBookingCommand : SchoolBookingFields, ICommand<SchoolBookingDto>, ITransactionalRequest;
