// <copyright file="TaxTraceCriterionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A criterion of a rule checked against the line.</summary>
/// <param name="Criterion">The criterion.</param>
/// <param name="Expected">What the rule expects.</param>
/// <param name="Actual">What the line has.</param>
/// <param name="Passed">Whether it holds.</param>
public sealed record TaxTraceCriterionDto(
    string Criterion,
    string Expected,
    string Actual,
    bool Passed);
