// <copyright file="HoldMeetingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Opens a convened meeting on the first or second call.</summary>
/// <param name="Id">The meeting.</param>
/// <param name="Call">first or second.</param>
public sealed record HoldMeetingCommand(Guid Id, string? Call) : IRequest<MeetingDto>;
