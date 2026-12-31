// <copyright file="DeleteMeetingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Deletes a draft meeting.</summary>
/// <param name="Id">The meeting.</param>
public sealed record DeleteMeetingCommand(Guid Id) : IRequest;
