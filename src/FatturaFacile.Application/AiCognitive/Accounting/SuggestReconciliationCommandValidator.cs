// <copyright file="SuggestReconciliationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AiCognitive.Common;

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// Validates <see cref="SuggestReconciliationCommand"/> (the rules of the Laravel "RunAiJobRequest").
/// </summary>
public sealed class SuggestReconciliationCommandValidator() : AiJobValidator<SuggestReconciliationCommand>(c => c.Limit);
