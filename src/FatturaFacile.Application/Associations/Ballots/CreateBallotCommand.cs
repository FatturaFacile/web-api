// <copyright file="CreateBallotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Prepares a ballot of a meeting.</summary>
/// <param name="MeetingId">The meeting.</param>
/// <param name="Question">The question.</param>
/// <param name="Options">The options; yes, no and abstain when not given.</param>
/// <param name="IsSecret">Secret ballot.</param>
/// <param name="MajorityRule">simple, absolute or qualified.</param>
/// <param name="QualifiedPercent">The qualified share.</param>
/// <param name="AgendaItemId">The point of the agenda.</param>
public sealed record CreateBallotCommand(
    Guid MeetingId,
    string? Question,
    IReadOnlyList<string>? Options,
    bool? IsSecret,
    string? MajorityRule,
    decimal? QualifiedPercent,
    Guid? AgendaItemId) : IRequest<BallotDto>;
