// <copyright file="PiiEntityRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// The rule of the detector of one kind of personal data.
/// </summary>
/// <param name="Enabled">True when the detector runs.</param>
/// <param name="Patterns">The custom patterns of the company, PCRE expressions with delimiters.</param>
public sealed record PiiEntityRuleDto(bool Enabled, IReadOnlyList<string> Patterns);
