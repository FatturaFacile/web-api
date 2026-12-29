// <copyright file="SaveMeetingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Prepares a meeting or updates one that is not held yet.</summary>
/// <param name="Id">The meeting to update, <see langword="null"/> to prepare one.</param>
/// <param name="Fields">The values.</param>
public sealed record SaveMeetingCommand(Guid? Id, MeetingFields Fields) : IRequest<MeetingDto>;
