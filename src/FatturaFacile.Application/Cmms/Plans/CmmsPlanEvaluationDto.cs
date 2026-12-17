// <copyright file="CmmsPlanEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>The outcome of an evaluation of the plans.</summary>
/// <param name="Count">The number of generated work orders.</param>
/// <param name="Generated">The generated work orders.</param>
public sealed record CmmsPlanEvaluationDto(int Count, IReadOnlyList<CmmsWorkOrderDto> Generated);
