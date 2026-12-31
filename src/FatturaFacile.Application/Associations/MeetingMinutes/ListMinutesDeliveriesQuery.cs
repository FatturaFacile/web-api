// <copyright file="ListMinutesDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Lists the distribution of minutes per recipient.</summary>
/// <param name="Id">The minutes.</param>
/// <param name="Grid">The page.</param>
public sealed record ListMinutesDeliveriesQuery(Guid Id, GridRequest Grid)
    : IRequest<GridResult<MeetingDeliveryDto>>;
