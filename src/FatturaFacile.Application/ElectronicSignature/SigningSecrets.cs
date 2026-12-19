// <copyright file="SigningSecrets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// The secrets of the recipients: the signing link, the identity data and the one-time code sent by SMS. The values are protected
/// with the key ring of the platform; a one-time code is bound to its recipient, lives ten minutes and is locked after five wrong tries.
/// </summary>
/// <param name="secrets">The protector of secrets.</param>
/// <param name="sms">The text message transport.</param>
/// <param name="translator">The translator.</param>
/// <param name="recipients">The recipients.</param>
/// <param name="clock">The clock.</param>
public sealed class SigningSecrets(ISecretProtector secrets, ISmsSender sms, ITranslator translator, IRepository<SignatureRecipient> recipients, TimeProvider clock)
{
    /// <summary>Protects a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The protected value.</returns>
    public string Protect(string value) => secrets.Protect(value);

    /// <summary>Recovers a protected value.</summary>
    /// <param name="value">The protected value, or <see langword="null"/>.</param>
    /// <returns>The value, or <see langword="null"/> when there is none.</returns>
    public string? Unprotect(string? value) => value is null ? null : secrets.Unprotect(value);

    /// <summary>Merges identity data into what is known about a recipient.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="identity">The values to add or replace.</param>
    public void MergeIdentity(SignatureRecipient recipient, IReadOnlyDictionary<string, string> identity)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(identity);
        var merged = new Dictionary<string, string>(SignatureJson.ReadValues(Unprotect(recipient.IdentityMetadataProtected)), StringComparer.Ordinal);
        foreach (var (key, value) in identity)
        {
            merged[key] = value;
        }

        recipient.IdentityMetadataProtected = secrets.Protect(SignatureJson.Write(merged));
    }

    /// <summary>Sends a new one-time code to the phone of a recipient.</summary>
    /// <param name="envelope">The envelope, which gives the language of the message.</param>
    /// <param name="recipient">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The check that was started.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The recipient has no phone number.</exception>
    public Task<SignatureChallengeDto> SendCodeAsync(SignatureEnvelope envelope, SignatureRecipient recipient, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        ArgumentNullException.ThrowIfNull(recipient);
        return SendCodeCoreAsync(envelope, recipient, cancellationToken);
    }

    /// <summary>Checks the one-time code a recipient typed; a good code is good once.</summary>
    /// <param name="recipient">The recipient.</param>
    /// <param name="code">The code.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The code is missing, expired or wrong.</exception>
    /// <exception cref="Exceptions.TooManyRequestsException">The code was tried too often.</exception>
    public void CheckCode(SignatureRecipient recipient, string code)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        ArgumentNullException.ThrowIfNull(code);
        if (recipient.OtpHash is null || recipient.OtpExpiresAt is not { } expires || expires <= clock.GetUtcNow().UtcDateTime)
        {
            throw SignatureErrors.OtpExpired();
        }

        if (recipient.OtpAttempts >= SignatureDefaults.OtpMaxAttempts)
        {
            throw SignatureErrors.OtpLocked();
        }

        var stored = Encoding.UTF8.GetBytes(secrets.Unprotect(recipient.OtpHash));
        var given = Encoding.UTF8.GetBytes(CodeFor(recipient, code));
        if (code.Length == 0 || !CryptographicOperations.FixedTimeEquals(stored, given))
        {
            recipient.OtpAttempts++;
            recipients.Update(recipient);
            throw SignatureErrors.OtpInvalid();
        }

        recipient.OtpHash = null;
        recipient.OtpExpiresAt = null;
        recipient.OtpAttempts = 0;
        recipients.Update(recipient);
    }

    private static string CodeFor(SignatureRecipient recipient, string code) =>
        recipient.Id.ToString("D", CultureInfo.InvariantCulture) + ":" + code;

    private async Task<SignatureChallengeDto> SendCodeCoreAsync(SignatureEnvelope envelope, SignatureRecipient recipient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(recipient.Phone))
        {
            throw SignatureErrors.PhoneRequired();
        }

        var code = SignatureTokens.NewCode();
        var expiresAt = clock.GetUtcNow().UtcDateTime.AddMinutes(SignatureDefaults.OtpTtlMinutes);
        recipient.OtpHash = secrets.Protect(CodeFor(recipient, code));
        recipient.OtpExpiresAt = expiresAt;
        recipient.OtpAttempts = 0;
        recipients.Update(recipient);
        var text = await translator.TranslateAsync(
            "signatures.sms.otp",
            LocaleCode.ResolveBestMatch(envelope.Locale),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code, ["minutes"] = SignatureDefaults.OtpTtlMinutes },
            cancellationToken).ConfigureAwait(false)
            ?? string.Create(CultureInfo.InvariantCulture, $"Your signature code is {code}. It is valid for {SignatureDefaults.OtpTtlMinutes} minutes.");
        await sms.SendAsync(recipient.Phone, text, cancellationToken).ConfigureAwait(false);
        return new SignatureChallengeDto("otp", expiresAt, "sms", SandboxCode: null);
    }
}
