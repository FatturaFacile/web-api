// <copyright file="CapturingSmsSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Iam.Factors;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An <see cref="ISmsSender"/> that keeps the messages so the tests can read the verification codes.
/// </summary>
public sealed partial class CapturingSmsSender : ISmsSender
{
    private readonly ConcurrentQueue<(string Phone, string Message)> _sent = new();

    [GeneratedRegex("[0-9]{6}", RegexOptions.None, matchTimeoutMilliseconds: 250)]
    private static partial Regex Digits { get; }

    public Task SendAsync(string phoneNumber, string message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(phoneNumber);
        ArgumentNullException.ThrowIfNull(message);
        _sent.Enqueue((phoneNumber, message));
        return Task.CompletedTask;
    }

    public int CountTo(string phone) => _sent.Count(m => string.Equals(m.Phone, phone, StringComparison.Ordinal));

    public string LastCode(string phone) =>
        Digits.Match(_sent.Last(m => string.Equals(m.Phone, phone, StringComparison.Ordinal)).Message).Value;
}
