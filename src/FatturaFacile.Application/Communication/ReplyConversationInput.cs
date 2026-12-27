// <copyright file="ReplyConversationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>An answer to a conversation.</summary>
public sealed class ReplyConversationInput
{
    /// <summary>Gets the text.</summary>
    public string? Body { get; init; }
}
