// <copyright file="GetDockBookingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get dock booking.</summary>
/// <param name="Id">The id.</param>
public sealed record GetDockBookingQuery(Guid Id) : IQuery<DockAppointmentDto>;
