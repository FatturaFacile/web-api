// <copyright file="PrintMeetingLettersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Prints the letters of the notice and records them as delivered on paper.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="ParticipantIds">Only these participants, everybody when empty.</param>
public sealed record PrintMeetingLettersCommand(Guid MeetingId, IReadOnlyList<Guid> ParticipantIds) : IRequest<AssociationFileDto>;
