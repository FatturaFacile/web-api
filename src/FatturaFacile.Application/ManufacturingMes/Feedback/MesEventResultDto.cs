// <copyright file="MesEventResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>The result of one feedback event.</summary>
/// <param name="EventId">The event.</param>
/// <param name="Status">The status.</param>
/// <param name="Problem">The reason of a refusal.</param>
public sealed record MesEventResultDto(string? EventId, string Status, MesEventProblemDto? Problem = null);
