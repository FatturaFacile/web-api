// <copyright file="GrantMeetingProxyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Records the proxy an absent participant gives to another.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="GrantorParticipantId">Who gives the proxy.</param>
/// <param name="HolderParticipantId">Who receives it.</param>
public sealed record GrantMeetingProxyCommand(Guid MeetingId, Guid? GrantorParticipantId, Guid? HolderParticipantId) : IRequest<MeetingParticipantDto>;
