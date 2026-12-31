// <copyright file="IWorkspaceWebhookSecurity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Authenticates the callbacks of the platforms.</summary>
public interface IWorkspaceWebhookSecurity
{
    /// <summary>Checks the signature and the replay window of a Slack callback.</summary>
    /// <param name="signature">The "X-Slack-Signature" header.</param>
    /// <param name="timestamp">The "X-Slack-Request-Timestamp" header.</param>
    /// <param name="body">The raw body.</param>
    /// <returns>Whether Slack signed it.</returns>
    public bool VerifySlack(string? signature, string? timestamp, ReadOnlySpan<byte> body);

    /// <summary>Checks the Bot Framework bearer token of a Teams activity.</summary>
    /// <param name="authorization">The "Authorization" header.</param>
    /// <param name="serviceUrl">The service address of the activity; it must be the one of the token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the Bot Framework sent it.</returns>
    public Task<bool> VerifyTeamsAsync(string? authorization, string? serviceUrl, CancellationToken cancellationToken);

    /// <summary>Remembers an event so that a redelivery is processed once.</summary>
    /// <param name="eventId">The event.</param>
    /// <returns>Whether it is the first time.</returns>
    public bool FirstSight(string eventId);
}
