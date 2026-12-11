// <copyright file="CapturingOtpSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Signing;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// An <see cref="IQuoteOtpSender"/> that remembers what it was asked to deliver.
/// </summary>
public sealed class CapturingOtpSender : IQuoteOtpSender
{
    private readonly List<(string Channel, string Destination, string Code, string QuoteNumber)> _sent = [];

    public IReadOnlyList<(string Channel, string Destination, string Code, string QuoteNumber)> Sent => _sent;

    public string LastCode => _sent[^1].Code;

    public Task SendAsync(string channel, string destination, string code, string quoteNumber, CancellationToken cancellationToken)
    {
        _sent.Add((channel, destination, code, quoteNumber));
        return Task.CompletedTask;
    }
}
