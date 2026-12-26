// <copyright file="ResolveDuplicateCandidateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Records the decision on a candidate.</summary>
/// <param name="Id">The candidate.</param>
/// <param name="Action">"Merge", "KeepBoth" or "Discard".</param>
/// <param name="SurvivorPartnerId">The kept partner of a merge.</param>
/// <param name="FieldResolutions">Field to the partner whose value is kept.</param>
public sealed record ResolveDuplicateCandidateCommand(
    Guid Id,
    string? Action,
    Guid? SurvivorPartnerId,
    IReadOnlyDictionary<string, Guid>? FieldResolutions) : IRequest<DuplicateCandidateDto>;
