// <copyright file="SignatureCertificateWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.ElectronicSignature;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>
/// Writes the certificate of completion (Laravel "AuditCertificateService"): a PDF dossier with the document hashes, the signers and the
/// whole audit trail with its hash chain. It travels with the signed document and is the evidence in a dispute.
/// </summary>
/// <param name="recipients">The recipients.</param>
/// <param name="logs">The audit entries.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="renderer">The PDF renderer.</param>
/// <param name="translator">The translator.</param>
public sealed class SignatureCertificateWriter(
    IRepository<SignatureRecipient> recipients,
    IRepository<SignatureAuditLog> logs,
    SignatureAuditTrail audit,
    Common.Interfaces.ITabularPdfRenderer renderer,
    ITranslator translator)
{
    /// <summary>Renders the certificate of an envelope.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    public Task<byte[]> RenderAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return RenderCoreAsync(envelope, cancellationToken);
    }

    private static string Utc(DateTime? time) => time is { } value ? value.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + " UTC" : "-";

    private static string ActorName(SignatureAuditLog entry)
    {
        if (string.IsNullOrEmpty(entry.MetadataJson))
        {
            return entry.ActorType;
        }

        using var document = System.Text.Json.JsonDocument.Parse(entry.MetadataJson);
        return document.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object
            && document.RootElement.TryGetProperty("recipient_name", out var name)
            && name.ValueKind == System.Text.Json.JsonValueKind.String
                ? name.GetString() ?? entry.ActorType
                : entry.ActorType;
    }

    private async Task<byte[]> RenderCoreAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        var locale = LocaleCode.ResolveBestMatch(envelope.Locale);
        var heading = await LabelAsync("heading", "Certificate of completion", locale, cancellationToken).ConfigureAwait(false);
        var columns = new List<string>
        {
            "#",
            await LabelAsync("event", "Event", locale, cancellationToken).ConfigureAwait(false),
            await LabelAsync("when", "When (UTC)", locale, cancellationToken).ConfigureAwait(false),
            await LabelAsync("actor", "Actor", locale, cancellationToken).ConfigureAwait(false),
            "IP",
            "Hash",
        };
        var entries = (await logs.ListAsync(l => l.EnvelopeId == envelope.Id, cancellationToken).ConfigureAwait(false)).OrderBy(e => e.Sequence).ToList();
        var rows = new List<IReadOnlyList<string>>(entries.Count);
        foreach (var entry in entries)
        {
            rows.Add([entry.Sequence.ToString(CultureInfo.InvariantCulture), entry.Event, Utc(entry.OccurredAt), ActorName(entry), entry.IpAddress ?? string.Empty, entry.EntryHash[..12]]);
        }

        var chain = await audit.VerifyChainAsync(envelope.Id, cancellationToken).ConfigureAwait(false);
        var chainText = await LabelAsync(chain ? "chainValid" : "chainBroken", chain ? "intact" : "BROKEN", locale, cancellationToken).ConfigureAwait(false);
        var footer = new List<string>
        {
            await LabelAsync("originalHash", "Original document SHA-256", locale, cancellationToken).ConfigureAwait(false) + ": " + (envelope.OriginalSha256 ?? "-"),
            await LabelAsync("signedHash", "Signed document SHA-256", locale, cancellationToken).ConfigureAwait(false) + ": " + (envelope.SignedSha256 ?? "-"),
            await LabelAsync("chain", "Audit chain", locale, cancellationToken).ConfigureAwait(false) + ": " + chainText,
        };
        var signers = await recipients.ListAsync(r => r.EnvelopeId == envelope.Id, cancellationToken).ConfigureAwait(false);
        foreach (var signer in signers.OrderBy(r => r.SigningOrder).ThenBy(r => r.Id))
        {
            footer.Add($"{signer.FullName} <{signer.Email}> - {signer.Role} - {signer.Status} - {Utc(signer.SignedAt ?? signer.DeclinedAt)} - {signer.SignatureMethod}");
        }

        footer.Add(await LabelAsync("disclaimer", "This certificate records the events of the signature process; it is not a qualified electronic signature by itself.", locale, cancellationToken).ConfigureAwait(false));
        var subtitle = $"{envelope.VerificationCode} - {envelope.Title} - {envelope.RequiredLevel} {envelope.Jurisdiction} - {envelope.Status} - {Utc(envelope.CompletedAt)}";
        return await renderer.RenderAsync(new TabularPdfDocument(heading, subtitle, columns, rows, footer), 1, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> LabelAsync(string key, string english, LocaleCode? locale, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("signatures.cert." + key, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? english;
}
