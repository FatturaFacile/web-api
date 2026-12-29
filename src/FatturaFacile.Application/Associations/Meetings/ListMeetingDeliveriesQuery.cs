// <copyright file="ListMeetingDeliveriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Lists the deliveries of the notice of a meeting, the latest first.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListMeetingDeliveriesQuery(Guid MeetingId, GridRequest Grid) : IRequest<GridResult<MeetingDeliveryDto>>;
