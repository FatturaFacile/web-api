// <copyright file="FakeCertifiedMailConnector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.CertifiedMail;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>A connector that serves what a test prepared for a login name.</summary>
public sealed class FakeCertifiedMailConnector : ICertifiedMailConnector
{
    /// <summary>Gets the items to serve, by login name.</summary>
    public ConcurrentDictionary<string, MailboxFetch> Fetches { get; } = new(StringComparer.Ordinal);

    /// <summary>Gets the failures to raise, by login name.</summary>
    public ConcurrentDictionary<string, string> Failures { get; } = new(StringComparer.Ordinal);

    /// <summary>Gets the messages handed to the channel.</summary>
    public ConcurrentQueue<OutboundMail> Sent { get; } = new();

    /// <inheritdoc/>
    public Task SendAsync(MailboxSettings settings, OutboundMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (Failures.TryGetValue(settings.Username ?? string.Empty, out var key))
        {
            throw new CertifiedMailConnectionException(key);
        }

        Sent.Enqueue(mail);
        return Task.CompletedTask;
    }

    /// <inheritdoc/>
    public Task<ConnectionCheck> TestAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return Failures.TryGetValue(settings.Username ?? string.Empty, out var key)
            ? throw new CertifiedMailConnectionException(key)
            : Task.FromResult(new ConnectionCheck(new Dictionary<string, object?>(StringComparer.Ordinal) { ["smtp"] = true }));
    }

    /// <inheritdoc/>
    public Task<MailboxFetch> FetchAsync(MailboxSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var login = settings.Username ?? string.Empty;
        if (!Fetches.TryGetValue(login, out var fetch))
        {
            fetch = new MailboxFetch([], settings.LastUid, settings.UidValidity, Watermark: null);
        }

        return Failures.TryGetValue(login, out var key) ? throw new CertifiedMailConnectionException(key) : Task.FromResult(fetch);
    }
}
