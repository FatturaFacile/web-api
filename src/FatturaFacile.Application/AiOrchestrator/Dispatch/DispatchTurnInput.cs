// <copyright file="DispatchTurnInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Dispatch;

/// <summary>
/// An earlier turn of the conversation, as sent.
/// </summary>
/// <param name="Role">The speaker, "user" or "assistant".</param>
/// <param name="Content">The text.</param>
public sealed record DispatchTurnInput(string? Role, string? Content);
