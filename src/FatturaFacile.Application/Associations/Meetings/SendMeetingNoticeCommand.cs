// <copyright file="SendMeetingNoticeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Sends the notice of a meeting on a messaging channel.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Mode">Everybody, the ones not reached or a selection.</param>
/// <param name="MemberIds">The selection.</param>
public sealed record SendMeetingNoticeCommand(Guid MeetingId, string? Channel, string? Mode, IReadOnlyList<Guid>? MemberIds) : IRequest<IReadOnlyList<MeetingDeliveryDto>>;
