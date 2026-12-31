// <copyright file="ConversationStatusInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The new state of a conversation.</summary>
public sealed class ConversationStatusInput
{
    /// <summary>Gets the state.</summary>
    public string? Status { get; init; }
}
