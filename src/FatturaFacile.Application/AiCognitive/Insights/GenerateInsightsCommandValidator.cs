// <copyright file="GenerateInsightsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// Validates <see cref="GenerateInsightsCommand"/> (the rules of the Laravel "RunAiJobRequest").
/// </summary>
public sealed class GenerateInsightsCommandValidator() : AiJobValidator<GenerateInsightsCommand>(c => c.Limit);
