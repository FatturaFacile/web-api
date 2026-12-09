// <copyright file="AiTurn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// One earlier turn of a conversation.
/// </summary>
/// <param name="Role">The speaker, "user" or "assistant".</param>
/// <param name="Content">The text.</param>
public sealed record AiTurn(string Role, string Content);
