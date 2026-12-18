// <copyright file="EventCorrection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>What a correction changes of a clock event; what is not sent stays as it was.</summary>
/// <param name="OccurredAt">The new instant, in UTC.</param>
/// <param name="EventType">The new kind.</param>
/// <param name="Source">The source of the correction.</param>
/// <param name="Note">The new note, when sent.</param>
/// <param name="WorkLocation">The new work location, when sent.</param>
/// <param name="WorkLocationNote">The new note on the work location.</param>
public sealed record EventCorrection(
    DateTime? OccurredAt,
    string? EventType,
    string Source,
    Optional<string?> Note,
    Optional<string?> WorkLocation,
    Optional<string?> WorkLocationNote);
