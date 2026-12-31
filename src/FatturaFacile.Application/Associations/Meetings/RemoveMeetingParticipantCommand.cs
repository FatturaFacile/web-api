// <copyright file="RemoveMeetingParticipantCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Removes a participant before the meeting is held.</summary>
/// <param name="Id">The participant.</param>
public sealed record RemoveMeetingParticipantCommand(Guid Id) : IRequest;
