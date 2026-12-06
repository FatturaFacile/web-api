// <copyright file="CapturingAuthMailer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Thread-safe <see cref="IAuthMailer"/> that keeps every message so the tests can read the one-time tokens.
/// </summary>
public sealed class CapturingAuthMailer : IAuthMailer
{
    private readonly ConcurrentQueue<AuthMail> _sent = new();

    public Task SendAsync(AuthMail mail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(mail);
        _sent.Enqueue(mail);
        return Task.CompletedTask;
    }

    public IReadOnlyList<AuthMail> To(string email, AuthMailKind kind) =>
        [.. _sent.Where(m => m.Kind == kind && string.Equals(m.ToEmail, email, StringComparison.OrdinalIgnoreCase))];

    public string LastToken(string email, AuthMailKind kind) => To(email, kind)[^1].Token;
}
