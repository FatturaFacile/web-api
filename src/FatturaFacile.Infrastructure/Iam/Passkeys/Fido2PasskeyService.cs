// <copyright file="Fido2PasskeyService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Text;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Iam.Passkeys;
using Fido2NetLib;
using Fido2NetLib.Objects;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Iam.Passkeys;

/// <summary>
/// <see cref="IPasskeyService"/> over the Fido2NetLib relying party. The serialized options (holding the challenge) are
/// kept in the <see cref="IPasskeyCeremonyStore"/> and consumed once, so a ceremony cannot be replayed.
/// </summary>
/// <param name="fido2">The relying party.</param>
/// <param name="store">The ceremony store.</param>
/// <param name="options">The relying party settings.</param>
public sealed class Fido2PasskeyService(IFido2 fido2, IPasskeyCeremonyStore store, IOptions<PasskeyOptions> options) : IPasskeyService
{
    private const string UserKey = "user";
    private const string OptionsKey = "options";

    /// <inheritdoc/>
    public Task<PasskeyChallenge> BeginRegistrationAsync(PasskeyUser user, IReadOnlyCollection<string> existingCredentialIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(user);
        ArgumentNullException.ThrowIfNull(existingCredentialIds);
        return BeginRegistrationCoreAsync(user, existingCredentialIds, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PasskeyRegistration?> FinishRegistrationAsync(Guid userId, Guid ceremonyId, JsonElement credential, CancellationToken cancellationToken) =>
        FinishRegistrationCoreAsync(userId, ceremonyId, credential, cancellationToken);

    /// <inheritdoc/>
    public async Task<PasskeyChallenge> BeginLoginAsync(CancellationToken cancellationToken)
    {
        var assertionOptions = fido2.GetAssertionOptions(new GetAssertionOptionsParams
        {
            AllowedCredentials = [],
            UserVerification = UserVerificationRequirement.Preferred,
        });
        var ceremonyId = Guid.NewGuid();
        var json = assertionOptions.ToJson();
        await store.SaveAsync(ceremonyId, json, Lifetime(), cancellationToken).ConfigureAwait(false);
        return new PasskeyChallenge(ceremonyId, ParseOptions(json));
    }

    /// <inheritdoc/>
    public Task<PasskeyAssertion?> FinishLoginAsync(Guid ceremonyId, JsonElement credential, Func<string, CancellationToken, Task<PasskeyStoredCredential?>> lookup, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lookup);
        return FinishLoginCoreAsync(ceremonyId, credential, lookup, cancellationToken);
    }

    private static JsonElement ParseOptions(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static string? AaguidOf(Guid aaguid) =>
        aaguid == Guid.Empty ? null : aaguid.ToString("D", CultureInfo.InvariantCulture);

    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "A flat pattern of the exception types a malformed or forged assertion can raise.")]
    private static bool IsAssertionRejection(Exception ex) =>
        ex is Fido2VerificationException or JsonException or FormatException or ArgumentException or KeyNotFoundException or InvalidOperationException;

    private TimeSpan Lifetime() => TimeSpan.FromSeconds(Math.Max(30, options.Value.CeremonyLifetimeSeconds));

    private async Task<PasskeyChallenge> BeginRegistrationCoreAsync(PasskeyUser user, IReadOnlyCollection<string> existingCredentialIds, CancellationToken cancellationToken)
    {
        var requested = fido2.RequestNewCredential(new RequestNewCredentialParams
        {
            User = new Fido2User { Id = user.Id.ToByteArray(), Name = user.Name, DisplayName = user.DisplayName },
            ExcludeCredentials = [.. existingCredentialIds.Select(id => new PublicKeyCredentialDescriptor(Base64Url.DecodeFromChars(id)))],
            AuthenticatorSelection = new AuthenticatorSelection
            {
                ResidentKey = ResidentKeyRequirement.Required,
                UserVerification = UserVerificationRequirement.Preferred,
            },
            AttestationPreference = AttestationConveyancePreference.None,
        });
        var ceremonyId = Guid.NewGuid();
        var json = requested.ToJson();
        var envelope = JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal)
        {
            [UserKey] = user.Id.ToString("D", CultureInfo.InvariantCulture),
            [OptionsKey] = json,
        });
        await store.SaveAsync(ceremonyId, envelope, Lifetime(), cancellationToken).ConfigureAwait(false);
        return new PasskeyChallenge(ceremonyId, ParseOptions(json));
    }

    private async Task<PasskeyRegistration?> FinishRegistrationCoreAsync(Guid userId, Guid ceremonyId, JsonElement credential, CancellationToken cancellationToken)
    {
        var stored = await store.TakeAsync(ceremonyId, cancellationToken).ConfigureAwait(false);
        if (stored is null)
        {
            return null;
        }

        try
        {
            var envelope = JsonSerializer.Deserialize<Dictionary<string, string>>(stored);
            if (envelope is null
                || !envelope.TryGetValue(UserKey, out var owner)
                || !string.Equals(owner, userId.ToString("D", CultureInfo.InvariantCulture), StringComparison.Ordinal)
                || !envelope.TryGetValue(OptionsKey, out var optionsJson))
            {
                return null;
            }

            var attestation = JsonSerializer.Deserialize<AuthenticatorAttestationRawResponse>(credential.GetRawText());
            if (attestation is null)
            {
                return null;
            }

            var created = await fido2.MakeNewCredentialAsync(
                new MakeNewCredentialParams
                {
                    AttestationResponse = attestation,
                    OriginalOptions = CredentialCreateOptions.FromJson(optionsJson),
                    IsCredentialIdUniqueToUserCallback = static (_, _) => Task.FromResult(true),
                },
                cancellationToken).ConfigureAwait(false);
            return new PasskeyRegistration(
                Base64Url.EncodeToString(created.Id),
                Convert.ToBase64String(created.PublicKey),
                created.SignCount,
                AaguidOf(created.AaGuid));
        }
        catch (Exception ex) when (ex is Fido2VerificationException or JsonException or FormatException or ArgumentException)
        {
            return null;
        }
    }

    private async Task<PasskeyAssertion?> FinishLoginCoreAsync(Guid ceremonyId, JsonElement credential, Func<string, CancellationToken, Task<PasskeyStoredCredential?>> lookup, CancellationToken cancellationToken)
    {
        var stored = await store.TakeAsync(ceremonyId, cancellationToken).ConfigureAwait(false);
        if (stored is null)
        {
            return null;
        }

        try
        {
            var credentialId = credential.GetProperty("id").GetString() ?? string.Empty;
            var assertion = JsonSerializer.Deserialize<AuthenticatorAssertionRawResponse>(credential.GetRawText());
            var found = await lookup(credentialId, cancellationToken).ConfigureAwait(false);
            if (assertion is null || found is null)
            {
                return null;
            }

            var result = await fido2.MakeAssertionAsync(
                new MakeAssertionParams
                {
                    AssertionResponse = assertion,
                    OriginalOptions = AssertionOptions.FromJson(stored),
                    StoredPublicKey = Convert.FromBase64String(found.PublicKey),
                    StoredSignatureCounter = (uint)Math.Clamp(found.SignCount, 0, uint.MaxValue),
                    IsUserHandleOwnerOfCredentialIdCallback = (args, _) =>
                        Task.FromResult(args.UserHandle is not null && found.UserId.ToByteArray().AsSpan().SequenceEqual(args.UserHandle)),
                },
                cancellationToken).ConfigureAwait(false);
            return new PasskeyAssertion(found.CredentialId, result.SignCount);
        }
        catch (Exception ex) when (IsAssertionRejection(ex))
        {
            return null;
        }
    }
}
