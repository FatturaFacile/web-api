// <copyright file="NativeOtpSignatureProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;
using IPasswordHasher = FatturaFacile.Application.Common.Interfaces.IPasswordHasher;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// The simple electronic signature with a one-time code sent by email or SMS (Laravel "NativeOtpSignatureAdapter"): the code lives
/// for a few minutes, only its hash is kept, it can be tried a few times and it works once.
/// </summary>
/// <param name="hasher">The hasher of the code.</param>
/// <param name="sender">The delivery of the code.</param>
/// <param name="clock">The clock.</param>
/// <param name="envelopes">The signature envelopes.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="options">The quoting settings.</param>
public sealed class NativeOtpSignatureProvider(
    IPasswordHasher hasher,
    IQuoteOtpSender sender,
    IDateTimeProvider clock,
    IRepository<CpqSignatureEnvelope> envelopes,
    IUnitOfWork unitOfWork,
    IOptions<QuotingOptions> options) : IQuoteSignatureProvider
{
    /// <summary>The name of the provider.</summary>
    public const string ProviderName = "native_otp";

    /// <summary>The email channel.</summary>
    public const string Email = "email";

    /// <summary>The SMS channel.</summary>
    public const string Sms = "sms";

    private const string OtpField = "otp";

    private const int CodeDigits = 6;

    /// <inheritdoc/>
    public string Provider => ProviderName;

    /// <inheritdoc/>
    public Task<QuoteSignatureStepDto> InitiateAsync(CpqQuote quote, CpqSignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(envelope);
        return InitiateCoreAsync(quote, envelope, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> VerifyAsync(CpqSignatureEnvelope envelope, QuoteSignatureProof proof, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(proof);
        return VerifyCoreAsync(envelope, proof, cancellationToken);
    }

    private static string NewCode() => RandomNumberGenerator.GetInt32(0, 1_000_000).ToString(CultureInfo.InvariantCulture).PadLeft(CodeDigits, '0');

    private static bool IsSixDigits(string code) => code.Length == CodeDigits && code.All(char.IsAsciiDigit);

    private async Task<QuoteSignatureStepDto> InitiateCoreAsync(CpqQuote quote, CpqSignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        var sms = string.Equals(envelope.OtpChannel, Sms, StringComparison.Ordinal);
        var channel = sms ? Sms : Email;
        var destination = sms ? envelope.SignerPhone : envelope.SignerEmail;
        if (string.IsNullOrWhiteSpace(destination))
        {
            throw RequestValidationException.ForField(sms ? "signer_phone" : "signer_email", $"The signer has no {channel} destination for the one-time code.");
        }

        var code = NewCode();
        var expiresAt = clock.UtcNow.AddMinutes(options.Value.OtpTtlMinutes);
        envelope.SetOtp(channel, hasher.Hash(code), expiresAt);
        envelopes.Update(envelope);
        await sender.SendAsync(channel, destination, code, quote.QuoteNumber, cancellationToken).ConfigureAwait(false);
        return new QuoteSignatureStepDto(envelope.Id, OtpSent: true, channel, expiresAt, RedirectUrl: null, ProviderReference: null);
    }

    private async Task<IReadOnlyDictionary<string, object?>> VerifyCoreAsync(CpqSignatureEnvelope envelope, QuoteSignatureProof proof, CancellationToken cancellationToken)
    {
        var code = proof.Otp ?? string.Empty;
        if (envelope.OtpHash is null || envelope.OtpExpiresAt is not { } expiresAt || expiresAt <= clock.UtcNow)
        {
            throw RequestValidationException.ForField(OtpField, "The one-time code has expired: request a new one.");
        }

        if (envelope.OtpAttempts >= options.Value.OtpMaxAttempts)
        {
            throw RequestValidationException.ForField(OtpField, "Too many attempts: request a new one-time code.");
        }

        // The attempt is counted and saved before the code is checked, so that a wrong code cannot be retried for free.
        envelope.RegisterFailedOtpAttempt();
        envelopes.Update(envelope);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (!IsSixDigits(code) || !hasher.Verify(code, envelope.OtpHash))
        {
            throw RequestValidationException.ForField(OtpField, "The one-time code is not valid.");
        }

        // Single use.
        envelope.ConsumeOtp();
        envelopes.Update(envelope);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["method"] = "otp",
            ["channel"] = envelope.OtpChannel,
            ["verified_at"] = clock.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture),
        };
    }
}
