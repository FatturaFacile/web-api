// <copyright file="SignatureVerifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Public verification of a signed document (Laravel "SignatureVerificationService"): by the verification code printed on it, by the
/// SHA-256 of the file, or by the file itself. It answers with what the platform recorded: status, signers, tier, time stamp and
/// audit chain. Nothing personal beyond the names of the signers is disclosed.
/// </summary>
/// <param name="crossTenant">The reader that looks across companies.</param>
/// <param name="recipients">The recipients of the company.</param>
/// <param name="logs">The audit entries of the company.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="tenants">The company of the request.</param>
public sealed class SignatureVerifier(
    ICrossTenantReader<SignatureEnvelope> crossTenant,
    IRepository<SignatureRecipient> recipients,
    IRepository<SignatureAuditLog> logs,
    SignatureAuditTrail audit,
    ITenantProvider tenants)
{
    private static readonly SignatureVerificationDto NotFound = new() { Found = false, Assurance = "unknown" };

    /// <summary>Verifies a document by its verification code.</summary>
    /// <param name="code">The code, with or without separators.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the platform knows.</returns>
    public async Task<SignatureVerificationDto> ByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var formatted = SignatureDocuments.NormalizeCode(code);
        if (formatted is null)
        {
            return NotFound;
        }

        var found = await crossTenant.ListAsync(e => e.VerificationCode == formatted, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? NotFound : await DescribeAsync(found[0], "code", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Verifies a document by the SHA-256 of its bytes.</summary>
    /// <param name="sha256">The hash.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the platform knows.</returns>
    public Task<SignatureVerificationDto> ByHashAsync(string sha256, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sha256);
        return ByHashCoreAsync(sha256, cancellationToken);
    }

    /// <summary>Verifies a file that was handed in.</summary>
    /// <param name="content">The bytes of the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the platform knows; for an unknown file only its hash.</returns>
    public async Task<SignatureVerificationDto> ByFileAsync(ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var hash = SignatureDocuments.Sha256(content.Span);
        return await LookupHashAsync(hash, cancellationToken).ConfigureAwait(false) ?? new SignatureVerificationDto { Found = false, Assurance = "unknown", UploadedSha256 = hash };
    }

    private static string Assure(SignatureEnvelope envelope, bool completed, bool chainValid, string matched)
    {
        return (chainValid, completed && string.Equals(matched, "signed", StringComparison.Ordinal)) switch
        {
            (false, _) => "invalid",
            (_, false) => "incomplete",
            _ => SignatureJson.ReadMetadata(envelope.MetadataJson).Sandbox ? "sandbox" : LevelAssurance(envelope),
        };
    }

    private static string LevelAssurance(SignatureEnvelope envelope) => envelope.RequiredLevel switch
    {
        SignatureLevels.Feq => string.Equals(envelope.Provider, SignatureProviders.Native, StringComparison.Ordinal) ? "advanced" : "qualified",
        SignatureLevels.Fea => "advanced",
        _ => "simple",
    };

    private static SignatureVerificationTimestampDto? TimestampOf(SignatureAuditLog? entry)
    {
        if (entry is null)
        {
            return null;
        }

        var metadata = string.IsNullOrEmpty(entry.MetadataJson) ? default : JsonSerializer.Deserialize<JsonElement>(entry.MetadataJson);
        var qualified = metadata.ValueKind == JsonValueKind.Object && metadata.TryGetProperty("qualified", out var q) && q.ValueKind == JsonValueKind.True;
        var issued = metadata.ValueKind == JsonValueKind.Object && metadata.TryGetProperty("issued_at", out var i) && i.ValueKind == JsonValueKind.String ? i.GetString() : null;
        return new SignatureVerificationTimestampDto(entry.Receipt, qualified, issued);
    }

    private async Task<SignatureVerificationDto?> LookupHashAsync(string hash, CancellationToken cancellationToken)
    {
        if (hash.Length != 64 || !hash.All(char.IsAsciiHexDigitLower))
        {
            return null;
        }

        var signed = await crossTenant.ListAsync(e => e.SignedSha256 == hash, cancellationToken).ConfigureAwait(false);
        if (signed.Count > 0)
        {
            return await DescribeAsync(signed[0], "signed", cancellationToken).ConfigureAwait(false);
        }

        var original = await crossTenant.ListAsync(e => e.OriginalSha256 == hash, cancellationToken).ConfigureAwait(false);
        return original.Count == 0
            ? null
            : await DescribeAsync(original.OrderByDescending(e => e.CreatedAt).First(), "original", cancellationToken).ConfigureAwait(false);
    }

    private async Task<SignatureVerificationDto> DescribeAsync(SignatureEnvelope envelope, string matched, CancellationToken cancellationToken)
    {
        tenants.SetTenant(envelope.TenantId);
        var signers = (await recipients.ListAsync(r => r.EnvelopeId == envelope.Id, cancellationToken).ConfigureAwait(false))
            .Where(r => SignatureRecipientRoles.Acts(r.Role))
            .OrderBy(r => r.SigningOrder)
            .ThenBy(r => r.Id)
            .ToList();
        var timestamp = (await logs.ListAsync(l => l.EnvelopeId == envelope.Id && l.Event == SignatureAuditEvents.TimestampApplied, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Sequence)
            .FirstOrDefault();
        var completed = string.Equals(envelope.Status, SignatureEnvelopeStatuses.Completed, StringComparison.Ordinal);
        var chainValid = await audit.VerifyChainAsync(envelope.Id, cancellationToken).ConfigureAwait(false);
        return new SignatureVerificationDto
        {
            Found = true,
            Matched = matched,
            Code = envelope.VerificationCode,
            Title = envelope.Title,
            Status = envelope.Status,
            Level = envelope.RequiredLevel,
            Jurisdiction = envelope.Jurisdiction,
            Provider = envelope.Provider,
            CompletedAt = envelope.CompletedAt,
            DocumentSha256 = string.Equals(matched, "signed", StringComparison.Ordinal) ? envelope.SignedSha256 : envelope.OriginalSha256,
            SignedSha256 = envelope.SignedSha256,
            OriginalSha256 = envelope.OriginalSha256,
            AuditChainValid = chainValid,
            Assurance = Assure(envelope, completed, chainValid, matched),
            Timestamp = TimestampOf(timestamp),
            Signers = [.. signers.Select(s => new SignatureVerificationSignerDto(s.FullName, s.Role, s.Status, s.SignedAt, s.CertificateSerial, s.SignatureMethod))],
        };
    }

    private async Task<SignatureVerificationDto> ByHashCoreAsync(string sha256, CancellationToken cancellationToken) =>
        await LookupHashAsync(sha256.ToLowerInvariant(), cancellationToken).ConfigureAwait(false) ?? NotFound;
}
