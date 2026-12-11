// <copyright file="FakeProposalSessionStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Portal;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An <see cref="IProposalSessionStore"/> that keeps the attempts and the sessions in dictionaries, without expiry.
/// </summary>
public sealed class FakeProposalSessionStore : IProposalSessionStore
{
    private readonly Dictionary<Guid, int> _failures = [];

    private readonly HashSet<(Guid Quote, string Session)> _sessions = [];

    public TimeSpan? LastWindow { get; private set; }

    public TimeSpan? LastLifetime { get; private set; }

    public Task<int> CountFailuresAsync(Guid quoteId, CancellationToken cancellationToken) => Task.FromResult(_failures.GetValueOrDefault(quoteId));

    public Task RegisterFailureAsync(Guid quoteId, TimeSpan window, CancellationToken cancellationToken)
    {
        _failures[quoteId] = _failures.GetValueOrDefault(quoteId) + 1;
        LastWindow = window;
        return Task.CompletedTask;
    }

    public Task ClearFailuresAsync(Guid quoteId, CancellationToken cancellationToken)
    {
        _ = _failures.Remove(quoteId);
        return Task.CompletedTask;
    }

    public Task<string> OpenSessionAsync(Guid quoteId, TimeSpan lifetime, CancellationToken cancellationToken)
    {
        var session = "session-" + (_sessions.Count + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
        _ = _sessions.Add((quoteId, session));
        LastLifetime = lifetime;
        return Task.FromResult(session);
    }

    public Task<bool> IsSessionValidAsync(Guid quoteId, string? session, CancellationToken cancellationToken) =>
        Task.FromResult(session is not null && _sessions.Contains((quoteId, session)));
}
