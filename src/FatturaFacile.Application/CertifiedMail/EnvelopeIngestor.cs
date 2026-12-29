// <copyright file="EnvelopeIngestor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.CertifiedMail.Mime;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Turns a fetched message into its record: preserves the envelope files with their SHA-256, verifies the signature,
/// reads the act, links the records, records the delivery receipt and computes the deadlines. A receipt of a sent
/// message is attached to it; a message already stored is skipped. Each item is saved in one unit of work.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="attachments">The attachments.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="files">The file store.</param>
/// <param name="verifier">The signature verifier.</param>
/// <param name="extractor">The text extractor.</param>
/// <param name="matcher">The entity matcher.</param>
/// <param name="deadlines">The deadline service.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one ingestion, injected.")]
public sealed partial class EnvelopeIngestor(
    IRepository<CertifiedMessage> messages,
    IRepository<CertifiedMessageAttachment> attachments,
    IRepository<CertifiedReceipt> receipts,
    ICertifiedMailFileStore files,
    ISignatureVerifier verifier,
    IAttachmentTextExtractor extractor,
    EntityMatcher matcher,
    DeadlineService deadlines,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock)
{
    private const int MaxMessageBytes = 60 * 1024 * 1024;

    private const int MaxAnalyzedCharacters = 400_000;

    [GeneratedRegex("[^A-Za-z0-9._-]+", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex UnsafeCharacters { get; }

    /// <summary>Ingests one item.</summary>
    /// <param name="account">The mailbox.</param>
    /// <param name="fetched">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    public Task<IngestOutcome> IngestAsync(CertifiedMailAccount account, FetchedMessage fetched, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(fetched);
        return IngestCoreAsync(account, fetched, cancellationToken);
    }

    private static string Hash(ReadOnlySpan<byte> content) => Convert.ToHexStringLower(SHA256.HashData(content));

    private static string? Limit(string? value, int length) => value is null || value.Length <= length ? value : value[..length];

    private static string SafeName(string name)
    {
        var clean = UnsafeCharacters.Replace(name[(name.LastIndexOfAny(['/', '\\']) + 1)..], "_").TrimStart('.');
        return clean.Length == 0 ? "file" : Limit(clean, 120)!;
    }

    private static string Folder(CertifiedMessage message, Guid tenantId) =>
        $"certified-mail/{tenantId:N}/{message.Id:N}/";

    private static bool SameReceipt(CertifiedReceipt stored, CertifiedReceipt candidate) =>
        string.Equals(stored.ReceiptType, candidate.ReceiptType, StringComparison.Ordinal)
        && (candidate.ReceiptMessageId is null || string.Equals(stored.ReceiptMessageId, candidate.ReceiptMessageId, StringComparison.Ordinal));

    private static string? ErrorOf(ParsedDaticert? daticert) =>
        daticert is null || string.Equals(daticert.Error, "nessuno", StringComparison.Ordinal) ? null : Limit(daticert.Error, 40);

    private async Task<(string Path, string Sha256)> StoreAsync(string folder, string name, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var path = folder + SafeName(name);
        await files.SaveAsync(path, content, cancellationToken).ConfigureAwait(false);
        return (path, Hash(content.Span));
    }

    private async Task<IngestOutcome> IngestCoreAsync(CertifiedMailAccount account, FetchedMessage fetched, CancellationToken cancellationToken)
    {
        if (fetched.Raw.IsEmpty)
        {
            var attached = await PlatformReceiptsAsync(account, fetched, own: null, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return attached ? IngestOutcome.Receipt : IngestOutcome.OrphanReceipt;
        }

        if (fetched.Raw.Length > MaxMessageBytes)
        {
            return IngestOutcome.Skipped;
        }

        var envelope = MimeEnvelopeParser.Parse(fetched.Raw);
        var daticert = envelope.Daticert is null ? null : DaticertParser.Parse(Encoding.UTF8.GetString(envelope.Daticert.Value.Span));
        var isReceipt = daticert is null
            ? !string.IsNullOrEmpty(envelope.ReceiptHeader)
            : ReceiptTypes.FromDaticert(daticert.Type) is not null;
        if (isReceipt)
        {
            return await PecReceiptAsync(account, fetched, envelope, daticert, cancellationToken).ConfigureAwait(false);
        }

        var messageId = Limit(envelope.MessageId ?? ("sha256-" + Hash(fetched.Raw.Span)), 500)!;
        if (await messages.AnyAsync(m => m.AccountId == account.Id && m.MessageId == messageId, cancellationToken).ConfigureAwait(false))
        {
            return IngestOutcome.Duplicate;
        }

        var message = await StoreMessageAsync(account, fetched, envelope, daticert, messageId, cancellationToken).ConfigureAwait(false);
        _ = await PlatformReceiptsAsync(account, fetched, message, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return IngestOutcome.Created;
    }

    private async Task<CertifiedMessage> StoreMessageAsync(
        CertifiedMailAccount account,
        FetchedMessage fetched,
        ParsedEnvelope envelope,
        ParsedDaticert? daticert,
        string messageId,
        CancellationToken cancellationToken)
    {
        var deliveredAt = daticert?.IssuedAt ?? envelope.Date ?? clock.UtcNow;
        var signature = envelope.IsSigned ? verifier.Verify(fetched.Raw, deliveredAt) : new SignatureVerification(CertifiedMailVocabulary.SignatureMissing, clock.UtcNow);
        var message = new CertifiedMessage
        {
            AccountId = account.Id,
            MessageId = messageId,
            PecMessageId = Limit(daticert?.Identifier, 500),
            ThreadId = Limit((envelope.InnerHeaders.GetValueOrDefault("message-id") ?? envelope.Headers.GetValueOrDefault("in-reply-to") ?? messageId).Trim(' ', '\t', '<', '>'), 500),
            ProviderType = account.ProviderType,
            Subject = envelope.Subject,
            ImapUid = fetched.Uid,
            SentAt = MimeEnvelopeParser.ParseDate(envelope.InnerHeaders.GetValueOrDefault("date")),
            ReceivedAt = deliveredAt,
            Headers = CertifiedMailJson.Write(envelope.Headers),
            BodyText = envelope.BodyText,
            Daticert = daticert is null ? null : CertifiedMailJson.Write(daticert),
            SignatureStatus = signature.Status,
            SignatureDetails = CertifiedMailJson.Write(signature),
            AssignedUserId = account.DefaultAssigneeUserId,
            AssignedRole = account.DefaultAssigneeRole,
            TriageStatus = account.DefaultAssigneeUserId is null ? CertifiedMailVocabulary.Unassigned : CertifiedMailVocabulary.Assigned,
            PreservationState = account.AutoArchive ? CertifiedMailVocabulary.PreservationPending : CertifiedMailVocabulary.PreservationNone,
        };
        var folder = Folder(message, account.TenantId!.Value);

        // Files first: a failed database write leaves only unreferenced files of a message that does not exist.
        (message.EmlPath, message.EmlSha256) = await StoreAsync(folder, "message.eml", fetched.Raw, cancellationToken).ConfigureAwait(false);
        if (envelope.Postacert is { } postacert)
        {
            (message.PostacertPath, message.PostacertSha256) = await StoreAsync(folder, "postacert.eml", postacert, cancellationToken).ConfigureAwait(false);
        }

        if (envelope.Daticert is { } certificate)
        {
            (message.DaticertPath, message.DaticertSha256) = await StoreAsync(folder, "daticert.xml", certificate, cancellationToken).ConfigureAwait(false);
        }

        if (envelope.Signature is { } signed)
        {
            (message.SignaturePath, message.SignatureSha256) = await StoreAsync(folder, "smime.p7s", signed, cancellationToken).ConfigureAwait(false);
        }

        var texts = new List<string> { envelope.BodyText };
        foreach (var file in envelope.Attachments)
        {
            var id = Guid.CreateVersion7();
            var (path, sha) = await StoreAsync(folder, $"{id:N}-{file.Name}", file.Content, cancellationToken).ConfigureAwait(false);
            var text = extractor.Extract(file.Name, file.MimeType, file.Content.ToArray());
            texts.Add(text ?? string.Empty);
            await attachments.AddAsync(
                new CertifiedMessageAttachment
                {
                    MessageId = message.Id,
                    FileName = Limit(file.Name, 255)!,
                    MimeType = Limit(file.MimeType, 120),
                    SizeBytes = file.Content.Length,
                    Sha256 = sha,
                    StoragePath = path,
                    ExtractedText = text,
                    Kind = file.Inline ? CertifiedMailVocabulary.AttachmentInline : CertifiedMailVocabulary.AttachmentFile,
                },
                cancellationToken).ConfigureAwait(false);
        }

        var analyzed = string.Join('\n', texts).Trim();
        var analysis = LegalActAnalyzer.Analyze(Limit(analyzed, MaxAnalyzedCharacters)!, envelope.Subject, CertifiedMailVocabulary.JurisdictionOf(account.ProviderType));
        var sender = daticert?.Sender ?? envelope.From;
        var recipients = daticert is { Recipients.Count: > 0 } ? daticert.Recipients : envelope.To;
        message.FromAddress = Limit(sender, 190);
        message.ToAddresses = CertifiedMailJson.Write(recipients);
        message.Language = analysis.Language;
        message.ActCategory = analysis.Category;
        message.Confidence = analysis.Confidence;
        message.IssuingAuthority = Limit(analysis.Authority, 255);
        message.TaxId = Limit(analysis.TaxIds.Count > 0 ? analysis.TaxIds[0] : null, 40);
        message.CaseReference = Limit(analysis.CaseReference, 120);
        message.Amount = analysis.Amount;
        message.Currency = analysis.Currency;
        message.Summary = analysis.Summary;
#pragma warning disable CA1308 // Addresses are compared lower case.
        var addresses = recipients.Append(sender ?? string.Empty).Select(a => a.ToLowerInvariant()).ToList();
#pragma warning restore CA1308
        await matcher.MatchAsync(message, analysis, addresses, cancellationToken).ConfigureAwait(false);
        await messages.AddAsync(message, cancellationToken).ConfigureAwait(false);

        // The inbound message is the legal notification, dated by the provider.
        await AddReceiptAsync(
            message,
            new CertifiedReceipt
            {
                ReceiptType = CertifiedMailVocabulary.IsSwissPlatform(message.ProviderType) ? ReceiptTypes.DeliveryReceipt : ReceiptTypes.Delivered,
                IssuedAt = deliveredAt,
                Identifier = Limit(daticert?.Identifier, 500),
                Issuer = Limit(daticert?.Issuer, 190),
                Daticert = message.Daticert,
                ReceiptMessageId = messageId,
                SignatureStatus = signature.Status,
                SignatureDetails = string.Equals(signature.Status, CertifiedMailVocabulary.SignatureMissing, StringComparison.Ordinal) ? null : message.SignatureDetails,
            },
            [],
            cancellationToken).ConfigureAwait(false);

        if (!string.Equals(analysis.Category, CertifiedMailVocabulary.OrdinaryCommunication, StringComparison.Ordinal))
        {
            await deadlines.CreateAsync(message, analysis.Clauses, deliveredAt, cancellationToken).ConfigureAwait(false);
        }

        return message;
    }

    /// <summary>A receipt is recorded once (same type and receipt message); the message shows its latest one.</summary>
    /// <param name="message">The message.</param>
    /// <param name="receipt">The receipt.</param>
    /// <param name="existing">Its receipts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    private async Task AddReceiptAsync(CertifiedMessage message, CertifiedReceipt receipt, List<CertifiedReceipt> existing, CancellationToken cancellationToken)
    {
        if (existing.Exists(r => SameReceipt(r, receipt)))
        {
            return;
        }

        receipt.MessageId = message.Id;
        receipt.ProviderType = message.ProviderType;
        await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);
        existing.Add(receipt);
        message.ReceiptStatus = existing
            .OrderByDescending(r => r.IssuedAt ?? DateTime.MinValue)
            .ThenByDescending(r => ReceiptTypes.Stage(r.ReceiptType))
            .First().ReceiptType;
    }

    private async Task<List<CertifiedReceipt>> ReceiptsOfAsync(Guid messageId, CancellationToken cancellationToken) =>
        [.. await receipts.ListAsync(r => r.MessageId == messageId, cancellationToken).ConfigureAwait(false)];

    private async Task<CertifiedMessage?> ThreadAsync(Guid accountId, string reference, bool outboundOnly, CancellationToken cancellationToken)
    {
#pragma warning disable S1067 // One predicate translated to SQL.
        var found = await messages.ListAsync(
            m => m.AccountId == accountId && (m.MessageId == reference || m.ThreadId == reference)
                && (!outboundOnly || m.Direction == CertifiedMailVocabulary.Outbound),
            cancellationToken).ConfigureAwait(false);
#pragma warning restore S1067
        return found.Count == 0 ? null : await messages.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IngestOutcome> PecReceiptAsync(
        CertifiedMailAccount account,
        FetchedMessage fetched,
        ParsedEnvelope envelope,
        ParsedDaticert? daticert,
        CancellationToken cancellationToken)
    {
        var reference = envelope.ReferencedMessageId ?? daticert?.MessageId?.Trim('<', '>', ' ');
        var header = envelope.ReceiptHeader?.Replace('-', '_').ToUpperInvariant();
#pragma warning disable CA1308 // Receipt codes are lower case.
        var headerType = header?.ToLowerInvariant();
#pragma warning restore CA1308
        var type = daticert is null ? headerType : ReceiptTypes.FromDaticert(daticert.Type);
        var target = reference is null ? null : await ThreadAsync(account.Id, reference, outboundOnly: true, cancellationToken).ConfigureAwait(false);
        if (target is null || !ReceiptTypes.IsKnown(type))
        {
            return IngestOutcome.OrphanReceipt;
        }

        var issuedAt = daticert?.IssuedAt ?? envelope.Date;
        var signature = envelope.IsSigned ? verifier.Verify(fetched.Raw, issuedAt ?? clock.UtcNow) : new SignatureVerification(CertifiedMailVocabulary.SignatureMissing, clock.UtcNow);
        var (path, sha) = await StoreAsync(
            Folder(target, account.TenantId!.Value),
            $"receipt-{type}-{Hash(fetched.Raw.Span)[..12]}.eml",
            fetched.Raw,
            cancellationToken).ConfigureAwait(false);
        await AddReceiptAsync(
            target,
            new CertifiedReceipt
            {
                ReceiptType = type!,
                IssuedAt = issuedAt,
                Identifier = Limit(daticert?.Identifier, 500),
                Issuer = Limit(daticert?.Issuer, 190),
                DeliveryMode = Limit(daticert?.ReceiptMode, 20),
                ErrorCode = ErrorOf(daticert),
                Daticert = daticert is null ? null : CertifiedMailJson.Write(daticert),
                ReceiptMessageId = Limit(envelope.MessageId, 500),
                RawPath = path,
                RawSha256 = sha,
                SignatureStatus = signature.Status,
                SignatureDetails = CertifiedMailJson.Write(signature),
            },
            await ReceiptsOfAsync(target.Id, cancellationToken).ConfigureAwait(false),
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return IngestOutcome.Receipt;
    }

    /// <summary>Receipts the Swiss platforms report next to a message, or alone for an outbound one.</summary>
    /// <param name="account">The mailbox.</param>
    /// <param name="fetched">The item.</param>
    /// <param name="own">The new message of the item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether one was attached.</returns>
    private async Task<bool> PlatformReceiptsAsync(CertifiedMailAccount account, FetchedMessage fetched, CertifiedMessage? own, CancellationToken cancellationToken)
    {
        var attached = false;
        var known = new Dictionary<Guid, List<CertifiedReceipt>>();
        foreach (var item in fetched.Receipts.Where(r => ReceiptTypes.IsKnown(r.Type)))
        {
            var target = own;
            if (target is null && item.Reference is { } reference)
            {
                target = await ThreadAsync(account.Id, reference, outboundOnly: false, cancellationToken).ConfigureAwait(false);
            }

            if (target is null)
            {
                continue;
            }

            if (!known.TryGetValue(target.Id, out var existing))
            {
                // The delivery receipt of a new message is not saved yet: its own list starts from it.
                existing = own is null
                    ? await ReceiptsOfAsync(target.Id, cancellationToken).ConfigureAwait(false)
                    : [new CertifiedReceipt { ReceiptType = own.ReceiptStatus ?? ReceiptTypes.DeliveryReceipt, IssuedAt = own.ReceivedAt, ReceiptMessageId = own.MessageId }];
                known[target.Id] = existing;
            }

            await AddReceiptAsync(
                target,
                new CertifiedReceipt { ReceiptType = item.Type, IssuedAt = item.IssuedAt, ProofToken = item.Token, Issuer = account.ProviderType },
                existing,
                cancellationToken).ConfigureAwait(false);
            attached = true;
        }

        return attached;
    }
}
