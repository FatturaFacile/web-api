// <copyright file="GetWaiverPageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Opens the public waiver page of a booking.
/// </summary>
/// <param name="Token">The public token of the booking link.</param>
/// <param name="Locale">The language asked for, the one of the request when empty.</param>
public sealed record GetWaiverPageQuery(string? Token, string? Locale) : IRequest<WaiverPageDto>;
