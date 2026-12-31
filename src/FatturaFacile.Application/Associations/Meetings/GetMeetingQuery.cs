// <copyright file="GetMeetingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Shows a meeting with agenda, attachments, participants and quorum.</summary>
/// <param name="Id">The meeting.</param>
public sealed record GetMeetingQuery(Guid Id) : IRequest<MeetingDto>;
