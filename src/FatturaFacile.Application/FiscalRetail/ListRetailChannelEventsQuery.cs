// <copyright file="ListRetailChannelEventsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads the channel feed.</summary>
/// <param name="After">The last position seen.</param>
/// <param name="Type">The kind.</param>
/// <param name="Limit">The most events returned.</param>
/// <param name="Latest">Whether to return the newest events instead.</param>
public sealed record ListRetailChannelEventsQuery(int? After, string? Type, int? Limit, bool Latest) : IRequest<RetailChannelEventsDto>;
