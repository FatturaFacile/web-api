// <copyright file="CmmsReorderEvaluationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reorders;

/// <summary>The outcome of a stock check.</summary>
/// <param name="Count">The number of new requests.</param>
/// <param name="Created">The new requests.</param>
public sealed record CmmsReorderEvaluationDto(int Count, IReadOnlyList<CmmsReorderRequestDto> Created);
