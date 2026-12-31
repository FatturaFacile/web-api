// <copyright file="CreateMeetingMinutesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Generates the draft minutes of a held meeting.</summary>
/// <param name="MeetingId">The meeting.</param>
public sealed record CreateMeetingMinutesCommand(Guid MeetingId) : IRequest<MinutesDto>;
