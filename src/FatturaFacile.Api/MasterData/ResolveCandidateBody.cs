// <copyright file="ResolveCandidateBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.MasterData;

/// <summary>The decision on a candidate.</summary>
/// <param name="Action">"Merge", "KeepBoth" or "Discard".</param>
/// <param name="SurvivorPartnerId">The kept partner.</param>
/// <param name="FieldResolutions">Field to partner.</param>
public sealed record ResolveCandidateBody(string? Action, Guid? SurvivorPartnerId, IReadOnlyDictionary<string, Guid>? FieldResolutions);
