// <copyright file="GetMeetingQuorumQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Computes the quorum of a meeting.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Call">First or second; the one the meeting was held on by default.</param>
public sealed record GetMeetingQuorumQuery(Guid MeetingId, string? Call) : IRequest<MeetingQuorumDto>;
