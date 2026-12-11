// <copyright file="ReverseLogisticsGradeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// A grading option of the inspection of returned goods.
/// </summary>
/// <param name="Code">The grade.</param>
/// <param name="Label">The translated label.</param>
/// <param name="DefaultDisposition">What happens to the goods by default.</param>
/// <param name="DefaultDevaluationPercent">The devaluation by default, in percent.</param>
public sealed record ReverseLogisticsGradeDto(string Code, string Label, string DefaultDisposition, decimal DefaultDevaluationPercent);
