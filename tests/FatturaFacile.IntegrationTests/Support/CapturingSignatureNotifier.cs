// <copyright file="CapturingSignatureNotifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.ElectronicSignature;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A mail transport that keeps the messages of the signature workflow so that a test can read the signing links, and that can be
/// made to fail to prove that a message that cannot be sent never undoes a signature.
/// </summary>
public sealed class CapturingSignatureNotifier : ISignatureNotifier
{
    private readonly ConcurrentQueue<SignatureMail> _sent = new();

    /// <summary>Gets or sets a value indicating whether the transport throws.</summary>
    public bool Fail { get; set; }

    /// <summary>Gets the messages sent so far.</summary>
    public IReadOnlyList<SignatureMail> Sent => [.. _sent];

    /// <inheritdoc/>
    public Task SendAsync(SignatureMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        if (Fail)
        {
            throw new InvalidOperationException("The mail transport is down.");
        }

        _sent.Enqueue(mail);
        return Task.CompletedTask;
    }

    /// <summary>Counts the messages of a kind sent to an address.</summary>
    /// <param name="kind">The kind: request, reminder, completed, declined or expired.</param>
    /// <param name="email">The address, or <see langword="null"/> for the messages to the sender of the envelope.</param>
    /// <returns>The number of messages.</returns>
    public int Count(string kind, string? email = null) =>
        _sent.Count(m => string.Equals(m.Kind, kind, StringComparison.Ordinal) && string.Equals(m.ToEmail, email, StringComparison.Ordinal));

    /// <summary>Gets the secret of the latest signing link sent to an address.</summary>
    /// <param name="email">The address.</param>
    /// <returns>The token of the link.</returns>
    public string TokenFor(string email) =>
        _sent.Last(m => m.Token is not null && string.Equals(m.ToEmail, email, StringComparison.Ordinal)).Token!;
}
