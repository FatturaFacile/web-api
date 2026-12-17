// <copyright file="MesFeedbackResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes.Feedback;

/// <summary>The results of a feedback batch.</summary>
/// <param name="Results">The results in the order of the events.</param>
public sealed record MesFeedbackResultDto(IReadOnlyList<MesEventResultDto> Results);
