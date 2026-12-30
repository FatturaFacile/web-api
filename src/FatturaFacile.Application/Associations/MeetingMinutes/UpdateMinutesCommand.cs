// <copyright file="UpdateMinutesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Meetings;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Edits draft minutes.</summary>
/// <param name="Id">The minutes.</param>
/// <param name="Title">The new title, unchanged when absent.</param>
/// <param name="Body">The new text, unchanged when absent.</param>
public sealed record UpdateMinutesCommand(Guid Id, string? Title, string? Body)
    : IRequest<MinutesDto>;
