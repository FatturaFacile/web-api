// <copyright file="SandboxEbillGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// A deterministic simulator of the eBill network for development and tests: no outbound call is made.
/// </summary>
/// <remarks>
/// UID and IBAN: an odd last digit is an enrolled participant (UID: B2B, IBAN: B2C), an even one is not enrolled.
/// Email: "suspended" in the local part is suspended, "optin" is pending opt-in, "ebill" is an enrolled B2C user.
/// Participant id: any id with a valid Biller ID checksum is an enrolled B2B participant.
/// </remarks>
public sealed class SandboxEbillGateway : IEbillGateway
{
    private const int LatencyMs = 12;
    private const int SeedDigits = 14;

    /// <summary>
    /// Derives a stable, valid 17 digit participant id from a seed.
    /// </summary>
    /// <param name="seed">The seed.</param>
    /// <returns>The participant id.</returns>
    public static string ParticipantIdFor(string seed)
    {
        ArgumentNullException.ThrowIfNull(seed);
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(seed)));
        var digits = new string([.. hash.Where(char.IsAsciiDigit).Take(SeedDigits)]);
        var body = "41" + digits.PadRight(SeedDigits, '0');
        return body + (char)('0' + BillerIdValidator.CheckDigit(body));
    }

    /// <inheritdoc/>
    public Task<EbillConnectionResult> TestConnectionAsync(EbillGatewayTarget target, CancellationToken cancellationToken) =>
        Task.FromResult(new EbillConnectionResult(Reachable: true, Authenticated: true, LatencyMs, "Sandbox simulator ready", "sandbox"));

    /// <inheritdoc/>
    public Task<ParticipantRecord?> LookupParticipantAsync(EbillGatewayTarget target, ParticipantLookupCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        return Task.FromResult(criteria.Type switch
        {
            EbillLookupTypes.Uid => EndsWithOddDigit(criteria.Value)
                ? Enrolled(ParticipantIdFor(criteria.Value), EbillChannelTypes.B2bEnterprise, "Sandbox AG") with { Uid = criteria.Value }
                : null,
            EbillLookupTypes.Iban => EndsWithOddDigit(criteria.Value)
                ? Enrolled(ParticipantIdFor(criteria.Value), EbillChannelTypes.B2cPrivate, "Sandbox Private")
                : null,
            EbillLookupTypes.ParticipantId => BillerIdValidator.IsValid(criteria.Value)
                ? Enrolled(criteria.Value, EbillChannelTypes.B2bEnterprise, "Sandbox Participant")
                : null,
            EbillLookupTypes.Email => ByEmail(criteria.Value),
            _ => null,
        });
    }

    private static bool EndsWithOddDigit(string value)
    {
        var last = value.LastOrDefault(char.IsAsciiDigit);
        return last != default && int.IsOddInteger(last - '0');
    }

    private static ParticipantRecord Enrolled(string id, string channel, string name) => new(id, EbillParticipantStatuses.Enrolled, channel, name);

    private static ParticipantRecord? ByEmail(string email)
    {
        var at = email.IndexOf('@', StringComparison.Ordinal);
        var local = at > 0 ? email[..at] : email;
        string? status = null;
        if (local.Contains("suspended", StringComparison.OrdinalIgnoreCase))
        {
            status = EbillParticipantStatuses.Suspended;
        }
        else if (local.Contains("optin", StringComparison.OrdinalIgnoreCase))
        {
            status = EbillParticipantStatuses.PendingOptIn;
        }
        else if (local.Contains("ebill", StringComparison.OrdinalIgnoreCase))
        {
            status = EbillParticipantStatuses.Enrolled;
        }

        return status is null
            ? null
            : new ParticipantRecord(ParticipantIdFor(email), status, EbillChannelTypes.B2cPrivate, "Sandbox User", Uid: null, email);
    }
}
