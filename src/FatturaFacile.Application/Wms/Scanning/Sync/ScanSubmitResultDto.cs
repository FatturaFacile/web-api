// <copyright file="ScanSubmitResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// What happened to a submitted event.
/// </summary>
/// <param name="ClientEventUuid">The event.</param>
/// <param name="SequenceNumber">Its position.</param>
/// <param name="Status">processed, conflict, resolved or discarded.</param>
/// <param name="AlreadyProcessed">Whether this is the stored answer of an earlier submission.</param>
/// <param name="Result">The answer of the step.</param>
/// <param name="Conflict">The refusal.</param>
/// <param name="AutoResolution">The policy that closed it.</param>
public sealed record ScanSubmitResultDto(
    string ClientEventUuid,
    long SequenceNumber,
    string Status,
    bool AlreadyProcessed,
    object? Result,
    ScanConflictDto? Conflict,
    ScanAutoResolutionDto? AutoResolution);
