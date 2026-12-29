// <copyright file="CloseMeetingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Closes a held meeting.</summary>
/// <param name="Id">The meeting.</param>
public sealed record CloseMeetingCommand(Guid Id) : IRequest<MeetingDto>;
