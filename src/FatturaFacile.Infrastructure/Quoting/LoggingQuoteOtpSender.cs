// <copyright file="LoggingQuoteOtpSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Quoting.Signing;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Quoting;

/// <summary>
/// Default <see cref="IQuoteOtpSender"/>: a code for the SMS channel goes through the SMS sender of the platform; no mail gateway
/// is wired yet for the email channel, so only the fact is logged. The code itself is never logged.
/// </summary>
/// <param name="sms">The SMS sender.</param>
/// <param name="logger">The logger.</param>
public sealed partial class LoggingQuoteOtpSender(ISmsSender sms, ILogger<LoggingQuoteOtpSender> logger) : IQuoteOtpSender
{
    /// <inheritdoc/>
    public Task SendAsync(string channel, string destination, string code, string quoteNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(code);
        if (string.Equals(channel, NativeOtpSignatureProvider.Sms, StringComparison.Ordinal))
        {
            return sms.SendAsync(destination, $"Your code to sign the proposal {quoteNumber}: {code}", cancellationToken);
        }

        LogEmailNotDelivered(logger, quoteNumber);
        return Task.CompletedTask;
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "No mail gateway is configured: the one-time code of the proposal {QuoteNumber} was not delivered by email.")]
    private static partial void LogEmailNotDelivered(ILogger logger, string quoteNumber);
}
