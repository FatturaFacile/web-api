// <copyright file="UpdateIntegrationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The body of the integration change.</summary>
public sealed record UpdateIntegrationInput
{
    /// <summary>Gets the channel of the alerts; null removes it.</summary>
    public string? DefaultAlertsChannelId { get; init; }
}
