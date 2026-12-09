// <copyright file="UpdateSchoolBookingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Changes a school booking that is not invoiced yet; it is priced again and its workshops are replaced.
/// </summary>
public sealed record UpdateSchoolBookingCommand : SchoolBookingFields, ICommand<SchoolBookingDto>, ITransactionalRequest
{
    /// <summary>Gets the booking.</summary>
    public Guid Id { get; init; }
}
