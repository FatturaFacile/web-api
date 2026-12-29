// <copyright file="RevokeMeetingProxyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Revokes the proxy a participant granted.</summary>
/// <param name="ParticipantId">The participant who granted it.</param>
public sealed record RevokeMeetingProxyCommand(Guid ParticipantId) : IRequest<MeetingParticipantDto>;
