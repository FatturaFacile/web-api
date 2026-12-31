// <copyright file="GetMinutesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Meetings;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Shows minutes.</summary>
/// <param name="Id">The minutes.</param>
public sealed record GetMinutesQuery(Guid Id)
    : IRequest<MinutesDto>;
