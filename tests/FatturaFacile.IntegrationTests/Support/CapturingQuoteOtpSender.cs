// <copyright file="CapturingQuoteOtpSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.Quoting.Signing;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An <see cref="IQuoteOtpSender"/> that keeps the codes of the signatures in memory.
/// </summary>
public sealed class CapturingQuoteOtpSender : IQuoteOtpSender
{
    private readonly ConcurrentQueue<(string Channel, string Destination, string Code, string QuoteNumber)> _sent = new();

    public Task SendAsync(string channel, string destination, string code, string quoteNumber, CancellationToken cancellationToken)
    {
        _sent.Enqueue((channel, destination, code, quoteNumber));
        return Task.CompletedTask;
    }

    public string LastCodeOf(string quoteNumber) => _sent.Last(m => string.Equals(m.QuoteNumber, quoteNumber, StringComparison.Ordinal)).Code;

    public string LastDestinationOf(string quoteNumber) => _sent.Last(m => string.Equals(m.QuoteNumber, quoteNumber, StringComparison.Ordinal)).Destination;

    public int CountOf(string quoteNumber) => _sent.Count(m => string.Equals(m.QuoteNumber, quoteNumber, StringComparison.Ordinal));
}
