// <copyright file="CancelMeetingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Cancels a meeting that has not been held.</summary>
/// <param name="Id">The meeting.</param>
public sealed record CancelMeetingCommand(Guid Id) : IRequest<MeetingDto>;
