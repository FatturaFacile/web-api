// <copyright file="ApproveMinutesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Meetings;
using MediatR;

namespace FatturaFacile.Application.Associations.MeetingMinutes;

/// <summary>Approves minutes: they get a number and become immutable.</summary>
/// <param name="Id">The minutes.</param>
public sealed record ApproveMinutesCommand(Guid Id)
    : IRequest<MinutesDto>;
