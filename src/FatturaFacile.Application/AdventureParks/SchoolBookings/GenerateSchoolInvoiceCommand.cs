// <copyright file="GenerateSchoolInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Generates the invoice of a confirmed or completed school trip and marks the booking invoiced.
/// </summary>
/// <param name="Id">The booking.</param>
public sealed record GenerateSchoolInvoiceCommand(Guid Id) : ICommand<SchoolBookingDto>, ITransactionalRequest;
