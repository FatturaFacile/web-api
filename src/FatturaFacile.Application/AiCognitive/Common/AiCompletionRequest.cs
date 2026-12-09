// <copyright file="AiCompletionRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// One model call as the layer sees it. The text is the plain ERP text: masking and routing happen inside the gateway.
/// </summary>
/// <param name="TaskType">What the call is for, one of <see cref="AiTaskTypes"/>.</param>
/// <param name="SystemPrompt">The system prompt.</param>
/// <param name="Prompt">The prompt.</param>
/// <param name="Classification">How sensitive the data is, one of the data classifications.</param>
/// <param name="UserId">The user who triggered the call.</param>
/// <param name="MaxTokens">The most tokens of the answer.</param>
/// <param name="Temperature">The temperature of the model.</param>
/// <param name="ExpectJson">True when the answer must be a JSON object.</param>
/// <param name="Cacheable">True when the answer may come from the cache.</param>
/// <param name="PreferredProvider">The provider the workflow prefers.</param>
public sealed record AiCompletionRequest(
    string TaskType,
    string SystemPrompt,
    string Prompt,
    string Classification,
    Guid? UserId,
    int MaxTokens = 1024,
    double Temperature = 0.1,
    bool ExpectJson = false,
    bool Cacheable = true,
    string? PreferredProvider = null);
