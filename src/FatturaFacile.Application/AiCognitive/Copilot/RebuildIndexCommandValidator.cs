// <copyright file="RebuildIndexCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Validates <see cref="RebuildIndexCommand"/> (the rules of the Laravel "RunAiJobRequest").
/// </summary>
public sealed class RebuildIndexCommandValidator() : AiJobValidator<RebuildIndexCommand>(c => c.Limit);
