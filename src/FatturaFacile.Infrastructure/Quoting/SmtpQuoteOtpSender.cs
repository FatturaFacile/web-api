// <copyright file="SmtpQuoteOtpSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Quoting.Signing;
using FatturaFacile.Infrastructure.Mail;

namespace FatturaFacile.Infrastructure.Quoting;

/// <summary>Sends the code to sign a proposal, by SMS or by email according to the channel.</summary>
/// <param name="sms">The SMS sender.</param>
/// <param name="transport">The mail server.</param>
/// <param name="texts">The texts.</param>
public sealed class SmtpQuoteOtpSender(ISmsSender sms, IMailTransport transport, MailTexts texts) : IQuoteOtpSender
{
    /// <inheritdoc/>
    public Task SendAsync(string channel, string destination, string code, string quoteNumber, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(channel);
        ArgumentNullException.ThrowIfNull(code);
        return string.Equals(channel, NativeOtpSignatureProvider.Sms, StringComparison.Ordinal)
            ? sms.SendAsync(destination, $"Your code to sign the proposal {quoteNumber}: {code}", cancellationToken)
            : MailAsync(destination, code, quoteNumber, cancellationToken);
    }

    private async Task MailAsync(string destination, string code, string quoteNumber, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["number"] = quoteNumber, ["code"] = code };
        var subject = await texts.GetAsync("quote_code_subject", "Code to sign the proposal :number", locale: null, values, cancellationToken).ConfigureAwait(false);
        var body = await texts.GetAsync("quote_code_body", "Your code to sign the proposal :number: :code", locale: null, values, cancellationToken).ConfigureAwait(false);
        await transport.SendAsync(new OutgoingMail(destination, subject, body), cancellationToken).ConfigureAwait(false);
    }
}
