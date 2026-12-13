// <copyright file="ScanOutcomeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The answer of a step.
/// </summary>
/// <param name="Accepted">Whether the step is accepted.</param>
/// <param name="Feedback">The feedback.</param>
/// <param name="Data">The data of the step.</param>
public sealed record ScanOutcomeDto(bool Accepted, ScanFeedbackDto Feedback, IReadOnlyDictionary<string, object?> Data);
